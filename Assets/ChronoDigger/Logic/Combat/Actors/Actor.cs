using System;
using System.Collections.Generic;
using System.Linq;
using Marple.Core;

namespace ChronoDigger.Combat {
    public class Actor {
        public string DisplayName { get; private set; }
        public StatTable<ActorStat> Stats { get; private set; }
        public GridPos Position { get; set; }
        public ActionSet Actions { get; } = new ActionSet();
        /// <summary>Null when idle. Set by <see cref="ActionExecutor"/>; cleared when it fires, when the actor dies, or when an ailment blocks it.</summary>
        public Intent CurrentIntent { get; internal set; }
        public ActorController Controller { get; private set; }
        public ActorAlignments Alignment { get; set; }

        /// <summary>Raised for damage taken, regen gained, and status effects cycling or expiring.</summary>
        public event Action<CombatLog> Logged;

        private ActorState _state;
        private bool _regenHaltedThisTurn;

        public int Health => _state.Health;
        public int Mana => _state.Mana;
        public int Block => _state.Block;
        public IReadOnlyList<StatusEffect> StatusEffects => _state.StatusEffects;

        public bool IsIntentMissing => CurrentIntent == null;
        public bool IsIntentReady => CurrentIntent?.IsReady ?? false;
        public bool IsDead => Health <= 0;
        public bool IsAlive => Health > 0;

        /// <summary>Every flag carried by an active status effect.</summary>
        public StatusFlags StatusFlags {
            get {
                var flags = StatusFlags.None;
                foreach (var statusEffect in _state.StatusEffects) {
                    flags |= statusEffect.Definition.Flags;
                }
                return flags;
            }
        }

        /// <summary>True if any of <paramref name="flags"/> is active.</summary>
        public bool HasStatus(StatusFlags flags) => (StatusFlags & flags) != 0;

        public bool IsActionBlocked(ActionDefinition action) {
            var flags = StatusFlags;
            if ((flags & StatusFlags.BlockAll) != 0) return true;
            if ((flags & StatusFlags.BlockSpells) != 0 && action.Category == ActionCategory.Spell) return true;
            if ((flags & StatusFlags.BlockEquipment) != 0 && action.Category == ActionCategory.Equipment) return true;
            if ((flags & StatusFlags.BlockActorTargeted) != 0 && action.Targeting != null && action.Targeting.TargetsSingleActor) return true;
            return false;
        }

        public void LoadStatTable(StatTable<ActorStat> statTable) {
            Stats = statTable;
            Stats.Calculate();
        }
        public void LoadStatTable(StatProfile<ActorStat> profile) {
            Stats = new StatTable<ActorStat>(profile);
            Stats.Calculate();
        }

        public void InitiateState() {
            _state = new ActorState(Stats);
        }

        /// <summary>Loads a copy of <paramref name="state"/> and applies its status effects to <see cref="Stats"/>, so load the stat table first.</summary>
        public void LoadState(ActorState state) {
            _state = state.Clone();
            foreach (var statusEffect in _state.StatusEffects) {
                statusEffect.ApplyToStatTable(Stats);
            }
        }

        /// <summary>A copy of the current state, e.g. to carry into the next combat.</summary>
        public ActorState SaveState() => _state.Clone();

        public void LoadController(ActorController controller) {
            Controller = controller;
            Controller.Bind(this);
        }

        /// <summary>Counts down temporary values and <see cref="StatusCountdown.Tick"/> status effects. Anything that reaches 0 stays active for this tick and is removed in <see cref="EndStep"/>.</summary>
        public void StartStep() {
            _state.Increment(1);
            IncrementStatusEffects(StatusCountdown.Tick, 1);
        }

        /// <summary>The actor's turn. Ends by counting down <see cref="StatusCountdown.ActorTurn"/> status effects and removing any that expire.</summary>
        public void Increment(int time) {
            if (!HasStatus(StatusFlags.HaltCooldowns)) {
                foreach (var slot in Actions.Slots) {
                    slot.AdvanceCooldown(time);
                }
            }
            if (!HasStatus(StatusFlags.HaltIntent)) {
                CurrentIntent?.Increment(time, Stats.Get(Stat.ActionSpeed).AsPercent());
            }

            // Regen runs in EndStep, after an ailment used up this turn is already gone.
            _regenHaltedThisTurn = HasStatus(StatusFlags.HaltRegen);
            IncrementStatusEffects(StatusCountdown.ActorTurn, time);
            RemoveExpiredStatusEffects(StatusCountdown.ActorTurn);
        }

        public void EndStep() {
            // Checked before removal: an ailment is still active during the tick it expires.
            bool regenHalted = _regenHaltedThisTurn || HasStatus(StatusFlags.HaltRegen);
            _regenHaltedThisTurn = false;
            _state.RemoveExpired();
            RemoveExpiredStatusEffects(StatusCountdown.Tick);
            if (!regenHalted) IncrementRegen(1);
        }

        /**
         * Control
         */
        /// <summary>Base plus temporary.</summary>
        public int GetStateValue(ActorStateValues stateValue) => _state.GetValue(stateValue);
        public int GetBaseStateValue(ActorStateValues stateValue) => _state.GetBaseValue(stateValue);
        public void SetBaseStateValue(ActorStateValues stateValue, int value) => _state.SetBaseValue(stateValue, value);
        /// <summary>Negative changes spend temporary amounts first, then base.</summary>
        public void ChangeStateValue(ActorStateValues stateValue, int value) => _state.ChangeValue(stateValue, value);

        /// <summary>MaxHealth caps base plus temporary health.</summary>
        public void GainHealth(int health) {
            if (health <= 0) return;
            _state.BaseHealth += Math.Min(health, RoomUnderMax(ActorStateValues.Health));
        }

        /// <summary>Spends temporary health first. Dropping to 0 kills the actor and cancels its intent: the dead don't act.</summary>
        public void LoseHealth(int health) {
            if (health <= 0) return;
            _state.Spend(ActorStateValues.Health, health);
            if (IsDead) CurrentIntent = null;
        }

        /// <summary>MaxMana caps base plus temporary mana.</summary>
        public void GainMana(int mana) {
            if (mana <= 0) return;
            _state.BaseMana += Math.Min(mana, RoomUnderMax(ActorStateValues.Mana));
        }

        public void LoseMana(int mana) {
            _state.Spend(ActorStateValues.Mana, mana);
        }

        public void GainBlock(int block) {
            if (block <= 0) return;
            _state.BaseBlock += block;
        }

        public void LoseBlock(int block) {
            _state.Spend(ActorStateValues.Block, block);
        }

        /// <summary>Adds an amount that expires after <paramref name="time"/> ticks. Health and mana are clamped to the room under their max.</summary>
        public void GainTemporaryValue(ActorStateValues stateValue, int value, int time) {
            value = Math.Min(value, RoomUnderMax(stateValue));
            _state.TemporaryValues.AddTimedValue(stateValue, value, time);
        }

        private int RoomUnderMax(ActorStateValues stateValue) {
            return stateValue switch {
                ActorStateValues.Health => Math.Max(Stats.GetValue(Stat.MaxHealth).ToInt() - Health, 0),
                ActorStateValues.Mana => Math.Max(Stats.GetValue(Stat.MaxMana).ToInt() - Mana, 0),
                _ => int.MaxValue,
            };
        }

        public void TakeDamage(Amount damage, DamageInfo damageInfo) {
            ApplyDamage(ModifyIncomingDamage(damage, damageInfo).ToInt(), damageInfo);
        }

        public Amount ModifyOutgoingDamage(Amount damage, DamageInfo damageInfo) {
            damage *= Stats.Get(Stat.OutgoingDamage).AsPercent();

            if (!damageInfo.HasFlags(DamageFlags.IgnoreAmplification) && damageInfo.Types != null) {
                foreach (DamageType type in damageInfo.Types) {
                    if (type != null) {
                        damage = DamageMath.ApplyAmplification(damage, Stats.GetValue(type.AmplificationStat));
                    }
                }
            }
            
            return damage;
        }

        public Amount ModifyIncomingDamage(Amount damage, DamageInfo damageInfo) {
            if (!damageInfo.HasFlags(DamageFlags.IgnoreResistances) && damageInfo.Types != null) {
                // Each type's resistance applies in turn, so reductions multiply.
                foreach (DamageType type in damageInfo.Types) {
                    if (type != null) {
                        damage = DamageMath.ApplyResistance(damage, Stats.GetValue(type.ResistanceStat));
                    }
                }
            }

            damage *= Stats.Get(Stat.IncomingDamage).AsPercent();

            return damage;
        }

        // Takes final processed damage
        private void ApplyDamage(int damage, DamageInfo damageInfo) {
            bool wasAlive = IsAlive;
            int blocked = 0;
            if (!damageInfo.HasFlags(DamageFlags.IgnoreBlock)) {
                blocked = Math.Min(Block, damage);
                LoseBlock(blocked);
                damage -= blocked;
            }

            int health = Health;
            LoseHealth(damage);
            Log(new DamageLog(this, damageInfo, blocked, health - Health, wasAlive && IsDead));
        }

        public void Stagger(int value) {
            CurrentIntent.SetBack(value);
        }

        /**
         * Self State Management
         */
        public void IncrementRegen(int time) {
            _state.HealthRegenCycle -= time;
            if (_state.HealthRegenCycle <= 0) {
                int health = Health;
                GainHealth(Stats.GetValue(Stat.HealthRegen).ToInt());
                LogRegen(ActorStateValues.Health, Health - health);
                _state.HealthRegenCycle += Stats.GetValue(Stat.HealthRegenTime).ToInt();
            }

            _state.ManaRegenCycle -= time;
            if (_state.ManaRegenCycle <= 0) {
                int mana = Mana;
                GainMana(Stats.GetValue(Stat.ManaRegen).ToInt());
                LogRegen(ActorStateValues.Mana, Mana - mana);
                _state.ManaRegenCycle += Stats.GetValue(Stat.ManaRegenTime).ToInt();
            }
        }

        private void LogRegen(ActorStateValues stateValue, int amount) {
            if (amount > 0) Log(new RegenLog(this, stateValue, amount));
        }

        /**
         * Status Effects
         **/
        public void AddStatusEffect(StatusEffect statusEffect) {
            var existing = _state.StatusEffects.Find(se => se.Definition == statusEffect.Definition);
            if (existing != null) {
                existing.AddStacks(statusEffect.Stacks);
                existing.Reload();
                existing.ApplyToStatTable(Stats);
            } else {
                statusEffect.SetTarget(this);
                _state.StatusEffects.Add(statusEffect);
                statusEffect.ApplyToStatTable(Stats);
            }

            // Costs already paid are lost and no cooldown starts.
            if (CurrentIntent != null && IsActionBlocked(CurrentIntent.Slot.Definition)) CurrentIntent = null;
        }

        public void RemoveStatusEffect(StatusEffect statusEffect) {
            _state.StatusEffects.Remove(statusEffect);
            statusEffect.RemoveFromStatTable(Stats);
        }

        private void IncrementStatusEffects(StatusCountdown countdown, int time) {
            foreach (var statusEffect in _state.StatusEffects) {
                if (statusEffect.Definition.Countdown != countdown) continue;
                int stacks = statusEffect.Stacks;
                statusEffect.Increment(time);
                if (statusEffect.Stacks != stacks) statusEffect.ApplyToStatTable(Stats);
            }
        }

        private void RemoveExpiredStatusEffects(StatusCountdown countdown) {
            var expired = _state.StatusEffects
                .Where(effect => effect.Definition.Countdown == countdown && effect.IsExpired)
                .ToList();
            foreach (var statusEffect in expired) {
                RemoveStatusEffect(statusEffect);
                Log(new StatusEffectExpiredLog(this, statusEffect));
            }
        }

        internal void Log(CombatLog log) => Logged?.Invoke(log);

        /**
         * Statics
         */
        public static Actor CreateFrom(IActorSource actorSource) {
            var actor = new Actor { DisplayName = actorSource.DisplayName };
            actor.LoadStatTable(actorSource.CreateStatTable());
            actor.Actions.Rebuild(actorSource.GetActionSources());
            actor.LoadController(actorSource.CreateController());
            actor.Alignment = actorSource.ActorAlignment;
            var state = actorSource is IActorStateSource stateSource ? stateSource.GetActorState() : null;
            if (state != null) {
                actor.LoadState(state);
            } else {
                actor.InitiateState();
            }
            return actor;
        }
    }
}
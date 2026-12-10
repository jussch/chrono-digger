using System;

namespace ChronoDigger.Combat {
    public class StatusEffect {
        public StatusEffectDefinition Definition { get; }
        // Saving this will probably need an id reference rather than the Actor itself.
        public Actor Source { get; }
        public Actor Target { get; private set; }
        public int Stacks { get; private set; }
        /// <summary>Only counts down for <see cref="StatusExpiry.Time"/>.</summary>
        public int TimeLeft { get; private set; }
        /// <summary>Only counts down for <see cref="StatusExpiry.MaxCycles"/>.</summary>
        public int CyclesLeft { get; private set; }
        /// <summary>Ticks since the last cycle. <see cref="Reload"/> keeps it, so reapplying doesn't delay the next cycle.</summary>
        public int CycleProgress { get; private set; }

        public StatusEffect(StatusEffectDefinition definition, int stacks = 0, Actor source = null) {
            Definition = definition;
            Source = source;
            Reload();
            AddStacks(stacks);
        }

        public void SetTarget(Actor target) {
            Target = target;
        }

        /// <summary>Clamps at the definition's max stacks.</summary>
        public void AddStacks(int stacks) {
            Stacks += stacks;
            if (Definition.HasMaxStacks) Stacks = Math.Min(Stacks, Definition.MaxStacks);
        }

        public void Increment(int time) {
            for (int tick = 0; tick < time; tick++) {
                if (IsExpired) return;
                ProcessTick();
            }
        }

        /// <summary>Restarts the duration (ticks or cycles) without touching stacks or cycle progress.</summary>
        public void Reload() {
            TimeLeft = Definition.Expiry == StatusExpiry.Time ? Definition.BaseTime : 0;
            CyclesLeft = Definition.Expiry == StatusExpiry.MaxCycles ? Definition.BaseTime : 0;
        }

        public void ApplyToStatTable(StatTable<ActorStat> statTable) {
            foreach (var statMod in Definition.StatModifiers) {
                // TODO: These will need descriptors later.
                if (Definition.StacksMultiplyModifiers) {
                    statMod.RetrieveStatFromTable(statTable).Add(Definition, statMod.Modifier.MultiplyScalar(Stacks));
                } else {
                    statMod.RetrieveStatFromTable(statTable).Add(Definition, statMod.Modifier);
                }
            }

            statTable.Calculate();
        }

        public void RemoveFromStatTable(StatTable<ActorStat> statTable) {
            foreach (var statMod in Definition.StatModifiers) {
                statMod.RetrieveStatFromTable(statTable).Remove(Definition);
            }

            statTable.Calculate();
        }

        public bool IsExpired {
            get {
                switch (Definition.Expiry) {
                    case StatusExpiry.Time: return TimeLeft <= 0;
                    case StatusExpiry.MaxCycles: return CyclesLeft <= 0;
                    case StatusExpiry.NoStacks: return Stacks <= 0;
                    default: return false;
                }
            }
        }

        private void ProcessTick() {
            if (Definition.Expiry == StatusExpiry.Time) TimeLeft -= 1;
            if (!Definition.HasCycles) return;

            CycleProgress += 1;
            if (CycleProgress < Definition.CycleTime) return;
            CycleProgress = 0;
            ProcessCycle();
        }

        private void ProcessCycle() {
            if (Definition.CycleEffects.Count > 0) {
                Target?.Log(new StatusEffectCycledLog(Target, this));
                var context = GetEffectContext();
                foreach (var cycleEffect in Definition.CycleEffects) {
                    cycleEffect.Apply(context);
                }
            }

            Stacks = Math.Max(0, Stacks - Definition.CycleStacksLost);
            if (Definition.Expiry == StatusExpiry.MaxCycles) CyclesLeft -= 1;
        }

        private StatTable<ItemStat> GetStatTable() => new StatTable<ItemStat>((Stat.Stacks, Stacks));
        private EffectContext GetEffectContext() => EffectContext.Create(
            Source,
            Target,
            Definition,
            Definition.CycleEffectParameters.Tabulate(null, GetStatTable()));
    }
}

using System.Collections.Generic;
using Marple.Core;

namespace ChronoDigger.Combat {
    /// <summary>Stand-in for action assets. The only place that constructs action definitions.</summary>
    public static class SampleActionData {
        /**
         * Parameters
         */
        public static readonly ParameterDefinition DamageParam = new ParameterDefinition();
        public static readonly ParameterDefinition BlockParam = new ParameterDefinition();
        public static readonly ParameterDefinition EffectParam = new ParameterDefinition();
        public static readonly ParameterDefinition HealParam = new ParameterDefinition();
        public static readonly ParameterDefinition CooldownParam = new ParameterDefinition();

        /**
         * Statuses
         */
        public static readonly StatusEffectDefinition VulnerableState = new StatusEffectDefinition() {
            DisplayName = "Vulnerable",
            BaseTime = 0,
            StacksMultiplyModifiers = false,
            StatModifiers = new List<StatModifier<ActorStat>> {
                StatModifier<ActorStat>.Create(Stat.IncomingDamage, AmountModifier.Diminishing(0.5))
            },
        }.SetToStacksAsTime();
        public static readonly StatusEffectDefinition WeakState = new StatusEffectDefinition() {
            DisplayName = "Weak",
            BaseTime = 0,
            StacksMultiplyModifiers = false,
            StatModifiers = new List<StatModifier<ActorStat>> {
                StatModifier<ActorStat>.Create(Stat.OutgoingDamage, AmountModifier.Stacking(-0.3))
            },
        }.SetToStacksAsTime();

        public static readonly StatusEffectDefinition BurningState = new StatusEffectDefinition() {
            DisplayName = "Burning",
            Expiry = StatusExpiry.MaxCycles,
            BaseTime = 3,
            CycleTime = 3,
            CycleEffectParameters = new ParameterProfile()
                .Add(DamageParam, 0).Add(DamageParam, (Stat.Stacks, 1)),
            CycleEffects = new List<ActionEffect>() {
                new DamageEffect() { Value = DamageParam, Descriptor = DamageDescriptor.Create(SampleStatData.Fire, DamageFlags.IgnoreAmplification) },
            },
        };

        public static readonly StatusEffectDefinition EmpoweredState = new StatusEffectDefinition() {
            DisplayName = "Empowered",
            StacksMultiplyModifiers = false,
            StatModifiers = new() {
                (Stat.OutgoingDamage, AmountModifier.Stacking(0.25)),
                (Stat.PhysicalAmplification, AmountModifier.Stacking(0.6)),
            },
        }.SetToStacksAsTime();

        /**
         * Ailments
         */
        public static readonly StatusEffectDefinition DazedState = Ailment("Dazed", StatusFlags.HaltIntent);
        public static readonly StatusEffectDefinition FrozenState = Ailment("Frozen",
            StatusFlags.HaltIntent | StatusFlags.HaltCooldowns | StatusFlags.HaltRegen);
        public static readonly StatusEffectDefinition StunnedState = Ailment("Stunned", StatusFlags.BlockAll);
        public static readonly StatusEffectDefinition SeveredState = Ailment("Severed", StatusFlags.HaltCooldowns);
        public static readonly StatusEffectDefinition BlindedState = Ailment("Blinded", StatusFlags.BlockActorTargeted);
        public static readonly StatusEffectDefinition SilencedState = Ailment("Silenced", StatusFlags.BlockSpells);
        public static readonly StatusEffectDefinition DisarmedState = Ailment("Disarmed", StatusFlags.BlockEquipment);
        public static readonly StatusEffectDefinition SlowedState = new StatusEffectDefinition() {
            DisplayName = "Slowed",
            BaseTime = 0,
            Countdown = StatusCountdown.ActorTurn,
            StatModifiers = new List<StatModifier<ActorStat>> {
                StatModifier<ActorStat>.Create(Stat.ActionSpeed, AmountModifier.Stacking(-0.5))
            },
        }.SetToStacksAsTime();

        public static readonly StatusEffectDefinition[] Ailments = {
            DazedState, FrozenState, StunnedState, SeveredState, BlindedState, SilencedState, DisarmedState, SlowedState,
        };

        private static StatusEffectDefinition Ailment(string name, StatusFlags flags) => new StatusEffectDefinition {
            DisplayName = name, BaseTime = 0, Flags = flags, Countdown = StatusCountdown.ActorTurn,
        }.SetToStacksAsTime();

        /**
         * Actions
         */
        public static readonly ActionDefinition SwingSword = new ActionDefinition {
            DisplayName = "Swing Sword", Category = ActionCategory.Equipment, Windup = 2, Cooldown = 0,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 6, 2)
                .Add(DamageParam, (Stat.Warrior, 1)),
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = { new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Physical } },
        };
        
        public static readonly ActionDefinition QuickStab = new ActionDefinition {
            DisplayName = "QuickStab", Category = ActionCategory.Equipment, Windup = 1, Cooldown = CooldownParam,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 6, 2)
                .Add(DamageParam, (Stat.Warrior, 1))
                .Add(CooldownParam, 6)
                .Add(CooldownParam, (Stat.ItemLevel, -1, 2, 2)),
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = { new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Physical } },
        };

        public static readonly ActionDefinition Parry = new ActionDefinition {
            DisplayName = "Parry", Category = ActionCategory.Equipment, Windup = 1, Cooldown = 5,
            ParameterProfile = ParameterProfile.LevelBonusProfile(BlockParam, 12, 3)
                .Add(BlockParam, (Stat.Warrior, 1)),
            Targeting = new SelfTargeting(),
            Effects = { new GainTemporaryStateValueEffect() { ValueType = ActorStateValues.Block, Value = BlockParam, Time = 2 } },
        };
        
        public static readonly ActionDefinition FlashParry = new ActionDefinition {
            DisplayName = "Flash Parry", Category = ActionCategory.Equipment, Windup = 0, Cooldown = 12,
            ParameterProfile = ParameterProfile.LevelBonusProfile(BlockParam, 4, 1)
                .Add(BlockParam, (Stat.Warrior, 1, 2)),
            Targeting = new SelfTargeting(),
            Effects = { new GainTemporaryStateValueEffect() { ValueType = ActorStateValues.Block, Value = BlockParam, Time = 2 } },
        };

        public static readonly ActionDefinition Guard = new ActionDefinition {
            DisplayName = "Guard", Category = ActionCategory.Equipment, Windup = 2, Cooldown = 10,
            ParameterProfile = ParameterProfile.LevelBonusProfile(BlockParam, 15, 3)
                .Add(BlockParam, (Stat.Warrior, 1)),
            Targeting = new SelfTargeting(),
            Effects = {
                new GainTemporaryStateValueEffect() { ValueType = ActorStateValues.Block, Value = BlockParam, Time = 5 }
            },
        };

        public static readonly ActionDefinition ShieldBash = new ActionDefinition {
            DisplayName = "Shield Bash", Category = ActionCategory.Equipment, Windup = 2, Cooldown = 12,
            ParameterProfile = ParameterProfile.LevelBonusProfile(EffectParam, 6, 1),
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = {
                // new ApplyStatusEffect() { StatusEffectDefinition = StunnedState, Stacks = 1 },
                new StaggerEffect() { Value = 3 },
                new ApplyStatusEffect() { StatusEffectDefinition = VulnerableState, Stacks = EffectParam },
            },
        };

        public static readonly ActionDefinition CastFireball = new ActionDefinition {
            DisplayName = "Cast Fireball", Category = ActionCategory.Spell, Windup = 3, Cooldown = 0,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 8, 3)
                .Add(DamageParam, (Stat.Wizardry, 1))
                .Add(EffectParam, 3).Add(EffectParam, (Stat.ItemLevel, 1)),
            Targeting = new SingleActorTargeting { Range = 3 },
            Costs = { new ActorStateCost { StateValueType = ActorStateValues.Mana, Cost = 3 } },
            Effects = {
                new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Fire },
                new ApplyStatusEffect() { StatusEffectDefinition = BurningState, Stacks = EffectParam },
            },
        };
        
        public static readonly ActionDefinition CastMagicMissile = new ActionDefinition {
            DisplayName = "Cast Magic Missile", Category = ActionCategory.Spell, Windup = 2, Cooldown = 0,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 10, 2)
                .Add(DamageParam, (Stat.Wizardry, 1)),
            Targeting = new SingleActorTargeting { Range = 3 },
            Costs = { new ActorStateCost { StateValueType = ActorStateValues.Mana, Cost = 4 } },
            Effects = { new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Magical } },
        };

        public static readonly ActionDefinition CastIceBlast = new ActionDefinition {
            DisplayName = "Cast Ice Blast", Category = ActionCategory.Spell, Windup = 4, Cooldown = 8,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 20, 5)
                .Add(DamageParam, (Stat.Wizardry, 2)),
            Targeting = new SingleActorTargeting { Range = 3 },
            Costs = { new ActorStateCost { StateValueType = ActorStateValues.Mana, Cost = 8 } },
            Effects = {
                new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Cold },
                new ApplyStatusEffect { StatusEffectDefinition = SlowedState, Stacks = 4 },
            },
        };

        public static readonly ActionDefinition CastThunderClap = new ActionDefinition {
            DisplayName = "Cast Thunder Clap", Category = ActionCategory.Spell, Windup = 3, Cooldown = 12,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 10, 2)
                .Add(DamageParam, (Stat.Wizardry, 1)),
            Targeting = new AllActorsTargeting() { TargetAlignment = ActorAlignmentTargetTypes.Foe},
            Costs = { new ActorStateCost { StateValueType = ActorStateValues.Mana, Cost = 5 } },
            Effects = {
                new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Lightning },
                new ApplyStatusEffect { StatusEffectDefinition = DazedState, Stacks = 1 },
            },
        };
        
        public static readonly ActionDefinition CastEmpower = new ActionDefinition {
            DisplayName = "Cast Empower", Category = ActionCategory.Spell, Windup = 2, Cooldown = 20,
            ParameterProfile = new ParameterProfile()
                .Add(EffectParam, 10).Add(EffectParam, (Stat.ItemLevel, 2)).Add(EffectParam, (Stat.Wizardry, 1)),
            Targeting = new SelfTargeting(),
            Costs = { new ActorStateCost { StateValueType = ActorStateValues.Mana, Cost = 6 } },
            Effects = { new ApplyStatusEffect() { StatusEffectDefinition = EmpoweredState, Stacks = EffectParam } },
        };

        public static readonly ActionDefinition DrinkHealingPotion = new ActionDefinition {
            DisplayName = "Drink Healing Potion", Category = ActionCategory.Equipment, Windup = 1, Cooldown = 0,
            Targeting = new SelfTargeting(),
            Costs = { new ConsumeSourceCost { Amount = 1 } },
        };

        /**
         * Enemies
         */
        public static readonly ActionDefinition GoblinStab = new ActionDefinition {
            DisplayName = "Goblin Stab", Windup = 2, Cooldown = 0,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 4, 1),
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = { new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Physical } },
        };

        public static readonly ActionDefinition GoblinRansack = new ActionDefinition {
            DisplayName = "Goblin Ransack", Windup = 5, Cooldown = 0,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 3, 1, 2),
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = { new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Physical, Repeats = 4} },
        };

        public static readonly ActionDefinition ZombieClaw = new ActionDefinition {
            DisplayName = "Zombie Claw", Windup = 3, Cooldown = 0,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 8, 2),
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = { new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Physical } },
        };

        public static readonly ActionDefinition InfectiousBite = new ActionDefinition {
            DisplayName = "Infectious Bite", Windup = 4, Cooldown = 5,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 6, 2),
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = {
                new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Physical },
                new ApplyStatusEffect { StatusEffectDefinition = VulnerableState, Stacks = 6 },
            },
        };

        public static readonly ActionDefinition ShamanFirebolt = new ActionDefinition {
            DisplayName = "Shaman Firebolt", Category = ActionCategory.Spell, Windup = 5, Cooldown = 2,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 10, 3),
            Targeting = new SingleActorTargeting { Range = 4 },
            Effects = { new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Fire } },
        };

        public static readonly ActionDefinition ShamanHeal = new ActionDefinition {
            DisplayName = "Shaman Heal", Category = ActionCategory.Spell, Windup = 3, Cooldown = 8,
            ParameterProfile = ParameterProfile.LevelBonusProfile(HealParam, 8, 2),
            Targeting = new AllActorsTargeting
                { TargetAlignment = ActorAlignmentTargetTypes.Ally, AllowTargetSelf = true },
            Effects = { new HealEffect { Value = HealParam } },
        };

        public static readonly ActionDefinition LegionaireGuard = new ActionDefinition {
            DisplayName = "Guard", Windup = 2, Cooldown = 12,
            ParameterProfile = ParameterProfile.LevelBonusProfile(BlockParam, 12, 3),
            Targeting = new SelfTargeting(),
            Effects = {
                new GainTemporaryStateValueEffect() { ValueType = ActorStateValues.Block, Value = BlockParam, Time = 5 }
            },
        };

        public static readonly ActionDefinition LegionaireLegSweep = new ActionDefinition {
            DisplayName = "Leg Sweep", Windup = 3, Cooldown = 10,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 8, 2),
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = {
                new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Physical },
                new ApplyStatusEffect { StatusEffectDefinition = WeakState, Stacks = 3 },
            },
        };

        public static readonly ActionDefinition LegionaireSlam = new ActionDefinition {
            DisplayName = "Slam", Windup = 4, Cooldown = 0,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 20, 2),
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = {
                new DamageEffect { Value = DamageParam, Descriptor = SampleStatData.Physical },
            },
        };

        /// <summary>What a sword grants: Swing and Parry.</summary>
        public static readonly ActionDefinition[] SwordActions = { SwingSword, Parry };
        public static readonly ActionDefinition[] DaggerActions = { QuickStab, FlashParry };
        public static readonly ActionDefinition[] ShieldActions = { Guard, ShieldBash };

        public static readonly ActionDefinition[] GoblinActions = { GoblinStab, GoblinRansack };
        public static readonly ActionDefinition[] ZombieActions = { InfectiousBite, ZombieClaw };
        public static readonly ActionDefinition[] GoblinShamanActions = { ShamanFirebolt, ShamanHeal };
        public static readonly ActionDefinition[] LegionaireActions = { LegionaireGuard, LegionaireSlam, LegionaireLegSweep };
    }
}

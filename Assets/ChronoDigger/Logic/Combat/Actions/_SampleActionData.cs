using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>Stand-in for action assets. The only place that constructs action definitions.</summary>
    public static class SampleActionData {
        /**
         * Parameters
         */
        public static readonly ParameterDefinition DamageParam = new ParameterDefinition();
        public static readonly ParameterDefinition BlockParam = new ParameterDefinition();

        /**
         * Statuses
         */
        public static readonly StatusEffectDefinition Vulnerable = new StatusEffectDefinition() {
            DisplayName = "Vulnerable",
            BaseTime = 0,
            UsesStacksAsTime = true,
            StacksMultiplyModifiers = false,
            StatModifiers = new List<StatModifier<ActorStat>> {
                // Fill me in!
            },
        };

        /**
         * Actions
         */
        public static readonly ActionDefinition SwingSword = new ActionDefinition {
            DisplayName = "Swing Sword", Windup = 2, Cooldown = 0,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 6, 2),
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = { new DamageEffect { Value = DamageParam } },
        };

        public static readonly ActionDefinition Parry = new ActionDefinition {
            DisplayName = "Parry", Windup = 1, Cooldown = 5,
            ParameterProfile = ParameterProfile.LevelBonusProfile(BlockParam, 12, 3),
            Targeting = new SelfTargeting(),
            Effects = { new GainTemporaryStateValueEffect() { ValueType = ActorStateValues.Block, Value = BlockParam, Time = 2 } },
        };

        public static readonly ActionDefinition Guard = new ActionDefinition {
            DisplayName = "Guard", Windup = 2, Cooldown = 10,
            ParameterProfile = ParameterProfile.LevelBonusProfile(BlockParam, 15, 3),
            Targeting = new SelfTargeting(),
            Effects = {
                new GainTemporaryStateValueEffect() { ValueType = ActorStateValues.Block, Value = BlockParam, Time = 5 }
            },
        };

        public static readonly ActionDefinition CastFireball = new ActionDefinition {
            DisplayName = "Cast Fireball", Windup = 3, Cooldown = 0,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 12, 3),
            Targeting = new SingleActorTargeting { Range = 3 },
            Costs = { new ActorStateCost { StateValueType = ActorStateValues.Mana, Cost = 3 } },
            Effects = { new DamageEffect { Value = DamageParam, DamageDescriptor = SampleStatData.Fire } },
        };

        public static readonly ActionDefinition CastIceBlast = new ActionDefinition {
            DisplayName = "Cast Ice Blast", Windup = 4, Cooldown = 8,
            ParameterProfile = ParameterProfile.LevelBonusProfile(DamageParam, 20, 5),
            Targeting = new SingleActorTargeting { Range = 3 },
            Costs = { new ActorStateCost { StateValueType = ActorStateValues.Mana, Cost = 8 } },
            Effects = { new DamageEffect { Value = DamageParam, DamageDescriptor = SampleStatData.Fire } },
        };

        public static readonly ActionDefinition DrinkHealingPotion = new ActionDefinition {
            DisplayName = "Drink Healing Potion", Windup = 1, Cooldown = 0,
            Targeting = new SelfTargeting(),
            Costs = { new ConsumeSourceCost { Amount = 1 } },
        };

        /**
         * Enemies
         */
        public static readonly ActionDefinition GoblinStab = new ActionDefinition {
            DisplayName = "Goblin Stab", Windup = 2, Cooldown = 0,
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = { new DamageEffect { Value = 4 } },
        };

        public static readonly ActionDefinition GoblinRansack = new ActionDefinition {
            DisplayName = "Goblin Ransack", Windup = 5, Cooldown = 0,
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = { new DamageEffect { Value = 3, Repeats = 4} },
        };

        public static readonly ActionDefinition ZombieClaw = new ActionDefinition {
            DisplayName = "Zombie Claw", Windup = 3, Cooldown = 0,
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = { new DamageEffect { Value = 8 } },
        };

        public static readonly ActionDefinition InfectiousBite = new ActionDefinition {
            DisplayName = "Infectious Bite", Windup = 4, Cooldown = 3,
            Targeting = new SingleActorTargeting { Range = 1 },
            Effects = { new DamageEffect { Value = 8 } },
        };

        public static readonly ActionDefinition ShamanFirebolt = new ActionDefinition {
            DisplayName = "Shaman Firebolt", Windup = 5, Cooldown = 2,
            Targeting = new SingleActorTargeting { Range = 4 },
            Effects = { new DamageEffect { Value = 10, DamageDescriptor = SampleStatData.Fire } },
        };

        /// <summary>What a sword grants: Swing and Parry.</summary>
        public static readonly ActionDefinition[] SwordActions = { SwingSword, Parry };
        public static readonly ActionDefinition[] ShieldActions = { SwingSword, Parry };
    }
}

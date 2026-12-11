using System.Collections.Generic;
using ChronoDigger.Combat;
using Marple.Core;

namespace ChronoDigger.Tests {
    /// <summary>
    /// The one place tests construct their own definitions, profiles, status effect and action definitions.
    /// In Unity this becomes ScriptableObject.CreateInstance.
    /// </summary>
    internal static class TestStats {
        public static ActorStat Create(string name, double defaultValue = 0)
            => new ActorStat { DisplayName = name, DefaultValue = defaultValue };

        public static ItemStat CreateItem(string name, double defaultValue = 0)
            => new ItemStat { DisplayName = name, DefaultValue = defaultValue };

        public static StatModifier<TStat> Derive<TStat>(TStat source, TStat stat, AmountModifier modifier)
                where TStat : StatDefinition<TStat> {
            var derivation = new StatModifier<TStat> { Stat = stat, Modifier = modifier };
            source.Derivations.Add(derivation);
            return derivation;
        }

        public static StatProfile<ActorStat> Profile(params (ActorStat stat, double value)[] overrides)
            => Profile<ActorStat>(overrides);

        public static StatProfile<ItemStat> ItemProfile(params (ItemStat stat, double value)[] overrides)
            => Profile<ItemStat>(overrides);

        public static StatModifierProfile<ItemStat, ActorStat> ModifierProfile(
                params (ActorStat target, StatModifier<ItemStat>[] modifiers)[] entries) {
            var profile = new StatModifierProfile<ItemStat, ActorStat>();
            foreach (var (target, modifiers) in entries)
                profile.Add(target, modifiers);
            return profile;
        }

        public static DamageType DamageType(string name, ActorStat resistanceStat, ActorStat amplificationStat = null)
            => new DamageType { DisplayName = name, ResistanceStat = resistanceStat, AmplificationStat = amplificationStat };

        public static ParameterDefinition Parameter(string name, double defaultValue = 0)
            => new ParameterDefinition { DisplayName = name, DefaultValue = defaultValue };

        public static ParameterProfile ParameterProfile(params (ParameterDefinition parameter, double value)[] entries) {
            var profile = new ParameterProfile { Parameters = new List<ParameterProfile.Entry>() };
            foreach (var (parameter, value) in entries)
                profile.Parameters.Add(new ParameterProfile.Entry(parameter, value));
            return profile;
        }

        public static StatusEffectDefinition StatusEffect(params (ActorStat stat, AmountModifier modifier)[] modifiers) {
            var definition = new StatusEffectDefinition { StatModifiers = new List<StatModifier<ActorStat>>() };
            foreach (var (stat, modifier) in modifiers)
                definition.StatModifiers.Add(new StatModifier<ActorStat> { Stat = stat, Modifier = modifier });
            return definition;
        }

        /// <summary>A flag-only status effect timed by its stacks.</summary>
        public static StatusEffectDefinition Ailment(StatusFlags flags, StatusCountdown countdown = StatusCountdown.ActorTurn)
            => new StatusEffectDefinition {
                DisplayName = "Test Ailment", BaseTime = 0, Expiry = StatusExpiry.NoStacks, CycleStacksLost = 1,
                Flags = flags, Countdown = countdown,
            };

        public static ActionDefinition Action(TargetingRule targeting, int windup = 0, int cooldown = 0,
                params ActionCost[] costs) {
            return new ActionDefinition {
                DisplayName = "Test Action", Targeting = targeting, Windup = windup, Cooldown = cooldown,
                Costs = new List<ActionCost>(costs),
            };
        }

        public static TraitDefinition Trait(string name) => new TraitDefinition { DisplayName = name };

        public static TraitUpgradeDefinition TraitUpgrade(int maxLevel = 1, ParameterProfile parameters = null,
                params UpgradeEffect[] effects) {
            return new TraitUpgradeDefinition {
                DisplayName = "Test Upgrade", MaxLevel = maxLevel,
                ParameterProfile = parameters ?? new ParameterProfile(),
                Effects = new List<UpgradeEffect>(effects),
            };
        }

        public static SpellDefinition Spell(params TraitEntry[] traits)
            => new SpellDefinition { DisplayName = "Test Spell", ProvidedActions = new ActionDefinition[0],
                Traits = new List<TraitEntry>(traits) };

        public static EquipmentDefinition Equipment(params TraitEntry[] traits)
            => new EquipmentDefinition { DisplayName = "Test Equipment", ProvidedActions = new ActionDefinition[0],
                StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(), Traits = new List<TraitEntry>(traits) };

        private static StatProfile<TStat> Profile<TStat>((TStat stat, double value)[] overrides)
                where TStat : StatDefinition<TStat> {
            var profile = new StatProfile<TStat>();
            foreach (var (stat, value) in overrides)
                profile.Add(stat, value);
            return profile;
        }
    }
}

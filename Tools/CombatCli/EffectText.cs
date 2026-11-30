using System.Collections.Generic;
using System.Linq;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    /// <summary>Reads out what an action's effects will do, e.g. "4 damage" or "15 Fire damage, 8 block".</summary>
    public static class EffectText {
        public static string For(ActionDefinition definition, ActionContext context) {
            var parts = definition.Effects.Select(effect => Describe(effect, context)).ToList();
            return parts.Count > 0 ? string.Join(", ", parts) : "no effect";
        }

        private static string Describe(ActionEffect effect, ActionContext context) {
            switch (effect) {
                case DamageEffect damage: {
                    int value = damage.Value.GetValue(context).ToInt();
                    int repeats = damage.Repeats.GetValue(context).ToInt();
                    var type = damage.DamageDescriptor.Type;
                    string amount = repeats > 1 ? $"{repeats}x{value}" : value.ToString();
                    return type != null ? $"{amount} {type.DisplayName} damage" : $"{amount} damage";
                }
                case GainStateValueEffect gain:
                    return $"{gain.Value.GetValue(context).ToInt()} {gain.ValueType.ToString().ToLowerInvariant()}";
                case ApplyStatusEffect status:
                    return $"{status.Stacks.GetValue(context).ToInt()} status stacks";
                default:
                    return effect.GetType().Name;
            }
        }
    }
}

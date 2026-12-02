using System.Collections.Generic;
using System.Linq;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    /// <summary>Reads out what an action's effects will do, e.g. "4 damage" or "15 Fire damage, 8 block".</summary>
    public static class EffectText {
        public static string For(ActionDefinition definition, ActionContext context) {
            var parts = definition.Effects.Select(effect => effect.GetEffectText(context)).ToList();
            return parts.Count > 0 ? string.Join(", ", parts) : "no effect";
        }

        public static string For(ActionDefinition definition, ActionContext context, Actor target) {
            var parts = definition.Effects.Select(effect => effect.GetEffectText(context, target)).ToList();
            return parts.Count > 0 ? string.Join(", ", parts) : "no effect";
        }
    }
}

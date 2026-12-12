using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    /// <summary>
    /// Shows an intent's windup as pips, e.g. "[xx-]".
    /// Players see their action's name; enemies show what it will do: "[x-] -> 4 damage".
    /// </summary>
    public static class IntentText {
        public static string For(Intent intent, CombatState state) {
            string pips = CliUtils.PipsPartial(intent.Windup, intent.TimeRemaining, intent.GetActionSpeed(), intent.PartialWindup);
            var definition = intent.Slot.Definition;
            if (state.IsPlayer(intent.Owner)) return $"{pips} {definition.DisplayName}";

            var context = new ActionContext(intent.Owner, intent.Slot, state);
            var targets = intent.Targets.Resolve(state);
            string effects = EffectText.For(definition, context.GenerateEffectContext(targets.Count == 1 ? targets[0] : null));
            return $"{pips} -> {effects}";
        }
    }
}

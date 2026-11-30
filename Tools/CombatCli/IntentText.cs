using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    /// <summary>
    /// Shows an intent's windup as pips, "x" per tick done and "-" per tick left, e.g. "[xx-]".
    /// Players see their action's name; enemies show what it will do: "[x-] -> 4 damage".
    /// </summary>
    public static class IntentText {
        public static string For(Intent intent, CombatState state) {
            string pips = Pips(intent);
            var definition = intent.Slot.Definition;
            if (state.IsPlayer(intent.Owner)) return $"{pips} {definition.DisplayName}";

            var context = new ActionContext(intent.Owner, intent.Slot, state);
            return $"{pips} -> {EffectText.For(definition, context)}";
        }

        public static string Pips(Intent intent) => Pips(intent.Windup, intent.TimeRemaining);
        public static string Pips(int total) => Pips(total, total);
        public static string Pips(int windup, int timeRem) {
            int done = windup - timeRem;
            return $"[{new string('x', done)}{new string('-', timeRem)}]";
        }
    }
}

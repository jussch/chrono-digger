using System;
using System.IO;
using System.Linq;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    public class StatusRenderer {
        private readonly TextWriter _out;

        public StatusRenderer(TextWriter output) {
            _out = output;
        }

        public void Render(CombatState state) {
            var statuses = state.Actors.Select(StatusText).ToList();
            int statusWidth = Math.Max("Status".Length, statuses.Max(s => s.Length));

            _out.WriteLine();
            _out.WriteLine($"--- Status (tick {state.CurrentTick}) ---");
            _out.WriteLine($"{"Actor",-18} {"Row",4}  {"HP",-8} {"Mana",-7} {"Block",5}  {"Status".PadRight(statusWidth)}  Intent");
            for (int i = 0; i < state.Actors.Count; i++) {
                var actor = state.Actors[i];
                string hp = $"{actor.Health}/{actor.Stats.GetValue(Stat.MaxHealth).ToInt()}";
                string mana = state.IsPlayer(actor) ? $"{actor.Mana}/{actor.Stats.GetValue(Stat.MaxMana).ToInt()}" : "--";
                string intent = actor.IsDead ? "[DEAD]" : actor.CurrentIntent == null ? "-" : IntentText.For(actor.CurrentIntent, state);
                _out.WriteLine($"{ActorLabel.For(actor, state),-18} {actor.Position.Row,4}  {hp,-8} {mana,-7} {actor.Block,5}  {statuses[i].PadRight(statusWidth)}  {intent}");
            }
        }

        /// <summary>
        /// Each effect as "stacks-initials", plus what's left of its duration:
        /// ".ticks" for Time (e.g. "5-We.10"), ".cycles[pips]" for MaxCycles (e.g. "10-Bu.2[x--]").
        /// </summary>
        private static string StatusText(Actor actor) {
            if (actor.StatusEffects.Count == 0) return "-";
            return string.Join(" ", actor.StatusEffects.Select(effect => {
                string name = effect.Definition.DisplayName;
                string initial = string.IsNullOrEmpty(name) ? "?" : name.Substring(0, Math.Min(2, name.Length));
                return $"{effect.Stacks}-{initial}{DurationText(effect)}";
            }));
        }

        private static string DurationText(StatusEffect effect) {
            switch (effect.Definition.Expiry) {
                case StatusExpiry.Time: return $".{effect.TimeLeft}";
                case StatusExpiry.MaxCycles: return $".{effect.CyclesLeft}{CyclePips(effect)}";
                default: return "";
            }
        }

        private static string CyclePips(StatusEffect effect) {
            if (!effect.Definition.HasCycles) return "";
            int cycleTime = effect.Definition.CycleTime;
            return CliUtils.Pips(cycleTime, cycleTime - effect.CycleProgress);
        }
    }
}

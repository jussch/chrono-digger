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

        /// <summary>Each effect as "stacks-initial", e.g. "3-W 2-V".</summary>
        private static string StatusText(Actor actor) {
            if (actor.StatusEffects.Count == 0) return "-";
            return string.Join(" ", actor.StatusEffects.Select(effect => {
                string name = effect.Definition.DisplayName;
                string initial = string.IsNullOrEmpty(name) ? "?" : name[0].ToString() + name[1].ToString();
                return $"{effect.Stacks}-{initial}";
            }));
        }
    }
}

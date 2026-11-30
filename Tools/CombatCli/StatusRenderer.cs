using System;
using System.IO;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    public class StatusRenderer {
        private readonly TextWriter _out;

        public StatusRenderer(TextWriter output) {
            _out = output;
        }

        public void Render(CombatState state) {
            _out.WriteLine();
            _out.WriteLine($"=== Tick {state.CurrentTick} ===");
            _out.WriteLine($"{"Actor",-18} {"Row",4}  {"HP",-8} {"Mana",-7} {"Block",5}  Intent");
            foreach (var actor in state.Actors) {
                string hp = $"{actor.Health}/{actor.Stats.GetValue(Stat.MaxHealth).ToInt()}";
                string mana = $"{actor.Mana}/{actor.Stats.GetValue(Stat.MaxMana).ToInt()}";
                string intent = actor.IsDead ? "[DEAD]" : DescribeIntent(actor.CurrentIntent, state);
                _out.WriteLine($"{ActorLabel.For(actor, state),-18} {actor.Position.Row,4}  {hp,-8} {mana,-7} {actor.Block,5}  {intent}");
            }
        }

        private static string DescribeIntent(Intent intent, CombatState state) {
            if (intent == null) return "-";
            string ticks = intent.TimeRemaining == 1 ? "1 tick" : $"{intent.TimeRemaining} ticks";
            return $"{intent.Slot.Definition.DisplayName} -> {ActorLabel.For(intent.Targets, state)} (in {ticks})";
        }
    }
}

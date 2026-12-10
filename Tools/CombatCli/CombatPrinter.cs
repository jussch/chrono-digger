using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    /// <summary>
    /// Prints each tick and each action that fires. Changes are found by diffing every actor's
    /// health, block and mana around the firing, so any effect or number of targets is reported.
    /// Pauses briefly after each action so resolutions read one at a time. Also prints combat logs
    /// (regen, status damage, cycles, expiries), skipping damage logs while an action fires since
    /// the diff already shows them.
    /// </summary>
    public class CombatPrinter {
        private readonly CombatState _state;
        private readonly TextWriter _out;
        private readonly int _actionDelayMs;
        private readonly Dictionary<Actor, (int health, int block, int mana)> _before =
            new Dictionary<Actor, (int health, int block, int mana)>();
        private bool _intentFiring;

        public CombatPrinter(CombatEngine engine, TextWriter output, int actionDelayMs) {
            _state = engine.State;
            _out = output;
            _actionDelayMs = actionDelayMs;
            engine.TickStarted += OnTickStarted;
            engine.ActorProcessed += OnActorProcessed;
            engine.IntentFiring += OnIntentFiring;
            engine.IntentFired += OnIntentFired;
            engine.TickEnded += OnTickEnded;
            engine.Logged += OnLogged;
        }

        private void OnTickStarted(int tick) {
            _out.WriteLine();
            _out.WriteLine($"=== Tick {tick} ===");
        }

        private void OnTickEnded(int tick) {
            // foreach (var actor in _state.Actors) {
            //     if (actor.IsDead || actor.CurrentIntent == null) continue;
            //     _out.WriteLine($"{ActorLabel.For(actor, _state),-18} {IntentText.For(actor.CurrentIntent, _state)}");
            // }
        }

        private void OnActorProcessed(Actor actor) {
            if (actor.IsIntentReady || actor.IsIntentMissing) return;
            _out.WriteLine($"{ActorLabel.For(actor, _state),-18} {IntentText.For(actor.CurrentIntent, _state)}");
        }

        private void OnIntentFiring(Intent intent) {
            _intentFiring = true;
            _before.Clear();
            foreach (var actor in _state.Actors) {
                _before[actor] = (actor.Health, actor.Block, actor.Mana);
            }
        }

        private void OnIntentFired(Intent intent) {
            _intentFiring = false;
            var changes = _state.Actors.Select(Describe).Where(change => change != null).ToList();
            string result = changes.Count > 0 ? string.Join("; ", changes) : "no effect";
            _out.WriteLine($"  {ActorLabel.For(intent.Owner, _state)}: {intent.Slot.Definition.DisplayName}"
                + $" -> {ActorLabel.For(intent.Targets, _state)}  [{result}]");
            if (_actionDelayMs > 0) Thread.Sleep(_actionDelayMs);
        }

        private void OnLogged(CombatLog log) {
            string actor = ActorLabel.For(log.Actor, _state);
            switch (log) {
                case DamageLog damage:
                    if (_intentFiring) return;
                    _out.WriteLine($"++  {actor} takes {damage.Total}{DamageTypesText(damage.Info)} damage"
                        + $"{EffectSourceText(damage.Info)}  [{DamageChangesText(damage)}]");
                    break;
                case RegenLog regen:
                    _out.WriteLine($"++  {actor} regenerates {regen.Amount} {StateValueText(regen.StateValue)}");
                    break;
                case StatusEffectCycledLog cycled:
                    _out.WriteLine($"++  {actor}'s {cycled.StatusEffect.Definition.DisplayName} cycles");
                    break;
                case StatusEffectExpiredLog expired:
                    _out.WriteLine($"++  {actor}'s {expired.StatusEffect.Definition.DisplayName} wears off");
                    break;
            }
        }

        private static string DamageTypesText(DamageInfo info) {
            if (info.Types == null || info.Types.Count == 0) return "";
            return " " + string.Join(" ", info.Types.Where(type => type != null).Select(type => type.DisplayName));
        }

        private static string EffectSourceText(DamageInfo info) =>
            info.EffectSource == null ? "" : $" from {info.EffectSource.DisplayName}";

        private static string DamageChangesText(DamageLog damage) {
            var parts = new List<string>();
            AddChange(parts, -damage.HealthLost, "HP");
            AddChange(parts, -damage.Blocked, "Block");
            if (damage.Killed) parts.Add("DIES");
            return parts.Count > 0 ? string.Join(", ", parts) : "no effect";
        }

        private static string StateValueText(ActorStateValues stateValue) =>
            stateValue == ActorStateValues.Health ? "HP" : stateValue.ToString();

        private string Describe(Actor actor) {
            if (!_before.TryGetValue(actor, out var before)) return null;
            var parts = new List<string>();
            AddChange(parts, actor.Health - before.health, "HP");
            AddChange(parts, actor.Block - before.block, "Block");
            AddChange(parts, actor.Mana - before.mana, "Mana");
            if (before.health > 0 && actor.IsDead) parts.Add("DIES");
            return parts.Count > 0 ? $"{ActorLabel.For(actor, _state)} {string.Join(", ", parts)}" : null;
        }

        private static void AddChange(List<string> parts, int delta, string label) {
            if (delta != 0) parts.Add($"{delta:+0;-0} {label}");
        }
    }
}

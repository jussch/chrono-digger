using System.IO;
using System.Linq;
using System.Threading;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    /// <summary>Runs one fight: lets time pass, and stops to prompt whenever a player can choose an action.</summary>
    public class CombatSession {
        private readonly CombatEngine _engine;
        private readonly PlayerPrompt _prompt;
        private readonly StatusRenderer _renderer;
        private readonly TextWriter _out;
        private readonly int _maxTicks;
        private readonly int _tickDelayMs;

        /// <param name="actionDelayMs">Pause after each action resolves.</param>
        /// <param name="tickDelayMs">Pause between ticks that don't need player input.</param>
        public CombatSession(CombatEngine engine, TextReader input, TextWriter output, bool echoInput, int maxTicks,
                int actionDelayMs, int tickDelayMs) {
            _engine = engine;
            _out = output;
            _maxTicks = maxTicks;
            _tickDelayMs = tickDelayMs;
            _prompt = new PlayerPrompt(engine.State, input, output, echoInput);
            _renderer = new StatusRenderer(output);
            new CombatPrinter(engine, output, actionDelayMs);
        }

        public CombatOutcome Run() {
            var state = _engine.State;
            while (true) {
                // Update first so enemies declare (and show their intents) before the player chooses.
                _engine.UpdateOneStep();

                if (state.IsAllEnemiesDead) {
                    End("Victory!");
                    Thread.Sleep(_tickDelayMs * 3);
                    return CombatOutcome.Victory;
                }
                if (state.IsAllPlayersDead) {
                    End("Defeat.");
                    return CombatOutcome.Defeat;
                }
                if (state.CurrentTick >= _maxTicks) {
                    End($"Stopped: reached the tick limit ({_maxTicks}).");
                    return CombatOutcome.TickLimit;
                }

                if (!_engine.ShouldCollectInput) {
                    if (_tickDelayMs > 0) Thread.Sleep(_tickDelayMs);
                    continue;
                }
                _renderer.Render(state);
                foreach (var player in state.Players.Where(p => p.IsIntentMissing && ActionExecutor.CanDeclareAny(p, state))) {
                    if (!_prompt.Choose(player)) {
                        _out.WriteLine("Quit.");
                        return CombatOutcome.Quit;
                    }
                }
            }
        }

        private void End(string message) {
            _renderer.Render(_engine.State);
            _out.WriteLine();
            _out.WriteLine($"{message} (tick {_engine.State.CurrentTick})");
        }
    }
}

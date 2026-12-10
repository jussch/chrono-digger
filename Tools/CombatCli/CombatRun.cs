using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    /// <summary>Plays combats back to back with one player, carrying their state over, until a combat isn't won.</summary>
    public class CombatRun {
        private readonly IReadOnlyDictionary<string, Func<int?, Player, int, CombatEngineParameters>> _encounters;
        private readonly Random _random;
        private readonly Player _player;
        private readonly RewardScreen _rewardScreen;
        private readonly TextReader _in;
        private readonly TextWriter _out;
        private readonly bool _echoInput;
        private readonly int _maxTicks;
        private readonly int _actionDelayMs;
        private readonly int _tickDelayMs;

        /// <param name="seed">Seeds encounter picks and each combat's seed, so the whole run can be replayed.</param>
        public CombatRun(IReadOnlyDictionary<string, Func<int?, Player, int, CombatEngineParameters>> encounters, Player player, int seed,
                TextReader input, TextWriter output, bool echoInput, int maxTicks, int actionDelayMs, int tickDelayMs) {
            _encounters = encounters;
            _player = player;
            _random = new Random(seed);
            _rewardScreen = new RewardScreen(input, output, echoInput);
            _in = input;
            _out = output;
            _echoInput = echoInput;
            _maxTicks = maxTicks;
            _actionDelayMs = actionDelayMs;
            _tickDelayMs = tickDelayMs;
        }

        /// <param name="firstEncounter">Null picks the first encounter at random.</param>
        public void Run(string firstEncounter) {
            string encounterName = firstEncounter != null ? firstEncounter : PickEncounter();
            for (int combatNumber = 1; ; combatNumber++) {
                int combatSeed = _random.Next();
                // For now, enemies gain one level per combat won this run.
                int enemyLevelBonus = combatNumber - 1;
                _out.WriteLine();
                _out.WriteLine($"Combat {combatNumber}: {encounterName}  Seed: {combatSeed}  Enemy level bonus: +{enemyLevelBonus}");
                var engine = new CombatEngine(_encounters[encounterName](combatSeed, _player, enemyLevelBonus));
                var outcome = new CombatSession(engine, _in, _out, _echoInput, _maxTicks, _actionDelayMs, _tickDelayMs).Run();
                if (outcome != CombatOutcome.Victory) {
                    _out.WriteLine($"Run over. Combats won: {combatNumber - 1}.");
                    return;
                }

                _player.PlayerState = engine.State.FirstPlayer.SaveState();

                // Between combats: the reward screen.
                if (!_rewardScreen.Show(_player, _random)) {
                    _out.WriteLine($"Run over. Combats won: {combatNumber}.");
                    return;
                }

                encounterName = PickEncounter();
            }
        }

        // TODO: Flat random for now; replace with real encounter rules.
        private string PickEncounter() {
            var names = _encounters.Keys.ToList();
            return names[_random.Next(names.Count)];
        }
    }
}

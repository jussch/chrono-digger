using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    /// <summary>Asks a player for an action and a target, then declares it.</summary>
    public class PlayerPrompt {
        private readonly CombatState _state;
        private readonly TextReader _in;
        private readonly TextWriter _out;
        private readonly bool _echoInput;

        /// <param name="echoInput">Print each line read, so piped input shows up in the output.</param>
        public PlayerPrompt(CombatState state, TextReader input, TextWriter output, bool echoInput) {
            _state = state;
            _in = input;
            _out = output;
            _echoInput = echoInput;
        }

        /// <summary>Loops until an intent is declared. Returns false when the user quits or input ends.</summary>
        public bool Choose(Actor player) {
            while (true) {
                var slots = player.Actions.Slots;
                bool quit = false;
                _out.WriteLine();
                _out.WriteLine($"{ActorLabel.For(player, _state)}, choose an action:");
                for (int i = 0; i < slots.Count; i++) {
                    _out.WriteLine($"  {i + 1}) {DescribeSlot(player, slots[i])}");
                }

                string line = ReadLine("> ");
                if (line == null || line == "q") return false;
                if (line == "?" || line == "h") {
                    PrintHelp();
                    continue;
                }

                if (line == "i") {
                    var inspect = ChooseFrom("Inspect who?", _state.Enemies, DescribeActor, out quit);
                    if (quit) return false;
                    _out.WriteLine($"Inspecting {ActorLabel.For(inspect, _state)}:\n{ActorLabel.StatsOf(inspect)}");
                    continue;
                }

                if (!TryParseChoice(line, slots.Count, out int index)) {
                    _out.WriteLine("Enter an action number, '?' for help or 'q' to quit.");
                    continue;
                }

                var slot = slots[index];
                if (!ActionExecutor.CanDeclare(player, slot, _state)) {
                    _out.WriteLine($"Can't use {slot.Definition.DisplayName} {Status(player, slot)}.");
                    continue;
                }

                var target = ChooseTarget(player, slot, out quit);
                if (quit) return false;
                if (target == null) continue;

                var result = ActionExecutor.TryDeclare(player, slot, target, _state, out _);
                if (result == DeclareResult.Success) return true;
                _out.WriteLine($"Can't use {slot.Definition.DisplayName}: {result}.");
            }
        }

        /// <summary>Null means go back to the action list.</summary>
        private TargetSelection ChooseTarget(Actor player, ActionSlot slot, out bool quit) {
            quit = false;
            var targets = ActionExecutor.ValidSelections(player, slot, _state);
            // if (targets.Count == 1) return targets[0];
            if (targets.Count == 1 && targets[0] is ActorSelection sel && sel.Actor == player) return targets[0];

            var context = new ActionContext(player, slot, _state);
            return ChooseFrom($"Choose a target for \"{slot.Definition.DisplayName}\"", targets,
                t => DescribeTarget(t, context), out quit);
        }

        /// <summary>Null means go back.</summary>
        private T ChooseFrom<T>(string header, IReadOnlyList<T> options, Func<T, string> describe, out bool quit)
            where T : class {
            quit = false;
            while (true) {
                _out.WriteLine($"{header} ('b' to go back):");
                for (int i = 0; i < options.Count; i++) {
                    _out.WriteLine($"  {i + 1}) {describe(options[i])}");
                }

                string line = ReadLine("> ");
                if (line == null || line == "q") {
                    quit = true;
                    return null;
                }

                if (line == "b") return null;
                
                if (line == "" && options.Count == 1) return options[0];
                if (TryParseChoice(line, options.Count, out int index)) return options[index];
                _out.WriteLine("Enter a number.");
            }
        }

        private string DescribeTarget(TargetSelection selection, ActionContext context) {
            if (!(selection is ActorSelection actorSelection)) return ActorLabel.For(selection, _state);
            var target = actorSelection.Actor;
            return $"{DescribeActor(target)} - {context.Slot.GetEffectDescription(context, target)}";
        }

        private string DescribeActor(Actor actor) {
            return $"{ActorLabel.For(actor, _state)}, {actor.Health} HP";
        }

        private string DescribeSlot(Actor player, ActionSlot slot) {
            var definition = slot.Definition;
            var context = new ActionContext(player, slot, _state);
            var parameters = context.Parameters;
            var details = new List<string> {
                $"{slot.GetEffectDescription(context)}",
                $"{CliUtils.Pips(definition.Windup.GetValue(parameters).ToInt())}",
                $"{definition.Cooldown.GetValue(parameters).ToInt()} CD",
            };
            foreach (var cost in definition.Costs) {
                if (cost is ActorStateCost stateCost) {
                    details.Add($"{stateCost.Cost.GetValue(parameters).ToInt()} {stateCost.StateValueType}");
                }
            }

            return $"{definition.DisplayName,-22} ({string.Join(", ", details)})  {Status(player, slot)}";
        }

        private string Status(Actor player, ActionSlot slot) {
            if (!slot.IsReady) return $"[cooling down: {slot.CooldownRemaining}]";
            if (!ActionExecutor.ValidSelections(player, slot, _state).Any()) return "[no target in range]";
            if (!ActionExecutor.CanDeclare(player, slot, _state)) return "[can't pay]";
            return "";
        }

        private void PrintHelp() {
            _out.WriteLine("Pick an action by number. If it has several valid targets you'll pick one next.");
            _out.WriteLine("Time runs until you need to choose again. With nothing usable, you wait automatically.");
            _out.WriteLine("'q' quits.");
        }

        private string ReadLine(string prompt) {
            _out.Write(prompt);
            string line = _in.ReadLine();
            if (line == null) {
                _out.WriteLine();
                return null;
            }

            line = line.Trim().ToLowerInvariant();
            if (_echoInput) _out.WriteLine(line);
            return line;
        }

        private static bool TryParseChoice(string line, int count, out int index) {
            index = -1;
            if (!int.TryParse(line, out int number) || number < 1 || number > count) return false;
            index = number - 1;
            return true;
        }
    }
}
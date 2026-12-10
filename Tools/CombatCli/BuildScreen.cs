using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChronoDigger.Combat;
using ChronoDigger.Utils;

namespace ChronoDigger.Cli {
    /// <summary>Shown before the first combat: the player picks the spells and equipment they start with.</summary>
    public class BuildScreen {
        private readonly TextReader _in;
        private readonly TextWriter _out;
        private readonly bool _echoInput;

        public BuildScreen(TextReader input, TextWriter output, bool echoInput) {
            _in = input;
            _out = output;
            _echoInput = echoInput;
        }

        /// <summary>Returns the player with the chosen build, or null when the user quits or input ends.</summary>
        public Player Choose(PlayerBuildRules rules) {
            var build = new PlayerBuild(rules);
            var options = rules.Options.ToList();
            int nameWidth = options.Max(option => option.DisplayName.Length);

            while (!build.IsComplete) {
                _out.WriteLine();
                _out.WriteLine($"Choose your build ({build.PicksRemaining} of {rules.PickCount} left):");
                for (int i = 0; i < options.Count; i++) {
                    string picked = build.CanPick(options[i]) ? "" : "  (picked)";
                    _out.WriteLine($"  {i + 1}) {Describe(options[i], nameWidth)}{picked}");
                }

                _out.Write("> ");
                string line = _in.ReadLine();
                if (line == null) {
                    _out.WriteLine();
                    return null;
                }
                line = line.Trim().ToLowerInvariant();
                if (_echoInput) _out.WriteLine(line);
                if (line == "q") return null;

                if (int.TryParse(line, out int number) && number >= 1 && number <= options.Count
                        && build.CanPick(options[number - 1])) {
                    build.Pick(options[number - 1]);
                    continue;
                }
                _out.WriteLine("Enter the number of an item you haven't picked, or 'q' to quit.");
            }

            _out.WriteLine();
            _out.WriteLine($"Build: {string.Join(", ", build.Picks.Select(pick => pick.DisplayName))}");
            return SamplePlayerData.CreatePlayer(build);
        }

        private static string Describe(DescribableObject option, int nameWidth) {
            switch (option) {
                case SpellDefinition spell:
                    return Describe(spell.DisplayName.PadRight(nameWidth), "Spell", spell.ProvidedActions, spell.Traits);
                case EquipmentDefinition equipment:
                    return Describe(equipment.DisplayName.PadRight(nameWidth), "Equipment", equipment.ProvidedActions, equipment.Traits);
                default:
                    return option.DisplayName;
            }
        }

        private static string Describe(string name, string kind, ActionProvider actions, List<TraitEntry> traits) {
            string actionText = string.Join(", ", actions.Definitions.Select(action => action.DisplayName));
            string traitText = string.Join(", ", traits.Select(entry =>
                entry.Count > 1 ? $"{entry.Trait.DisplayName} x{entry.Count}" : entry.Trait.DisplayName));
            return $"{name}  {"[" + kind + "]",-11}  actions: {(actionText == "" ? "none" : actionText)}  traits: {traitText}";
        }
    }
}

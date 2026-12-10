using System;
using System.Collections.Generic;
using System.Linq;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    public static class Program {
        // CLI defaults: tweak these to change pacing. Command-line flags override them.
        private const int DefaultActionDelayMs = 200;
        private const int DefaultTickDelayMs = 350;
        private const int DefaultMaxTicks = 1000;

        private static readonly Dictionary<string, Func<int?, Player, int, CombatEngineParameters>> Encounters =
            new Dictionary<string, Func<int?, Player, int, CombatEngineParameters>>(StringComparer.OrdinalIgnoreCase) {
                { "GoblinPair", SampleEncounterData.GoblinPair },
                { "ZombieAndShaman", SampleEncounterData.ZombieAndShaman },
                { "Legionaire", SampleEncounterData.Legionaire },
            };

        private static readonly string Usage =
            "Usage: ChronoDigger.Cli [--encounter <name> | --encounter-select] [--seed <n>] [--max-ticks <n>]\n" +
            "                        [--action-delay <ms>] [--tick-delay <ms>] [--default-build]\n" +
            "A run starts by choosing your build of spells and equipment; --default-build skips this with a fixed build.\n" +
            "Combats chain, carrying the player's state over, until one is lost or you quit.\n" +
            "--encounter sets the first combat and --encounter-select picks it from a menu; otherwise it's random.\n" +
            "Later combats are random. Reusing a seed replays the same run.\n" +
            $"Delays default to {DefaultActionDelayMs}ms per action and {DefaultTickDelayMs}ms between ticks, or 0 when input is piped.\n" +
            $"--max-ticks defaults to {DefaultMaxTicks}.";

        public static int Main(string[] args) {
            string encounterName = null;
            bool selectEncounter = false;
            bool defaultBuild = false;
            int? seed = null;
            int maxTicks = DefaultMaxTicks;
            int? actionDelay = null;
            int? tickDelay = null;

            for (int i = 0; i < args.Length; i++) {
                string value = i + 1 < args.Length ? args[i + 1] : null;
                switch (args[i]) {
                    case "--encounter" when value != null:
                        encounterName = value; i++; break;
                    case "--encounter-select":
                        selectEncounter = true; break;
                    case "--default-build":
                        defaultBuild = true; break;
                    case "--seed" when int.TryParse(value, out int parsedSeed):
                        seed = parsedSeed; i++; break;
                    case "--max-ticks" when int.TryParse(value, out int parsedTicks) && parsedTicks > 0:
                        maxTicks = parsedTicks; i++; break;
                    case "--action-delay" when int.TryParse(value, out int parsedActionDelay) && parsedActionDelay >= 0:
                        actionDelay = parsedActionDelay; i++; break;
                    case "--tick-delay" when int.TryParse(value, out int parsedTickDelay) && parsedTickDelay >= 0:
                        tickDelay = parsedTickDelay; i++; break;
                    case "-h":
                    case "--help":
                        Console.WriteLine(Usage);
                        return 0;
                    default:
                        Console.Error.WriteLine($"Unknown or incomplete argument: {args[i]}\n{Usage}");
                        return 1;
                }
            }

            if (encounterName != null && selectEncounter) {
                Console.Error.WriteLine($"Use either --encounter or --encounter-select, not both.\n{Usage}");
                return 1;
            }

            if (encounterName != null && !Encounters.ContainsKey(encounterName)) {
                Console.Error.WriteLine($"Unknown encounter '{encounterName}'. Choose from: {string.Join(", ", Encounters.Keys)}");
                return 1;
            }

            bool echoInput = Console.IsInputRedirected;
            var player = defaultBuild
                ? SamplePlayerData.CreatePlayer()
                : new BuildScreen(Console.In, Console.Out, echoInput).Choose(SamplePlayerData.CreateBuildRules());
            if (player == null) return 0;

            if (selectEncounter) {
                encounterName = ChooseEncounter(echoInput);
                if (encounterName == null) return 0;
            }

            int actualSeed = seed ?? new Random().Next();
            Console.WriteLine($"Run seed: {actualSeed}");
            int actionDelayMs = actionDelay ?? (echoInput ? 0 : DefaultActionDelayMs);
            int tickDelayMs = tickDelay ?? (echoInput ? 0 : DefaultTickDelayMs);
            new CombatRun(Encounters, player, actualSeed, Console.In, Console.Out, echoInput, maxTicks,
                actionDelayMs, tickDelayMs).Run(encounterName);
            return 0;
        }

        private static string ChooseEncounter(bool echoInput) {
            var names = Encounters.Keys.ToList();
            while (true) {
                Console.WriteLine("Choose an encounter:");
                for (int i = 0; i < names.Count; i++) {
                    Console.WriteLine($"  {i + 1}) {names[i]}");
                }
                Console.Write("> ");
                string line = Console.ReadLine();
                if (line == null || line.Trim() == "q") return null;
                if (echoInput) Console.WriteLine(line.Trim());
                if (int.TryParse(line, out int number) && number >= 1 && number <= names.Count) return names[number - 1];
            }
        }
    }
}

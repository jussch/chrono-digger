using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    /// <summary>Shown after each victory: offers trait upgrades and grants the one the player picks.</summary>
    public class RewardScreen {
        private const int OfferSize = 3;

        private readonly TextReader _in;
        private readonly TextWriter _out;
        private readonly bool _echoInput;

        public RewardScreen(TextReader input, TextWriter output, bool echoInput) {
            _in = input;
            _out = output;
            _echoInput = echoInput;
        }

        /// <summary>Returns false when the user quits or input ends.</summary>
        public bool Show(Player player, Random random) {
            var offer = PickOffer(player, random);
            _out.WriteLine();
            if (offer.Count == 0) {
                _out.WriteLine("Rewards: no trait upgrades left to offer.");
                return true;
            }

            while (true) {
                _out.WriteLine($"Player Stats:\n{player.CreateStatTable().PrintStats()}");
                _out.WriteLine("Rewards: choose a trait upgrade:");
                for (int i = 0; i < offer.Count; i++) {
                    _out.WriteLine($"  {i + 1}) {Describe(player, offer[i])}");
                }

                _out.Write("> ");
                string line = _in.ReadLine();
                if (line == null) {
                    _out.WriteLine();
                    return false;
                }
                line = line.Trim().ToLowerInvariant();
                if (_echoInput) _out.WriteLine(line);
                if (line == "q") return false;

                if (int.TryParse(line, out int number) && number >= 1 && number <= offer.Count) {
                    var upgrade = TraitUpgradeGranter.Grant(player, offer[number - 1], random);
                    _out.WriteLine($"Gained {upgrade.DisplayName} (level {upgrade.DisplayLevel}): {upgrade.GetEffectText(player)}");
                    return true;
                }
                _out.WriteLine("Enter an upgrade number or 'q' to quit.");
            }
        }

        // TODO: Flat random over every upgrade that isn't maxed. Trait-level weighting and rarity break points
        // are still undecided in docs/design/traits.md; replace this once they are.
        private static List<TraitUpgradeDefinition> PickOffer(Player player, Random random) {
            var candidates = SampleTraitData.Upgrades
                .Where(definition => {
                    var owned = Owned(player, definition);
                    return owned == null || !owned.IsMaxRank;
                })
                .ToList();

            var offer = new List<TraitUpgradeDefinition>();
            while (offer.Count < OfferSize && candidates.Count > 0) {
                int index = random.Next(candidates.Count);
                offer.Add(candidates[index]);
                candidates.RemoveAt(index);
            }
            return offer;
        }

        /// <summary>Shows the effect at the level the upgrade would reach if picked.</summary>
        private static string Describe(Player player, TraitUpgradeDefinition definition) {
            var owned = Owned(player, definition);
            var preview = TraitUpgradeInstance.Create(definition);
            if (owned != null) preview.LevelUp(owned.Level + 1);

            string traits = string.Join("/", definition.Traits.Select(trait => trait.DisplayName));
            string maxRanks = definition.HasMaxRanks ? $"/{definition.MaxRanks}" : "";
            return $"{definition.DisplayName,-18} ({definition.Rarity} {traits}, level {preview.DisplayLevel}{maxRanks})  " +
                preview.GetEffectText(player);
        }

        private static TraitUpgradeInstance Owned(Player player, TraitUpgradeDefinition definition) =>
            player.TraitUpgrades.Find(owned => owned.Definition == definition);
    }
}

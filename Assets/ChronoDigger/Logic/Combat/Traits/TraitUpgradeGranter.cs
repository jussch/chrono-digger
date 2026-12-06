using System;

namespace ChronoDigger.Combat {
    public static class TraitUpgradeGranter {
        /// <summary>Adds the upgrade at level 1, or levels up the one the player has, then runs its one-off effects.</summary>
        /// <exception cref="InvalidOperationException">The player's upgrade is already at its max level.</exception>
        public static TraitUpgradeInstance Grant(Player player, TraitUpgradeDefinition definition, Random random) {
            var upgrade = player.TraitUpgrades.Find(owned => owned.Definition == definition);
            if (upgrade == null) {
                upgrade = TraitUpgradeInstance.Create(definition);
                player.TraitUpgrades.Add(upgrade);
            } else {
                if (upgrade.IsMaxLevel) {
                    throw new InvalidOperationException($"'{definition}' is already at its max level.");
                }
                upgrade.LevelUp();
            }

            upgrade.ApplyGained(player, random);
            return upgrade;
        }
    }
}

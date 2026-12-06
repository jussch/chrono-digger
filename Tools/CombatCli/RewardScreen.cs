using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using ChronoDigger.Combat;
using Marple.Core;

namespace ChronoDigger.Cli {
    /// <summary>
    /// Placeholder for the reward screen shown after each victory. This is where the player will
    /// pick rewards and change <see cref="Player.Spells"/>, <see cref="Player.Equipment"/>, etc.
    /// before the next combat starts.
    /// </summary>
    public class RewardScreen {
        private readonly TextWriter _out;

        public RewardScreen(TextWriter output) {
            _out = output;
        }

        public void Show(Player player, Random random) {
            _out.WriteLine();

            List<ILevelable> levelables = player.Equipment.Cast<ILevelable>()
                .Concat(player.Spells).ToList();
            var levelable = levelables[random.Next(levelables.Count)];
            levelable.LevelUp(1);
            IDescribable describable = levelable as IDescribable;

            _out.WriteLine($"Rewards: {describable?.DisplayName} leveled up!");
            Thread.Sleep(1200);
        }
    }
}

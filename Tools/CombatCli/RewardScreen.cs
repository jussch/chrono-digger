using System.IO;
using ChronoDigger.Combat;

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

        public void Show(Player player) {
            // TODO: Reward screen goes here.
            _out.WriteLine();
            _out.WriteLine("Rewards: none yet.");
        }
    }
}

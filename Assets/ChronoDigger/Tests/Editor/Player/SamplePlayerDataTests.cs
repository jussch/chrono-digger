using System.Linq;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class SamplePlayerDataTests {
        [Test]
        public void CreateBuildRules_IsWellFormed() {
            var rules = SamplePlayerData.CreateBuildRules();
            var options = rules.Options.ToList();

            Assert.Greater(rules.PickCount, 0);
            CollectionAssert.AllItemsAreNotNull(options);
            foreach (var option in options) {
                Assert.IsFalse(string.IsNullOrEmpty(option.DisplayName));
            }
            if (!rules.AllowDuplicates) {
                Assert.GreaterOrEqual(options.Count, rules.PickCount);
            }
        }

        [Test]
        public void CreatePlayer_EachBuildOption_CreatesUsablePlayer() {
            var rules = SamplePlayerData.CreateBuildRules();
            foreach (var option in rules.Options) {
                var build = new PlayerBuild(rules);
                build.Pick(option);
                foreach (var filler in rules.Options) {
                    if (build.CanPick(filler)) build.Pick(filler);
                }
                var player = SamplePlayerData.CreatePlayer(build);

                Assert.DoesNotThrow(() => {
                    player.CreateStatTable();
                    player.CreateTraitTable();
                    foreach (var source in player.GetActionSources()) {
                        CollectionAssert.AllItemsAreNotNull(source.GrantedActions);
                    }
                }, option.DisplayName);
            }
        }
    }
}

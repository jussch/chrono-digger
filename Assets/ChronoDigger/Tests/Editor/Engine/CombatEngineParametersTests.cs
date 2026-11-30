using System.Collections.Generic;
using System.Linq;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class CombatEngineParametersTests {
        [Test]
        public void CreateState_Placements_SetEnemyPositions() {
            var state = SampleEncounterData.ZombieAndShaman().CreateState();

            CollectionAssert.AreEqual(new[] { new GridPos(0, 0, 0), new GridPos(1, 0, 2) },
                state.Enemies.Select(enemy => enemy.Position).ToList());
        }

        [Test]
        public void CreateState_Players_StandAtPlayerPosition() {
            var state = SampleEncounterData.GoblinPair().CreateState();

            Assert.AreEqual(CombatEngineParameters.PlayerPosition, state.FirstPlayer.Position);
            Assert.AreEqual(-1, state.FirstPlayer.Position.Row);
        }

        [Test]
        public void SampleEncounters_CreateState_BuildsNamedActorsWithActions() {
            var encounters = new List<CombatEngineParameters> {
                SampleEncounterData.GoblinPair(), SampleEncounterData.ZombieAndShaman(),
            };

            foreach (var encounter in encounters) {
                var state = encounter.CreateState();
                foreach (var actor in state.Actors) {
                    Assert.IsFalse(string.IsNullOrEmpty(actor.DisplayName));
                    Assert.IsNotEmpty(actor.Actions.Slots);
                    Assert.IsTrue(actor.IsAlive);
                }
            }
        }
    }
}

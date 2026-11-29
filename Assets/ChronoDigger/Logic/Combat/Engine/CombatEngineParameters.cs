using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    public class CombatEngineParameters {
        public List<Player> Players;
        public List<EnemyDefinition> Enemies;

        public IEnumerable<EnemyInstance> GenerateEnemyInstances() {
            return Enemies.Select(definition => EnemyInstance.Create(definition));
        }

        public IEnumerable<Actor> CreateActors() {
            var actors = new List<Actor>();
            
            actors.AddRange(Players.Select(Actor.CreateFrom));
            actors.AddRange(GenerateEnemyInstances().Select(Actor.CreateFrom));

            return actors;
        }
    }
}
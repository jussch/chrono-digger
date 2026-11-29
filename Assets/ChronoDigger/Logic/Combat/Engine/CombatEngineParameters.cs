using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    public class CombatEngineParameters {
        public List<Player> Players;
        public List<EnemyDefinition> Enemies;

        public IEnumerable<EnemyInstance> GenerateEnemyInstances() {
            return Enemies.Select(definition => EnemyInstance.Create(definition));
        }

        public IEnumerable<Actor> CreatePlayerActors() => Players.Select(Actor.CreateFrom);
        public IEnumerable<Actor> CreateEnemyActors() => GenerateEnemyInstances().Select(Actor.CreateFrom);

        public CombatState CreateState() => new CombatState(CreatePlayerActors(), CreateEnemyActors());
    }
}

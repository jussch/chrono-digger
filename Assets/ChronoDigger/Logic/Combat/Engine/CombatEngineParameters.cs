using System.Collections.Generic;

namespace ChronoDigger.Combat {
    public class CombatEngineParameters {
        public List<Player> Players;
        public List<EnemyDefinition> Enemies;

        public List<EnemyInstance> GenerateEnemyInstances() {
            return Enemies.Select(definition => new EnemyInstance(definition));
        }
    }
}
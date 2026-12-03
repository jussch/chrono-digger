using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>
    /// Stand-in for encounter assets. Each call builds fresh parameters, with a fresh player unless one is given.
    /// Melee enemies stand in row 0 because nothing moves yet.
    /// </summary>
    public static class SampleEncounterData {
        public static CombatEngineParameters GoblinPair(int? seed = null, Player player = null, int enemyLevelBonus = 0) => 
            Create(seed, player, enemyLevelBonus,
                Place(SampleEnemyData.Goblin, column: 0, row: 0),
                Place(SampleEnemyData.Goblin, column: 1, row: 0));

        public static CombatEngineParameters ZombieAndShaman(int? seed = null, Player player = null, int enemyLevelBonus = 0) => 
            Create(seed, player, enemyLevelBonus,
                Place(SampleEnemyData.Zombie, column: 0, row: 0),
                Place(SampleEnemyData.GoblinShaman, column: 1, row: 2));

        public static CombatEngineParameters Legionaire(int? seed = null, Player player = null, int enemyLevelBonus = 0) => 
            Create(seed, player, enemyLevelBonus,
                Place(SampleEnemyData.Legionaire, column: 0, row: 0));

        private static CombatEngineParameters Create(int? seed, Player player, int enemyLevelBonus, params EnemyPlacement[] enemies) => new CombatEngineParameters {
            Players = new List<Player> { player != null ? player : SamplePlayerData.CreatePlayer() },
            Enemies = new List<EnemyPlacement>(enemies),
            Seed = seed,
            EnemyLevelBonus = enemyLevelBonus,
        };

        private static EnemyPlacement Place(EnemyDefinition enemy, int column, int row)
            => new EnemyPlacement { Enemy = enemy, Position = new GridPos(column, 0, row) };
    }
}

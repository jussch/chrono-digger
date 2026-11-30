using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>
    /// Stand-in for encounter assets. Each call builds fresh parameters, with a fresh player unless one is given.
    /// Melee enemies stand in row 0 because nothing moves yet.
    /// </summary>
    public static class SampleEncounterData {
        public static CombatEngineParameters GoblinPair(int? seed = null, Player player = null) => Create(seed, player,
            Place(SampleEnemyData.Goblin, column: 0, row: 0),
            Place(SampleEnemyData.Goblin, column: 1, row: 0));

        public static CombatEngineParameters ZombieAndShaman(int? seed = null, Player player = null) => Create(seed, player,
            Place(SampleEnemyData.Zombie, column: 0, row: 0),
            Place(SampleEnemyData.GoblinShaman, column: 1, row: 2));

        private static CombatEngineParameters Create(int? seed, Player player, params EnemyPlacement[] enemies) => new CombatEngineParameters {
            Players = new List<Player> { player != null ? player : SamplePlayerData.CreatePlayer() },
            Enemies = new List<EnemyPlacement>(enemies),
            Seed = seed,
        };

        private static EnemyPlacement Place(EnemyDefinition enemy, int column, int row)
            => new EnemyPlacement { Enemy = enemy, Position = new GridPos(column, 0, row) };
    }
}

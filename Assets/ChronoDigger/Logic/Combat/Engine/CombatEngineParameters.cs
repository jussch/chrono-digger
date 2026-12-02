using System;
using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    public class CombatEngineParameters {
        /// <summary>Where every player stands: outside the grid, one row in front of row 0.</summary>
        public static readonly GridPos PlayerPosition = new GridPos(0, 0, -1);

        public List<Player> Players;
        public List<EnemyPlacement> Enemies;
        /// <summary>Seeds the combat's random choices. Null picks a random seed.</summary>
        public int? Seed;
        public int EnemyLevelBonus;

        public IEnumerable<Actor> CreatePlayerActors() => Players.Select(player => {
            var actor = Actor.CreateFrom(player);
            actor.Position = PlayerPosition;
            return actor;
        });

        public IEnumerable<Actor> CreateEnemyActors(Random random) => Enemies.Select(placement => {
            var slotState = placement.SlotState.Clone();
            slotState.LevelUp(EnemyLevelBonus);
            slotState.Variance = random.Next(-5, 6);
            var actor = Actor.CreateFrom(EnemyInstance.Create(placement.Enemy, slotState));
            actor.Position = placement.Position;
            return actor;
        });

        public CombatState CreateState() {
            var random = Seed.HasValue ? new Random(Seed.Value) : new Random();
            return new CombatState(CreatePlayerActors(), CreateEnemyActors(random), Seed);
        }
    }
}

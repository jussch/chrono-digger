using System;
using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    public class CombatState {
        public int CurrentTick { get; private set; }

        private readonly List<Actor> _players = new List<Actor>();
        private readonly List<Actor> _enemies = new List<Actor>();
        private readonly List<Actor> _actors = new List<Actor>();

        public IReadOnlyList<Actor> Players => _players;
        public IReadOnlyList<Actor> Enemies => _enemies;
        /// <summary>Every actor in the combat: players first, then enemies.</summary>
        public IReadOnlyList<Actor> Actors => _actors;

        public bool IsAllPlayersDead => _players.All(actor => actor.IsDead);
        public bool IsAllEnemiesDead => _enemies.All(actor => actor.IsDead);
        public bool IsAwaitingPlayerInput => _players.Any(actor => actor.IsIntentMissing);

        public Actor FirstPlayer => _players.Count > 0 ? _players[0] : null;

        public CombatState(IEnumerable<Actor> players, IEnumerable<Actor> enemies) {
            if (players == null) throw new ArgumentNullException(nameof(players));
            _players.AddRange(players);
            if (enemies != null) _enemies.AddRange(enemies);
            _actors.AddRange(_players);
            _actors.AddRange(_enemies);
        }

        public bool Contains(Actor actor) => _actors.Contains(actor);
        public bool IsPlayer(Actor actor) => _players.Contains(actor);

        public void Remove(Actor actor) {
            _players.Remove(actor);
            _enemies.Remove(actor);
            _actors.Remove(actor);
        }

        public void Increment(int time) {
            CurrentTick += time;
        }
    }
}

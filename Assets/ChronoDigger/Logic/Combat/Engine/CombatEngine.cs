using System;
using System.Linq;

namespace ChronoDigger.Combat {
    public class CombatEngine {
        public CombatState State { get; }

        public CombatEngine(CombatEngineParameters parameters) : this(parameters.CreateState()) { }

        public CombatEngine(CombatState state) {
            State = state;
        }

        // TODO: There'll be a difference between updating frames and updating "ticks".
        // We'll need to distinguish that.
        /// <summary>
        /// Fires player intents declared with no windup without passing a tick, then advances a tick
        /// unless a player still needs to choose an action.
        /// </summary>
        /// <exception cref="InvalidOperationException">An enemy declared an action with no windup.</exception>
        public void Update() {
            if (State.Enemies.Any(enemy => enemy.IsIntentReady)) {
                throw new InvalidOperationException("Enemies can't declare actions with no windup.");
            }
            foreach (var player in State.Players) {
                FireIfReady(player);
            }
            if (!State.IsAwaitingPlayerInput) {
                IncrementStep();
            }
        }

        // TODO: Incrementing Actors need to be seperated so each actor is incremented seperately.
        public void IncrementStep() {
            State.Increment(1);
            foreach (var actor in State.Actors) {
                actor.Increment(1);
                FireIfReady(actor);
            }
        }

        private void FireIfReady(Actor actor) {
            if (!actor.IsIntentReady) return;
            ActionExecutor.Fire(actor.CurrentIntent, State);
            actor.Controller.RequestIntent(State);
        }
    }
}

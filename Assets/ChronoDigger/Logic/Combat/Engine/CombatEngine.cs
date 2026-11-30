using System;
using System.Linq;

namespace ChronoDigger.Combat {
    public class CombatEngine {
        public CombatState State { get; }

        /// <summary>Raised with the new tick number, after it starts and before any actor increments.</summary>
        public event Action<int> TickStarted;
        /// <summary>Raised with the tick number once every actor has incremented and fired for it.</summary>
        public event Action<int> TickEnded;
        public event Action<Intent> IntentFiring;
        public event Action<Intent> IntentFired;

        public CombatEngine(CombatEngineParameters parameters) : this(parameters.CreateState()) { }

        public CombatEngine(CombatState state) {
            State = state;
        }

        // TODO: There'll be a difference between updating frames and updating "ticks".
        // We'll need to distinguish that.
        /// <summary>
        /// Asks idle living actors for an intent, fires player intents declared with no windup without passing a tick,
        /// then advances a tick unless a player still needs to choose an action.
        /// </summary>
        /// <exception cref="InvalidOperationException">An enemy declared an action with no windup.</exception>
        public void Update() {
            RequestMissingIntents();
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
            TickStarted?.Invoke(State.CurrentTick);
            foreach (var actor in State.Actors) {
                // Dead actors stay in the combat (to be looted later) but time no longer passes for them.
                if (actor.IsDead) continue;
                actor.Increment(1);
                FireIfReady(actor);
            }
            TickEnded?.Invoke(State.CurrentTick);
        }

        private void RequestMissingIntents() {
            foreach (var actor in State.Actors) {
                if (actor.IsAlive && actor.IsIntentMissing) actor.Controller.RequestIntent(State);
            }
        }

        private void FireIfReady(Actor actor) {
            if (!actor.IsIntentReady) return;
            var intent = actor.CurrentIntent;
            IntentFiring?.Invoke(intent);
            ActionExecutor.Fire(intent, State);
            IntentFired?.Invoke(intent);
            if (actor.IsAlive) actor.Controller.RequestIntent(State);
        }
    }
}

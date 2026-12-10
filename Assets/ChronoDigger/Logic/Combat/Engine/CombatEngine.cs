using System;
using System.Linq;

namespace ChronoDigger.Combat {
    public class CombatEngine {
        public CombatState State { get; }

        /// <summary>Raised with the new tick number, after it starts and before durations count down or any actor increments.</summary>
        public event Action<int> TickStarted;
        /// <summary>Raised with the tick number once every actor has incremented and fired for it.</summary>
        public event Action<int> TickEnded;
        public event Action<Intent> IntentFiring;
        public event Action<Intent> IntentFired;
        public event Action<Actor> ActorProcessed;
        /// <summary>Relays every log reported by an actor in the combat.</summary>
        public event Action<CombatLog> Logged;

        private int _currentActor = int.MaxValue;
        private bool _inTick = false;

        public bool ShouldCollectInput => !_inTick && State.IsAwaitingPlayerInput;

        public CombatEngine(CombatEngineParameters parameters) : this(parameters.CreateState()) { }

        public CombatEngine(CombatState state) {
            State = state;
            foreach (var actor in State.Actors) {
                actor.Logged += log => Logged?.Invoke(log);
            }
        }

        /// <exception cref="InvalidOperationException">An enemy declared an action with no windup.</exception>
        public void PreUpdate() {
            // Collect missing intents from enemies.
            RequestMissingIntents();
            if (State.Enemies.Any(enemy => enemy.IsIntentReady)) {
                throw new InvalidOperationException("Enemies can't declare actions with no windup.");
            }

            // Fire 0 Windup Actions
            foreach (var player in State.Players) {
                FireIfReady(player);
            }
        }

        // TODO: There'll be a difference between updating frames and updating "ticks".
        // We'll need to distinguish that.
        // Avoiding using this for now because we want actors updated one at a time in order.
        public void UpdateAll() {
            PreUpdate();
            if (!State.IsAwaitingPlayerInput) {
                IncrementAll();
            }
        }

        public void UpdateOneStep() {
            PreUpdate();
            if (!ShouldCollectInput) {
                IncrementOneStep();
            }
        }

        // TODO: Incrementing Actors need to be seperated so each actor is incremented seperately.
        public void IncrementAll() {
            State.Increment(1);
            TickStarted?.Invoke(State.CurrentTick);
            foreach (var actor in State.Actors) {
                // Dead actors stay in the combat (to be looted later) but time no longer passes for them.
                if (actor.IsDead) continue;
                actor.Increment(1);
                ActorProcessed?.Invoke(actor);
                FireIfReady(actor);
            }
            TickEnded?.Invoke(State.CurrentTick);
        }

        public void IncrementOneStep() {
            if (State.Actors.Count == 0) throw new Exception("Must have more than one actor.");
            if (_currentActor >= State.Actors.Count || !_inTick) {
                if (_inTick) {
                    ProcessEndStep();
                    TickEnded?.Invoke(State.CurrentTick);
                    _inTick = false;
                    return;
                }

                State.Increment(1);
                _currentActor = 0;
                _inTick = true;
                TickStarted?.Invoke(State.CurrentTick);
                ProcessStartStep();
                return;
            }

            var actor = State.Actors[_currentActor];
            if (actor.IsDead) {
                _currentActor++;
                IncrementOneStep();
                return;
            }

            actor.Increment(1);
            ActorProcessed?.Invoke(actor);
            FireIfReady(actor);
            _currentActor++;
        }

        private void ProcessStartStep() {
            foreach (var actor in State.Actors) {
                if (actor.IsDead) continue;
                actor.StartStep();
            }
        }

        private void ProcessEndStep() {
            foreach (var actor in State.Actors) {
                if (actor.IsDead) continue;
                actor.EndStep();
            }

            RequestMissingIntents();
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

using System.Linq;

namespace ChronoDigger.Combat {
    public class CombatEngine {
        public CombatState State { get; }

        public CombatEngine(CombatEngineParameters parameters) {
            State = parameters.CreateState();
        }

        // TODO: There'll be a difference between updating frames and updating "ticks".
        // We'll need to distinguish that.
        public void Update() {
            if (!State.IsAwaitingPlayerInput) {
                IncrementStep();
            }
        }

        // TODO: Incrementing Actors need to be seperated so each actor is incremented seperately.
        public void IncrementStep() {
            State.Increment(1);
            foreach (var actor in State.Actors) {
                actor.Increment(1);
                if (actor.IsIntentReady) {
                    ActionExecutor.Fire(actor.CurrentIntent, State);
                    actor.Controller.RequestIntent(State);
                }
            }
        }
    }
}

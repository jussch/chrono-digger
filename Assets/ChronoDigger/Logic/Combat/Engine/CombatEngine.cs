namespace ChronoDigger.Combat {
    public class CombatEngine {
        public CombatState State { get; }

        public CombatEngine(CombatEngineParameters parameters) {
            State = parameters.CreateState();
        }

        // TODO: Incrementing Actors need to be seperated so each actor is incremented seperately.
        public void IncrementStep() {
            foreach (var actor in State.Actors) {
                actor.Increment(1);
                if (actor.IntentReady) {
                    ActionExecutor.Fire(actor.CurrentIntent, State);
                }
            }
        }
    }
}

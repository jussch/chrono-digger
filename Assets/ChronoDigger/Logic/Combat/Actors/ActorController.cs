namespace ChronoDigger.Combat {
    public abstract class ActorController {
        public Actor User { get; private set; }

        public abstract void RequestIntent(CombatState combatState);

        public void Bind(Actor actor) {
            User = actor;
        }
    }
}
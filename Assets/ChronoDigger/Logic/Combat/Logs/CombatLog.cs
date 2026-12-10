namespace ChronoDigger.Combat {
    /// <summary>A record of something that happened to <see cref="Actor"/>, reported for displays to show.</summary>
    public abstract class CombatLog {
        public Actor Actor { get; }

        protected CombatLog(Actor actor) {
            Actor = actor;
        }
    }
}

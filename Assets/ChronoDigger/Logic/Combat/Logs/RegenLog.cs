namespace ChronoDigger.Combat {
    /// <summary>Health or mana gained from a regen cycle, after the max cap. Never reported for 0.</summary>
    public class RegenLog : CombatLog {
        public ActorStateValues StateValue { get; }
        public int Amount { get; }

        public RegenLog(Actor actor, ActorStateValues stateValue, int amount) : base(actor) {
            StateValue = stateValue;
            Amount = amount;
        }
    }
}

namespace ChronoDigger.Combat {
    /// <summary>A cycle fired that has cycle effects. Reported before those effects resolve.</summary>
    public class StatusEffectCycledLog : CombatLog {
        public StatusEffect StatusEffect { get; }

        public StatusEffectCycledLog(Actor actor, StatusEffect statusEffect) : base(actor) {
            StatusEffect = statusEffect;
        }
    }
}

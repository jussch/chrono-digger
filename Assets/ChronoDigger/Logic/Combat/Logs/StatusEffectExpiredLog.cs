namespace ChronoDigger.Combat {
    public class StatusEffectExpiredLog : CombatLog {
        public StatusEffect StatusEffect { get; }

        public StatusEffectExpiredLog(Actor actor, StatusEffect statusEffect) : base(actor) {
            StatusEffect = statusEffect;
        }
    }
}

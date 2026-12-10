namespace ChronoDigger.Combat {
    /// <summary>Final damage taken, after resistances and block.</summary>
    public class DamageLog : CombatLog {
        public DamageInfo Info { get; }
        public int Blocked { get; }
        public int HealthLost { get; }
        public bool Killed { get; }
        public int Total => Blocked + HealthLost;

        public DamageLog(Actor actor, DamageInfo info, int blocked, int healthLost, bool killed) : base(actor) {
            Info = info;
            Blocked = blocked;
            HealthLost = healthLost;
            Killed = killed;
        }
    }
}

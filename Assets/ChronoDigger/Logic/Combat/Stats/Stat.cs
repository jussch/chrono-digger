namespace ChronoDigger.Combat {
    public static class Stat {
        private static CoreStats Core => CoreStats.Instance;

        public static ActorStat MaxHealth => Core.MaxHealth;
        public static ActorStat HealthRegenTime => Core.HealthRegenTime;
        public static ActorStat HealthRegen => Core.HealthRegen;
        public static ActorStat MaxMana   => Core.MaxMana;
        public static ActorStat ManaRegenTime   => Core.ManaRegenTime;
        public static ActorStat ManaRegen   => Core.ManaRegen;
        public static ActorStat IncomingDamage => Core.IncomingDamage;
        public static ActorStat OutgoingDamage => Core.OutgoingDamage;
        public static ActorStat ActionSpeed => Core.ActionSpeed;
        public static ActorStat Defence   => Core.Defence;
        public static ActorStat Wizardry  => Core.Wizardry;
        public static ActorStat Warrior   => Core.Warrior;
        public static ItemStat ItemLevel => Core.ItemLevel;
        public static ItemStat Variance => Core.Variance;
    }
}

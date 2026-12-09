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
        public static ActorStat PhysicalResistance => Core.PhysicalResistance;
        public static ActorStat MagicalResistance => Core.MagicalResistance;
        public static ActorStat FireResistance => Core.FireResistance;
        public static ActorStat ColdResistance => Core.ColdResistance;
        public static ActorStat MentalResistance => Core.MentalResistance;
        public static ActorStat LightningResistance => Core.LightningResistance;
        public static ActorStat HolyResistance => Core.HolyResistance;
        public static ActorStat DarkResistance => Core.DarkResistance;
        public static ActorStat PhysicalAmplification => Core.PhysicalAmplification;
        public static ActorStat MagicalAmplification => Core.MagicalAmplification;
        public static ActorStat FireAmplification => Core.FireAmplification;
        public static ActorStat ColdAmplification => Core.ColdAmplification;
        public static ActorStat MentalAmplification => Core.MentalAmplification;
        public static ActorStat LightningAmplification => Core.LightningAmplification;
        public static ActorStat HolyAmplification => Core.HolyAmplification;
        public static ActorStat DarkAmplification => Core.DarkAmplification;
        public static ItemStat ItemLevel => Core.ItemLevel;
        public static ItemStat Stacks => Core.Stacks;
        public static ItemStat Variance => Core.Variance;
    }
}

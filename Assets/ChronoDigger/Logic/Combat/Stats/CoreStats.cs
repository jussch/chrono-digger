namespace ChronoDigger.Combat {
    /// <summary>
    /// Registry of the stats code names directly, including each damage type's resistance
    /// and amplification. Everything else is reached through data (spell fields, equipment).
    /// </summary>
    // [CreateAssetMenu(menuName = "Combat/Core Stats")]
    public class CoreStats /* : ScriptableObject */ {
        public ActorStat MaxHealth, HealthRegenTime, HealthRegen,
                         MaxMana, ManaRegenTime, ManaRegen,
                         IncomingDamage, OutgoingDamage, ActionSpeed,
                         Defence, Wizardry, Warrior;

        public ActorStat PhysicalResistance, MagicalResistance, FireResistance, ColdResistance,
                         MentalResistance, LightningResistance, HolyResistance, DarkResistance;

        public ActorStat PhysicalAmplification, MagicalAmplification, FireAmplification, ColdAmplification,
                         MentalAmplification, LightningAmplification, HolyAmplification, DarkAmplification;

        public ItemStat ItemLevel, Stacks, Variance;

        private static CoreStats _instance;

        public static CoreStats Instance {
            get {
                // Unity version: _instance = Resources.Load<CoreStats>("CoreStats");
                // Explicit null check, not ??=, because Unity overloads == on UnityEngine.Object.
                if (_instance == null) _instance = CreateDefault();
                return _instance;
            }
        }

        /// <summary>Pass null to go back to the default.</summary>
        public static void SetInstance(CoreStats instance) => _instance = instance;

        // Temporary, Unity-free. Replaced by the Resources asset once this moves into Unity.
        private static CoreStats CreateDefault() => new CoreStats {
            MaxHealth = SampleStatData.MaxHealth,
            HealthRegenTime = SampleStatData.HealthRegenTime,
            HealthRegen = SampleStatData.HealthRegen,
            MaxMana = SampleStatData.MaxMana,
            ManaRegenTime = SampleStatData.ManaRegenTime,
            ManaRegen = SampleStatData.ManaRegen,
            IncomingDamage = SampleStatData.IncomingDamage,
            OutgoingDamage = SampleStatData.OutgoingDamage,
            ActionSpeed = SampleStatData.ActionSpeed,
            Defence = SampleStatData.Defence,
            Wizardry = SampleStatData.Wizardry,
            Warrior = SampleStatData.Warrior,
            PhysicalResistance = SampleStatData.PhysicalResistance,
            MagicalResistance = SampleStatData.MagicalResistance,
            FireResistance = SampleStatData.FireResistance,
            ColdResistance = SampleStatData.ColdResistance,
            MentalResistance = SampleStatData.MentalResistance,
            LightningResistance = SampleStatData.LightningResistance,
            HolyResistance = SampleStatData.HolyResistance,
            DarkResistance = SampleStatData.DarkResistance,
            PhysicalAmplification = SampleStatData.PhysicalAmplification,
            MagicalAmplification = SampleStatData.MagicalAmplification,
            FireAmplification = SampleStatData.FireAmplification,
            ColdAmplification = SampleStatData.ColdAmplification,
            MentalAmplification = SampleStatData.MentalAmplification,
            LightningAmplification = SampleStatData.LightningAmplification,
            HolyAmplification = SampleStatData.HolyAmplification,
            DarkAmplification = SampleStatData.DarkAmplification,
            ItemLevel = SampleStatData.ItemLevel,
            Stacks = SampleStatData.Stacks,
            Variance = SampleStatData.Variance,
        };
    }
}

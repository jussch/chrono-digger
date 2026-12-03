namespace ChronoDigger.Combat {
    /// <summary>
    /// Registry of the few stats engine code names directly. Everything else is reached
    /// through data (DamageType.ResistanceStat, spell fields, equipment).
    /// </summary>
    // [CreateAssetMenu(menuName = "Combat/Core Stats")]
    public class CoreStats /* : ScriptableObject */ {
        public ActorStat MaxHealth, HealthRegenTime, HealthRegen,
                         MaxMana, ManaRegenTime, ManaRegen,
                         IncomingDamage, OutgoingDamage, ActionSpeed,
                         Defence, Wizardry, Warrior;

        public ItemStat ItemLevel, Variance;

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
            ItemLevel = SampleStatData.ItemLevel,
            Variance = SampleStatData.Variance,
        };
    }
}

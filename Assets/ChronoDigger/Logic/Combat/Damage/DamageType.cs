namespace ChronoDigger.Combat {
    // [CreateAssetMenu(menuName = "Combat/Damage Type")]
    public class DamageType /* : ScriptableObject */ {
        public string DisplayName;
        public ActorStat ResistanceStat;
        public ActorStat AmplificationStat;

        public override string ToString() => DisplayName;
    }
}

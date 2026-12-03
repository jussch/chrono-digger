namespace ChronoDigger.Combat {
    public enum ActorAlignmentTargetTypes {
        Foe,
        Ally,
        Any,
    }

    public enum ActorAlignments {
        Player,
        Enemy,
        Neutral,
    }

    public static class ActorAlignment {
        public static bool IsValidAlignmentTarget(
            ActorAlignments userType,
            ActorAlignmentTargetTypes targetType,
            ActorAlignments targetActorType 
        ) {
            if (targetType == ActorAlignmentTargetTypes.Any) return true;
            return GetTargetAlignment(userType, targetType) == targetActorType;
        }

        public static ActorAlignments GetTargetAlignment(ActorAlignments userType, ActorAlignmentTargetTypes targetType) {
            switch (targetType) {
                case ActorAlignmentTargetTypes.Foe: return GetFoeAlignment(userType);
                case ActorAlignmentTargetTypes.Ally: return GetAllyAlignment(userType);
                default: return ActorAlignments.Neutral;
            }
        }

        public static ActorAlignments GetFoeAlignment(ActorAlignments forType) {
            switch (forType) {
                case ActorAlignments.Player: return ActorAlignments.Enemy;
                case ActorAlignments.Enemy: return ActorAlignments.Player;
                default: return ActorAlignments.Neutral;
            }
        }

        public static ActorAlignments GetAllyAlignment(ActorAlignments forType) {
            switch (forType) {
                case ActorAlignments.Player: return ActorAlignments.Player;
                case ActorAlignments.Enemy: return ActorAlignments.Enemy;
                default: return ActorAlignments.Neutral;
            }
        }
    }
}
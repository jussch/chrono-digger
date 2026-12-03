using System;

namespace ChronoDigger.Combat {
    /// <summary>One living actor in the combat whose alignment matches <see cref="TargetAlignment"/> from the user's side, within <see cref="Range"/> rows.</summary>
    [Serializable]
    public class SingleActorTargeting : TargetingRule {
        public int Range;
        public ActorAlignmentTargetTypes TargetAlignment = ActorAlignmentTargetTypes.Foe;
        public bool AllowTargetSelf;

        public override bool TargetsSingleActor => true;

        public override bool IsValid(Actor user, TargetSelection selection, CombatState state) {
            if (!(selection is ActorSelection actorSelection)) return false;
            var target = actorSelection.Actor;
            return (AllowTargetSelf || target != user)
                && ActorAlignment.IsValidAlignmentTarget(user.Alignment, TargetAlignment, target.Alignment)
                && state.Contains(target)
                && target.IsAlive
                && GridPos.RowDistance(user.Position, target.Position) <= Range;
        }
    }
}

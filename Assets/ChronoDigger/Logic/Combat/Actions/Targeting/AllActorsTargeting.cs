using System;
using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>Every living actor whose alignment matches <see cref="TargetAlignment"/> from the user's side, at any range.</summary>
    [Serializable]
    public class AllActorsTargeting : TargetingRule {
        public ActorAlignmentTargetTypes TargetAlignment = ActorAlignmentTargetTypes.Foe;
        public bool AllowTargetSelf;

        /// <summary>Valid while at least one actor matches.</summary>
        public override bool IsValid(Actor user, TargetSelection selection, CombatState state) {
            return selection is AlignmentSelection alignmentSelection
                && alignmentSelection.User == user
                && alignmentSelection.TargetAlignment == TargetAlignment
                && alignmentSelection.AllowTargetSelf == AllowTargetSelf
                && alignmentSelection.Resolve(state).Count > 0;
        }

        public override IEnumerable<TargetSelection> ValidSelections(Actor user, CombatState state) {
            var selection = new AlignmentSelection(user, TargetAlignment, AllowTargetSelf);
            return IsValid(user, selection, state) ? new[] { selection } : Array.Empty<TargetSelection>();
        }
    }
}

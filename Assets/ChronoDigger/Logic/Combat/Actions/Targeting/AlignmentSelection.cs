using System;
using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    /// <summary>Every living actor matching an alignment from the user's side, worked out again each time it resolves.</summary>
    public class AlignmentSelection : TargetSelection {
        public Actor User { get; }
        public ActorAlignmentTargetTypes TargetAlignment { get; }
        public bool AllowTargetSelf { get; }

        public AlignmentSelection(Actor user, ActorAlignmentTargetTypes targetAlignment, bool allowTargetSelf) {
            User = user ?? throw new ArgumentNullException(nameof(user));
            TargetAlignment = targetAlignment;
            AllowTargetSelf = allowTargetSelf;
        }

        public override IReadOnlyList<Actor> Resolve(CombatState state) {
            return state.Actors
                .Where(actor => actor.IsAlive
                    && (AllowTargetSelf || actor != User)
                    && ActorAlignment.IsValidAlignmentTarget(User.Alignment, TargetAlignment, actor.Alignment))
                .ToList();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    /// <summary>Authored: what an action is allowed to target.</summary>
    [Serializable]
    public abstract class TargetingRule {
        /// <summary>Whether this rule aims at one chosen actor. Blinded blocks such actions.</summary>
        public virtual bool TargetsSingleActor => false;

        public abstract bool IsValid(Actor user, TargetSelection selection, CombatState state);

        /// <summary>Every selection the user could declare right now. By default, one <see cref="ActorSelection"/> per actor this rule accepts.</summary>
        public virtual IEnumerable<TargetSelection> ValidSelections(Actor user, CombatState state) {
            return state.Actors
                .Select(actor => (TargetSelection)new ActorSelection(actor))
                .Where(selection => IsValid(user, selection, state));
        }
    }
}

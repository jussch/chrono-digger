using System.Linq;

namespace ChronoDigger.Combat {
    /// <summary>
    /// Picks a random action it can declare, aimed at a random selection that action's targeting rule allows.
    /// Stays idle when nothing can be declared.
    /// </summary>
    public class EnemyController : ActorController {
        public override void RequestIntent(CombatState combatState) {
            if (!User.IsIntentMissing) return;

            var choices = User.Actions.Slots
                .Select(slot => (slot, selections: ActionExecutor.ValidSelections(User, slot, combatState)))
                .Where(choice => choice.selections.Count > 0 && ActionExecutor.CanDeclare(User, choice.slot, combatState))
                .ToList();
            if (choices.Count == 0) return;

            var random = combatState.Random;
            var (chosenSlot, chosenSelections) = choices[random.Next(choices.Count)];
            var selection = chosenSelections[random.Next(chosenSelections.Count)];
            ActionExecutor.TryDeclare(User, chosenSlot, selection, combatState, out _);
        }
    }
}

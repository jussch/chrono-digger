namespace ChronoDigger.Combat {
    public class EnemyController : ActorController {
        public override void RequestIntent(CombatState combatState) {
            // Placeholder code that randomly suggests an available action.
            ActionSlot action = User.Actions.First;
            TargetSelection targetting = new ActorSelection(combatState.FirstPlayer);
            var declareResult = ActionExecutor.TryDeclare(User, action, targetting, combatState, out var intent);
            if (declareResult != DeclareResult.Success) {
                // Error...
            }
        }
    }
}
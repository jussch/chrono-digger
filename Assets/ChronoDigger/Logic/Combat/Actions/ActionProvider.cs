using System;
using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    // Wrapper for a list of actions to provider
    // Later will add simplicty functions for Unity Inspector to easy this.
    [Serializable]
    public class ActionProvider {
        public List<ActionDefinition> Definitions = new List<ActionDefinition>();

        public static implicit operator ActionProvider(List<ActionDefinition> actions) => From(actions);
        public static implicit operator ActionProvider(ActionDefinition[] actions) => From(actions);
        
        public static ActionProvider From(IEnumerable<ActionDefinition> actions) =>
            new ActionProvider() { Definitions = actions.ToList() };
    }
}
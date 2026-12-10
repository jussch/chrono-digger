using System.Collections.Generic;
using Marple.Core;

namespace ChronoDigger.Combat {
    // [CreateAssetMenu(menuName = "Combat/Action Definition")]
    public class ActionDefinition /* : ScriptableObject */ : IDescribable {
        // [field: SerializeField] on these two in Unity: they're auto-properties because IDescribable needs properties.
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public ActionCategory Category;

        public ParameterProfile ParameterProfile = new ParameterProfile();

        public ParameterValue Windup = ParameterValue.Raw(2);   // ticks before firing; 0 fires instantly, before any tick passes
        public ParameterValue Cooldown = ParameterValue.Raw(0); // ticks after firing before usable again

        // [SerializeReference] on the next three in Unity, so subclasses can be picked in the inspector.
        public TargetingRule Targeting;
        public List<ActionCost> Costs = new List<ActionCost>();
        public List<ActionEffect> Effects = new List<ActionEffect>();

        public override string ToString() => DisplayName;
    }
}

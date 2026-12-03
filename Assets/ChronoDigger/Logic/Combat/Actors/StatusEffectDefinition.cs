using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    public class StatusEffectDefinition /*: ScriptableObject */ : DescribableObject {
        public int MaxStacks = 0;
        public int BaseTime = 10;

        public bool UsesStacksAsTime;

        public bool StacksMultiplyModifiers;
        public List<StatModifier<ActorStat>> StatModifiers = new List<StatModifier<ActorStat>>();

        // Unity draws a [Flags] enum as a multi-select mask dropdown.
        public StatusFlags Flags;

        public bool HasMaxStacks => MaxStacks > 0;
    }
}

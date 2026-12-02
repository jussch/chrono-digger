using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    public class StatusEffectDefinition /*: ScriptableObject */ : DescribableObject {
        public int MaxStacks = 0;
        public int BaseTime = 10;

        public bool UsesStacksAsTime;

        public bool StacksMultiplyModifiers;
        public List<StatModifier<ActorStat>> StatModifiers;

        public bool HasMaxStacks => MaxStacks > 0;
    }
}

using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    public class StatusEffectDefinition /*: ScriptableObject */ : DescribableObject {
        public int MaxStacks = 0;
        public int BaseTime = 10;

        public bool ExpireOnNoStacks;

        public bool StacksMultiplyModifiers;
        public List<StatModifier<ActorStat>> StatModifiers = new List<StatModifier<ActorStat>>();
        
        public int CycleTime = 1;
        public int CycleStacksLost = 0;
        public ParameterProfile CycleEffectParameters = new ParameterProfile();
        public List<ActionEffect> CycleEffects = new List<ActionEffect>();

        // Unity draws a [Flags] enum as a multi-select mask dropdown.
        public StatusFlags Flags;

        public bool HasMaxStacks => MaxStacks > 0;

        public StatusEffectDefinition SetToStacksAsTime() {
            ExpireOnNoStacks = true;
            CycleTime = 1;
            CycleStacksLost = 1;
            return this;
        }
    }
}

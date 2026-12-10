using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    public class StatusEffectDefinition /*: ScriptableObject */ : DescribableObject {
        public int MaxStacks = 0;

        public StatusExpiry Expiry = StatusExpiry.Time;
        /// <summary>Ticks for <see cref="StatusExpiry.Time"/>, cycles for <see cref="StatusExpiry.MaxCycles"/>, otherwise unused.</summary>
        // Odin: [ShowIf] only for Time and MaxCycles, with a label that names the unit.
        public int BaseTime = 10;

        public bool StacksMultiplyModifiers;
        public List<StatModifier<ActorStat>> StatModifiers = new List<StatModifier<ActorStat>>();

        /// <summary>Ticks between cycles. 0 or less means the status never cycles.</summary>
        public int CycleTime = 1;
        public int CycleStacksLost = 0;
        public ParameterProfile CycleEffectParameters = new ParameterProfile();
        public List<ActionEffect> CycleEffects = new List<ActionEffect>();

        // Unity draws a [Flags] enum as a multi-select mask dropdown.
        public StatusFlags Flags;

        public bool HasMaxStacks => MaxStacks > 0;
        public bool HasCycles => CycleTime > 0;

        public StatusEffectDefinition SetToStacksAsTime() {
            Expiry = StatusExpiry.NoStacks;
            CycleTime = 1;
            CycleStacksLost = 1;
            return this;
        }
    }
}

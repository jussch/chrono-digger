using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    public class StatusEffectDefinition /*: ScriptableObject */ : DescribableObject {
        public int MaxStacks = 0;

        public StatusExpiry Expiry = StatusExpiry.Time;
        /// <summary>Ticks for <see cref="StatusExpiry.Time"/>, cycles for <see cref="StatusExpiry.MaxCycles"/>, otherwise unused.</summary>
        // Odin: [ShowIf] only for Time and MaxCycles, with a label that names the unit.
        public int BaseTime = 10;
        public StatusCountdown Countdown = StatusCountdown.Tick;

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

    /// <summary>What ends a status effect, and what <see cref="StatusEffectDefinition.BaseTime"/> counts.</summary>
    // Unity serializes this as an int: never renumber or reuse a value once assets exist.
    public enum StatusExpiry {
        /// <summary>Ends after BaseTime ticks.</summary>
        Time = 0,
        /// <summary>Ends after BaseTime cycles have fired.</summary>
        MaxCycles = 1,
        /// <summary>Ends when stacks reach 0. BaseTime is unused.</summary>
        NoStacks = 2,
        /// <summary>Never ends on its own. BaseTime is unused.</summary>
        Never = 3,
    }

    /// <summary>When a status effect counts down, and when it is removed once expired.</summary>
    // Unity serializes this as an int: never renumber or reuse a value once assets exist.
    public enum StatusCountdown {
        /// <summary>Counts down at the start of each tick and is removed at the end of the tick it expires.</summary>
        Tick = 0,
        /// <summary>Counts down at the end of each of its actor's turns and is removed right then, so N stacks cover the actor's next N turns whatever the turn order.</summary>
        ActorTurn = 1,
    }
}

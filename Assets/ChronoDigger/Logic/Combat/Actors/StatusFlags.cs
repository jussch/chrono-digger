using System;

namespace ChronoDigger.Combat {
    /// <summary>Behaviour an ailment imposes on the actor it's applied to. Combine freely on a <see cref="StatusEffectDefinition"/>.</summary>
    // Unity serializes this as an int: never renumber or reuse a value once assets exist.
    [Flags]
    public enum StatusFlags {
        None = 0,
        HaltIntent = 1 << 0,
        HaltCooldowns = 1 << 1,
        HaltRegen = 1 << 2,
        BlockAll = 1 << 3,
        BlockSpells = 1 << 4,
        BlockEquipment = 1 << 5,
        BlockActorTargeted = 1 << 6,
    }
}

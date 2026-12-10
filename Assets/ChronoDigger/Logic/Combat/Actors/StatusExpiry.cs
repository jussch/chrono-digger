namespace ChronoDigger.Combat {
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
}

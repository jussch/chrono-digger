using System;

namespace ChronoDigger.Combat {
    /// <summary>"2 Frost": a trait and how many levels of it a TC grants.</summary>
    [Serializable]
    public struct TraitEntry {
        public TraitDefinition Trait;
        public int Count;

        public static TraitEntry Create(TraitDefinition trait, int count = 1) =>
            new TraitEntry { Trait = trait, Count = count };

        public static implicit operator TraitEntry(TraitDefinition trait) => Create(trait);
        public static implicit operator TraitEntry((TraitDefinition trait, int count) quick) =>
            Create(quick.trait, quick.count);
    }
}

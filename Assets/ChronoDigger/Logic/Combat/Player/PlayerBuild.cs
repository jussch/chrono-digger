using System;
using System.Collections.Generic;
using System.Linq;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    /// <summary>The spells and equipment a player has picked so far, following a <see cref="PlayerBuildRules"/>.</summary>
    public class PlayerBuild {
        private readonly List<DescribableObject> _picks = new List<DescribableObject>();

        public PlayerBuild(PlayerBuildRules rules) {
            Rules = rules;
        }

        public PlayerBuildRules Rules { get; }
        public IReadOnlyList<DescribableObject> Picks => _picks;
        public int PicksRemaining => Rules.PickCount - _picks.Count;
        public bool IsComplete => PicksRemaining <= 0;

        public IEnumerable<SpellDefinition> Spells => _picks.OfType<SpellDefinition>();
        public IEnumerable<EquipmentDefinition> Equipment => _picks.OfType<EquipmentDefinition>();

        public bool CanPick(DescribableObject option) =>
            !IsComplete
            && Rules.Options.Contains(option)
            && (Rules.AllowDuplicates || !_picks.Contains(option));

        /// <exception cref="InvalidOperationException">When <see cref="CanPick"/> is false.</exception>
        public void Pick(DescribableObject option) {
            if (!CanPick(option)) throw new InvalidOperationException($"Can't pick {option} for this build.");
            _picks.Add(option);
        }
    }
}

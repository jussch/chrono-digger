using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using Marple.Core;

namespace ChronoDigger.Combat {
    /// Serializble helper class to pair along-side a value to describe that value's damage properties.
    [Serializable]
    public class DamageDescriptor {
        public List<DamageType> Types = new List<DamageType>();
        public DamageFlags Flags;

        public DamageInfo DefineInfo(Actor source, IDescribable effectSource) => new DamageInfo() {
            Source = source,
            EffectSource = effectSource,
            Types = new List<DamageType>(Types),
            Flags = Flags,
        };

        public bool HasType => Types.Count > 0;

        public override string ToString() => string.Join(" ", Types.Select(damType => damType.DisplayName));

        public static implicit operator DamageDescriptor(DamageType type) => new DamageDescriptor() { Types = { type } };
        public static implicit operator DamageDescriptor(DamageType[] types) => new DamageDescriptor() { Types = types.ToList() };
        public static implicit operator DamageDescriptor(List<DamageType> types) => new DamageDescriptor() { Types = new List<DamageType>(types) };
        
        public static DamageDescriptor Create(DamageType type, DamageFlags flags) => new DamageDescriptor() { Types = { type }, Flags = flags };
    }
}
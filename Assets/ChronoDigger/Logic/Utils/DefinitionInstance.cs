using System;
using Marple.Core;

namespace ChronoDigger.Utils {
    public abstract class DefinitionInstance : IDescribable {
        public abstract string DisplayName { get; }
        public abstract string Description { get; }
    }

    [Serializable]
    public class DefinitionInstance<TDefinition> : DefinitionInstance where TDefinition : DescribableObject {
        public IdObjectReference<TDefinition> DefinitionReference;
        
        public TDefinition Definition => DefinitionReference.Reference;

        public override string DisplayName => Definition?.DisplayName;
        public override string Description => Definition?.Description;
    }
}
using System;
using Marple.Core;

namespace ChronoDigger.Utils {
    public abstract class DefinitionInstance : IDescribable {
        public abstract string DisplayName { get; }
        public abstract string Description { get; }
        public abstract void Initialize();
    }

    [Serializable]
    public abstract class DefinitionInstance<TDefinition> : DefinitionInstance where TDefinition : DescribableObject {
        public IdObjectReference<TDefinition> DefinitionReference;
        
        public TDefinition Definition => DefinitionReference.Reference;

        public DefinitionInstance() {

        }

        public DefinitionInstance(TDefinition definition) {
            DefinitionReference = new IdObjectReference<TDefinition>(definition);
            Initialize();
        }

        public override string DisplayName => Definition?.DisplayName;
        public override string Description => Definition?.Description;
    }
}
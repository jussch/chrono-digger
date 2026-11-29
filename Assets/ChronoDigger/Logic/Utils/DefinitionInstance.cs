using System;
using Marple.Core;

namespace ChronoDigger.Utils {
    public abstract class DefinitionInstance : IDescribable {
        public abstract string DisplayName { get; }
        public abstract string Description { get; }
        public abstract void Initialize();
    }

    [Serializable]
    public abstract class DefinitionInstance<TSelf, TDefinition> : DefinitionInstance
        where TSelf : DefinitionInstance<TSelf, TDefinition>, new()
        where TDefinition : DescribableObject {
        public IdObjectReference<TDefinition> DefinitionReference;
        
        public TDefinition Definition => DefinitionReference.Reference;

        public override string DisplayName => Definition?.DisplayName;
        public override string Description => Definition?.Description;

        public void LoadDefinition(TDefinition definition) {
            DefinitionReference = new IdObjectReference<TDefinition>(definition);
            Initialize();
        }

        public static TSelf Create(TDefinition definition) {
            var instance = new TSelf();
            instance.LoadDefinition(definition);
            return instance;
        }
    }
}
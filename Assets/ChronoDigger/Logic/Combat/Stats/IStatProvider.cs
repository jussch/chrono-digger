namespace ChronoDigger.Combat {
    public interface IStatProvider<TSource, TTarget> 
            where TSource : StatDefinition<TSource>
            where TTarget : StatDefinition<TTarget> {
        StatModifierProfile<TSource, TTarget> ProvidedModifiers { get; }
        StatTable<TSource> ProviderStats { get; }
    }

    public interface IActorStatProvider : IStatProvider<ItemStat, ActorStat> {}
}
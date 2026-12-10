using System;

namespace ChronoDigger.Combat {
    public class StatusEffect {
        public StatusEffectDefinition Definition { get; }
        // Saving this will probably need an id reference rather than the Actor itself.
        public Actor Source { get; }
        public Actor Target { get; private set; }
        public int TimeAlive { get; private set; }
        public int TimeTotal { get; private set; }
        public int Stacks { get; private set; }
        
        public int TimeLeft => TimeTotal - TimeAlive;
        public int CurrentCycle => TimeAlive / Definition.CycleTime;

        public StatusEffect(StatusEffectDefinition definition, int stacks = 0, Actor source = null) {
            Definition = definition;
            Source = source;
            TimeTotal = definition.BaseTime;
            TimeAlive = 0;
            AddStacks(stacks);
        }

        public void SetTarget(Actor target) {
            Target = target;
        }

        /// <summary>Clamps at the definition's max stacks.</summary>
        public void AddStacks(int stacks) {
            Stacks += stacks;
            if (Definition.HasMaxStacks) Stacks = Math.Min(Stacks, Definition.MaxStacks);
        }

        public void Increment(int time) {
            ProcessTime(time);
        }

        public void Reload() {
            TimeTotal = Definition.BaseTime;
            TimeAlive = 0;
        }

        public void ApplyToStatTable(StatTable<ActorStat> statTable) {
            foreach (var statMod in Definition.StatModifiers) {
                // TODO: These will need descriptors later.
                if (Definition.StacksMultiplyModifiers) {
                    statMod.RetrieveStatFromTable(statTable).Add(Definition, statMod.Modifier.MultiplyScalar(Stacks));
                } else {
                    statMod.RetrieveStatFromTable(statTable).Add(Definition, statMod.Modifier);
                }
            }

            statTable.Calculate();
        }

        public void RemoveFromStatTable(StatTable<ActorStat> statTable) {
            foreach (var statMod in Definition.StatModifiers) {
                statMod.RetrieveStatFromTable(statTable).Remove(Definition);
            }

            statTable.Calculate();
        }

        private void ProcessTime(int ticks) {
            for (int tick = 0; tick < ticks; tick++) {
                int currentCycle = CurrentCycle;
                TimeAlive += 1;
                if (currentCycle != CurrentCycle) ProcessCycles(CurrentCycle - currentCycle);
            }
        }

        private void ProcessCycles(int cycles) {
            if (Definition.CycleEffects == null || Definition.CycleEffects.Count == 0) return;
            for (int i = 0; i < cycles; i++) {
                var context = GetEffectContext();
                foreach (var cycleEffect in Definition.CycleEffects) {
                    cycleEffect.Apply(context);
                }
                
                if (CycleStacksLost > 0) Stacks -= CycleStacksLost;
            }
        }

        private StatTable<ItemStat> GetStatTable() => new StatTable<ItemStat>((Stat.Stacks, Stacks));
        private EffectContext GetEffectContext() => EffectContext.Create(
            Source, 
            Target, 
            Definition.CycleEffectParameters.Tabulate(null, GetStatTable()));

        public bool IsExpired => ExpireOnNoStacks ? (Stacks <= 0) : (TimeLeft <= 0);
        public bool ExpireOnNoStacks => Definition.ExpireOnNoStacks;
        public int CycleStacksLost => Definition.CycleStacksLost;
    }
}

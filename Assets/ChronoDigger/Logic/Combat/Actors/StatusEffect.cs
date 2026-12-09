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
            int currentCycle = CurrentCycle;
            TimeAlive += time;
            if (UsesStacksAsTime) Stacks -= time;
            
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
                if (UsesStacksAsTime) Stacks -= 1;
                if (currentCycle != CurrentCycle) ProcessCycles(CurrentCycle - currentCycle);
            }
        }

        private void ProcessCycles(int cycles) {
            if (Definition.CycleEffects == null || Definition.CycleEffects.Count == 0) return;
            // TODO: Needs to define slot state or refactor slot state out of action context.
            // Or even better, create an EffectContext.
            ActionContext context = new ActionContext(Source, null, null);
            for (int i = 0; i < cycles; i++) {
                foreach (var cycleEffect in Definition.CycleEffects) {
                    cycleEffect.Apply(context, Target);
                }
            }
        }

        public bool IsExpired => UsesStacksAsTime ? (Stacks <= 0) : (TimeLeft <= 0);
        public bool UsesStacksAsTime => Definition.UsesStacksAsTime;
    }
}

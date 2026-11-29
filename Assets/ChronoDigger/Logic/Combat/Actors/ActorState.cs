using System;
using System.Collections.Generic;
using Marple.Core;

namespace ChronoDigger.Combat {
    public enum ActorStateValues {
        Health,
        Mana,
        Block,
        Stamina,
    }

    [Serializable]
    public class ActorState {
        public int Health;
        public int Mana;
        public int Block;
        public int Stamina;
        public int HealthRegenCycle;
        public int ManaRegenCycle;

        public List<StatusEffect> StatusEffects = new List<StatusEffect>();

        public ActorState(StatTable<ActorStat> statTable) {
            Health = statTable.GetValue(Stat.MaxHealth).ToInt();
            Mana = statTable.GetValue(Stat.MaxMana).ToInt();
            HealthRegenCycle = statTable.GetValue(Stat.HealthRegenTime).ToInt();
            ManaRegenCycle = statTable.GetValue(Stat.ManaRegenTime).ToInt();
            // ...
        }

        public ActorState(ActorState cloneState) {
            Health = cloneState.Health;
            Mana = cloneState.Mana;
            Block = cloneState.Block;
            Stamina = cloneState.Stamina;
            HealthRegenCycle = cloneState.HealthRegenCycle;
            ManaRegenCycle = cloneState.ManaRegenCycle;
            StatusEffects = new List<StatusEffect>(cloneState.StatusEffects);
        }

        public int GetValue(ActorStateValues stateValue) {
            return stateValue switch {
                ActorStateValues.Health => Health,
                ActorStateValues.Mana => Mana,
                ActorStateValues.Block => Block,
                ActorStateValues.Stamina => Stamina,
                _ => throw new ArgumentOutOfRangeException(),
            };
        }

        public void SetValue(ActorStateValues stateValue, int value) {
            switch (stateValue) {
                case ActorStateValues.Health: Health = value; break;
                case ActorStateValues.Mana: Mana = value; break;
                case ActorStateValues.Block: Block = value; break;
                case ActorStateValues.Stamina: Stamina = value; break;
                default: throw new ArgumentOutOfRangeException();
            };
        }

        public void ChangeValue(ActorStateValues stateValue, int change) {
            SetValue(stateValue, GetValue(stateValue) + change);
        }

        public ActorState Clone() => new ActorState(this);
    }
}

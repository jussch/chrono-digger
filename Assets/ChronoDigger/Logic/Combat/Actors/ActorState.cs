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
        public int BaseHealth;
        public int BaseMana;
        public int BaseBlock;
        public int BaseStamina;
        public int HealthRegenCycle;
        public int ManaRegenCycle;

        public List<StatusEffect> StatusEffects = new List<StatusEffect>();
        public ActorTempStateRecord TemporaryValues = new ActorTempStateRecord();

        public int Health => GetValue(ActorStateValues.Health);
        public int Mana => GetValue(ActorStateValues.Mana);
        public int Block => GetValue(ActorStateValues.Block);
        public int Stamina => GetValue(ActorStateValues.Stamina);

        public ActorState(StatTable<ActorStat> statTable) {
            BaseHealth = statTable.GetValue(Stat.MaxHealth).ToInt();
            BaseMana = statTable.GetValue(Stat.MaxMana).ToInt();
            HealthRegenCycle = statTable.GetValue(Stat.HealthRegenTime).ToInt();
            ManaRegenCycle = statTable.GetValue(Stat.ManaRegenTime).ToInt();
            // ...
        }

        public ActorState(ActorState cloneState) {
            BaseHealth = cloneState.BaseHealth;
            BaseMana = cloneState.BaseMana;
            BaseBlock = cloneState.BaseBlock;
            BaseStamina = cloneState.BaseStamina;
            HealthRegenCycle = cloneState.HealthRegenCycle;
            ManaRegenCycle = cloneState.ManaRegenCycle;
            StatusEffects = new List<StatusEffect>(cloneState.StatusEffects);
            TemporaryValues = new ActorTempStateRecord(cloneState.TemporaryValues);
        }

        /// <summary>Base plus all temporary amounts.</summary>
        public int GetValue(ActorStateValues stateValue) {
            return GetBaseValue(stateValue) + TemporaryValues.GetTotalValue(stateValue);
        }

        public int GetBaseValue(ActorStateValues stateValue) {
            return stateValue switch {
                ActorStateValues.Health => BaseHealth,
                ActorStateValues.Mana => BaseMana,
                ActorStateValues.Block => BaseBlock,
                ActorStateValues.Stamina => BaseStamina,
                _ => throw new ArgumentOutOfRangeException(),
            };
        }

        public void SetBaseValue(ActorStateValues stateValue, int value) {
            switch (stateValue) {
                case ActorStateValues.Health: BaseHealth = value; break;
                case ActorStateValues.Mana: BaseMana = value; break;
                case ActorStateValues.Block: BaseBlock = value; break;
                case ActorStateValues.Stamina: BaseStamina = value; break;
                default: throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>Spends temporary amounts first (soonest-expiring first), then base. Base doesn't go below 0.</summary>
        public void Spend(ActorStateValues stateValue, int amount) {
            if (amount <= 0) return;
            int leftOver = TemporaryValues.SpendAndReturn(stateValue, amount);
            SetBaseValue(stateValue, Math.Max(GetBaseValue(stateValue) - leftOver, 0));
        }

        /// <summary>Gains go to base; losses go through <see cref="Spend"/>.</summary>
        public void ChangeValue(ActorStateValues stateValue, int change) {
            if (change < 0) {
                Spend(stateValue, -change);
            } else {
                SetBaseValue(stateValue, GetBaseValue(stateValue) + change);
            }
        }

        public void Increment(int steps) {
            TemporaryValues.Increment(steps);
        }

        public void RemoveExpired() {
            TemporaryValues.RemoveExpired();
        }

        public ActorState Clone() => new ActorState(this);
    }
}

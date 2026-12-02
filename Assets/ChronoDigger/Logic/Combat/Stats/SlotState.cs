using System;

namespace ChronoDigger.Combat {
    [Serializable]
    public struct SlotState {
        public int Level;

        public StatTable<ItemStat> BuildStatTable() {
            var table = new StatTable<ItemStat>();
            table.Get(Stat.ItemLevel).SetBase(Level);
            return table; 
        }

        public void LevelUp(int levels = 1) {
            Level += levels;
        }

        public SlotState Clone() {
            return new SlotState() {
                Level = Level,
            };
        }
    }
}
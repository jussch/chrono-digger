using System;

namespace ChronoDigger.Combat {
    [Serializable]
    public struct SlotState {
        public int Level;
        public int Variance;

        /// <summary>The level shown to players. <see cref="Level"/> 0 is the base, shown as level 1.</summary>
        public int DisplayLevel => Level + 1;

        public StatTable<ItemStat> BuildStatTable() {
            var table = new StatTable<ItemStat>();
            table.Get(Stat.ItemLevel).SetBase(Level);
            table.Get(Stat.Variance).SetBase(Variance);
            return table; 
        }

        public void LevelUp(int levels = 1) {
            Level += levels;
        }

        public SlotState Clone() {
            return new SlotState() {
                Level = Level,
                Variance = Variance,
            };
        }
    }
}
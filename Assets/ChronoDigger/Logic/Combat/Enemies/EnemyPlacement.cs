using System;

namespace ChronoDigger.Combat {
    [Serializable]
    public class EnemyPlacement {
        public EnemyDefinition Enemy;
        public GridPos Position;
        public SlotState SlotState;
    }
}

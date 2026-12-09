using System;
using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    /// <summary>Levels up <see cref="Count"/> random spells when gained. The same spell can be picked more than once.</summary>
    [Serializable]
    public class LevelUpComponentEffect : UpgradeEffect {
        public ComponentType Type = ComponentType.Any;
        public ParameterValue Count = 1;
        public bool Randomize;
        
        public enum ComponentType { 
            Any,
            Spell,
            Equipment,
        }

        public override void OnGained(UpgradeContext context, Random random) {
            var levelables = GetLevelables(context).ToList();
            if (levelables.Count == 0) return;

            if (!Randomize) {
                throw new NotImplementedException("Non-Randomized not implemented.");
            }

            int count = GetCount(context);
            for (int i = 0; i < count; i++) {
                levelables[random.Next(levelables.Count)].LevelUp();
            }
        }

        public override string GetEffectText(UpgradeContext context) {
            int count = GetCount(context);
            string randText = Randomize ? "random " : "";
            string componentText = GetComponentTypeText(Type);
            return count == 1 ? $"Level up a {randText}{componentText}" : $"Level up {count} {randText}{componentText}(s)";
        }

        private int GetCount(UpgradeContext context) => Count.GetValue(context.Parameters).ToInt();
        private IEnumerable<ILevelable> GetLevelables(UpgradeContext context) {
            return Type switch {
                ComponentType.Any => context.Player.Spells.Cast<ILevelable>()
                    .Concat(context.Player.Equipment),
                ComponentType.Spell => context.Player.Spells,
                ComponentType.Equipment => context.Player.Equipment,
                _ => throw new ArgumentOutOfRangeException(),
            };
        }
        
        private string GetComponentTypeText(ComponentType componentType) {
            return componentType switch {
                ComponentType.Any => "anything",
                ComponentType.Spell => "spell",
                ComponentType.Equipment => "equipment",
                _ => throw new ArgumentOutOfRangeException(nameof(componentType), componentType, null)
            };
        }
    }
}

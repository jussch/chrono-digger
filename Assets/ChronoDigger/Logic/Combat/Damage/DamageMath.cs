using Marple.Core;

namespace ChronoDigger.Combat {
    public static class DamageMath {
        public const double DimishingValue = 10;
        public static Amount DiminishingReduction(Amount reduction) {
            if (reduction < 0) return 1 + (1 / (1 + DimishingValue)) * reduction.Abs();
            return 1 - (reduction / (DimishingValue + reduction));
        }

        public static Amount ApplyResistance(Amount damage, Amount resistance) {
            return damage * DiminishingReduction(resistance);
        }

        public static Amount ApplyAmplification(Amount damage, Amount amplification) {
            return damage * amplification.AsPercent();
        }
    }
}
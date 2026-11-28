using System.Collections.Generic;

namespace ChronoDigger.Combat {
    public static class StatDerivationValidator {
        /// <summary>
        /// Walks every derivation reachable from <paramref name="start"/>. Returns the first cycle
        /// found as a path that begins and ends on the same stat (e.g. [A, B, A]), or null.
        /// The cycle may not include <paramref name="start"/> itself.
        /// </summary>
        public static List<TStat> FindCycle<TStat>(TStat start) where TStat : StatDefinition<TStat> {
            return Visit(start, new List<TStat>(), new HashSet<TStat>());
        }

        private static List<TStat> Visit<TStat>(TStat stat, List<TStat> path, HashSet<TStat> cleared) where TStat : StatDefinition<TStat> {
            if (stat == null || cleared.Contains(stat)) return null;

            int index = path.IndexOf(stat);
            if (index >= 0) {
                var cycle = path.GetRange(index, path.Count - index);
                cycle.Add(stat);
                return cycle;
            }

            path.Add(stat);
            if (stat.Derivations != null) {
                foreach (var derivation in stat.Derivations) {
                    var cycle = Visit(derivation.Stat, path, cleared);
                    if (cycle != null) return cycle;
                }
            }
            path.RemoveAt(path.Count - 1);
            cleared.Add(stat);
            return null;
        }
    }
}

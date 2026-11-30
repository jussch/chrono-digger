using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    public class ActorTempStateRecord {
        private readonly Dictionary<ActorStateValues, List<Entry>> _entries = new();

        public ActorTempStateRecord() {

        }

        public ActorTempStateRecord(ActorTempStateRecord clone) {
            _entries = new Dictionary<ActorStateValues, List<Entry>>(clone._entries);
            foreach (var key in _entries.Keys) {
                _entries[key] = _entries[key].Select(entry => entry.Clone()).ToList();
            }
        }

        public int GetTotalValue(ActorStateValues stateValue) {
            if (!_entries.ContainsKey(stateValue)) return 0;

            return _entries[stateValue].Aggregate(0, (total, entry) => total + entry.Value);
        }

        public void AddTimedValue(ActorStateValues stateValue, int value, int time) {
            if (value <= 0 || time <= 0) return;
            var list = GetOrCreateEntry(stateValue);
            list.Add(new Entry(time, value));
            SortList(list);
        }

        private List<Entry> GetOrCreateEntry(ActorStateValues stateValue) {
            if (_entries.ContainsKey(stateValue)) return _entries[stateValue];
            _entries.Add(stateValue, new List<Entry>());
            return _entries[stateValue];
        }

        public void Increment(int steps) {
            foreach (var list in _entries.Values) {
                for (int i = list.Count - 1; i >= 0; i--) {
                    list[i].TimeLeft -= steps;

                    if (list[i].TimeLeft <= 0) {
                        list.RemoveAt(i);
                    }
                }
            }
        }

        // Returns an int based on how much didn't get spent.
        public int SpendAndReturn(ActorStateValues stateValue, int value) {
            if (!_entries.TryGetValue(stateValue, out var list)) return value;

            int leftOvers = value;
            for (int i = 0; i < list.Count; i++) {
                if (leftOvers <= list[i].Value) {
                    list[i].Value -= leftOvers;
                    leftOvers = 0;
                    break;
                } else {
                    leftOvers -= list[i].Value;
                    list[i].Value = 0;
                }
            }

            Cleanup(list);
            return leftOvers;
        }

        private void Cleanup() {
            foreach (var list in _entries.Values) {
                Cleanup(list);
            }
        }

        private static void Cleanup(List<Entry> list) {
            for (int i = list.Count - 1; i >= 0; i--) {
                if (list[i].IsExpired) {
                    list.RemoveAt(i);
                }
            }
        }

        // Sort lists by time remaining.
        private static void SortList(List<Entry> entryList) {
            entryList.Sort((e1, e2) => e1.TimeLeft - e2.TimeLeft);
        }

        /**
         * Subclasses
         */
        public class Entry {
            public int TimeLeft;
            public int Value;

            public Entry(int timeLeft, int value) {
                TimeLeft = timeLeft;
                Value = value;
            }

            public bool IsExpired => TimeLeft <= 0 || Value <= 0;

            public Entry Clone() => new Entry(TimeLeft, Value);
        }
    }
}
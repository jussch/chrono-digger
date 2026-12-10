using System.Collections.Generic;
using ChronoDigger.Combat;

namespace ChronoDigger.Tests {
    internal class RecordingEffect : ActionEffect {
        public readonly List<(Actor user, Actor target)> Applied = new List<(Actor user, Actor target)>();

        public override void Apply(EffectContext context) {
            Applied.Add((context.Source, context.Target));
        }

        public override string GetEffectText(EffectContext context) => "Recording";
    }
}

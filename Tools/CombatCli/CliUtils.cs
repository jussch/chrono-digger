using System;
using System.Linq;
using Marple.Core;

namespace ChronoDigger.Cli {
    public static class CliUtils {
        /// <summary>Progress as pips, "x" per tick done and "-" per tick left, e.g. "[xx-]".</summary>
        public static string Pips(int total, int remaining) {
            int done = total - remaining;
            return $"[{new string('x', done)}{new string('-', remaining)}]";
        }

        /// <summary>Pips with nothing done yet, e.g. "[---]".</summary>
        public static string Pips(int total) => Pips(total, total);

        /// <summary>
        /// Pips at a non-normal <paramref name="speed"/> (a percentage). The pips cleared on the next tick that clears any
        /// show how many more ticks they wait after the next one, e.g. "[x1-]" at 50% or "[xx00]" at 150%.
        /// Simulates progress the same way <c>Intent.Increment</c> does.
        /// </summary>
        public static string PipsPartial(int total, int remaining, Amount speed, Amount partial) {
            if (speed <= 0 || remaining == 0) return Pips(total, remaining);
            int done = total - remaining;
            Amount rate = speed.AsPercent();
            Amount progress = partial;
            int ticks = 0;
            int cleared = 0;
            while (cleared == 0) {
                ticks++;
                progress += rate;
                cleared = progress.ToInt();
            }

            cleared = Math.Min(cleared, remaining);
            string countdown = string.Concat(Enumerable.Repeat((ticks - 1).ToString(), cleared));
            return $"[{new string('x', done)}{countdown}{new string('-', remaining - cleared)}]";
        }
    }
}
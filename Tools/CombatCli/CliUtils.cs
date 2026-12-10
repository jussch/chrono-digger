namespace ChronoDigger.Cli {
    public static class CliUtils {
        /// <summary>Progress as pips, "x" per tick done and "-" per tick left, e.g. "[xx-]".</summary>
        public static string Pips(int total, int remaining) {
            int done = total - remaining;
            return $"[{new string('x', done)}{new string('-', remaining)}]";
        }

        /// <summary>Pips with nothing done yet, e.g. "[---]".</summary>
        public static string Pips(int total) => Pips(total, total);
    }
}

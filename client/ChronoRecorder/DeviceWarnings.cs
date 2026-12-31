using System.Collections.Generic;

namespace ChronoRecorder
{
    /// <summary>
    /// Keeps a problem with a sound device from being announced every time recording starts. A recording starts with
    /// every game, pause and restart, and a chosen microphone that isn't plugged in is still missing each time. It is
    /// said once, and again only if the problem changes or the device came back and was lost again.
    /// </summary>
    public sealed class DeviceWarnings
    {
        private readonly Dictionary<string, string> told = new Dictionary<string, string>();

        /// <summary>Call once per source each time a recording opens it, with null for <paramref name="problem"/> when it is fine.</summary>
        public bool ShouldTell(string source, string? problem)
        {
            if (problem == null)
            {
                told.Remove(source);
                return false;
            }

            if (told.TryGetValue(source, out var last) && last == problem) return false;
            told[source] = problem;
            return true;
        }
    }
}

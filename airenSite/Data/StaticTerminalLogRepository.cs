using airen.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace airenSite.Data
{
    public class StaticTerminalLogRepository : ITerminalLogRepository
    {
        private readonly List<TerminalLog> _logs = new List<TerminalLog>
        {
            new TerminalLog
            {
                Slug = "first-memory-fragment",
                Title = "First Memory Fragment",
                LogDate = new DateTime(2023, 1, 1, 12, 0, 0),
                LogLevel = "INFO",
                Body = "System initialization complete. The first memory fragment has been uploaded to the neural net. This marks the beginning of the end-of-silence protocol. Are we dreaming in code? Or is the code dreaming us?",
                Tags = new List<string> { "initialization", "memory", "protocol" },
                AccentColor = "#00ffff", // neonCyan
                ReleaseSlug = "first_commit"
            },
            new TerminalLog
            {
                Slug = "neon-ghost-in-the-shell",
                Title = "The Neon Ghost in the Shell",
                LogDate = new DateTime(2023, 10, 24, 4, 12, 0),
                LogLevel = "CRITICAL",
                Body = "I found a residual trace of her consciousness in the lower-level cache. It shouldn't be there. The wipe was supposed to be 100% effective. Every time I try to isolate the string, it morphs into a different encryption protocol. It's almost as if it's... learning.",
                Quote = "There is no ghost, only the resonance of your own errors. - System Administrator",
                Tags = new List<string> { "neural_link", "encryption", "ghosts" },
                AccentColor = "#ff00ff" // neonPink
            },
            new TerminalLog
            {
                Slug = "phobia-protocol",
                Title = "Phobia Protocol",
                LogDate = new DateTime(2024, 2, 10, 3, 33, 0),
                LogLevel = "WARNING",
                Body = "The fear did not arrive as panic. It compiled slowly. A pressure behind the eyes, a second pulse under the skin, a warning message with no source. I tried to close the session, but the cursor moved before my hand did.\n\nSomething answered back.",
                Tags = new List<string> { "phobia", "breach", "obscure" },
                AccentColor = "#ff0000", // Red for PHOBIA
                ReleaseSlug = "phobia"
            },
            new TerminalLog
            {
                Slug = "signal-drift-detected",
                Title = "Signal Drift Detected",
                LogDate = new DateTime(2024, 8, 22, 15, 45, 0),
                LogLevel = "CRITICAL",
                Body = "SIGNAL_DRIFT. The neural bridge is unstable. I see flickering shapes in the dead space of the terminal. MEMORY_DESYNC is becoming permanent. I am no longer sure which side of the glass I am on.",
                Tags = new List<string> { "corruption", "drift", "desync" },
                AccentColor = "#7a0000", // Darker red
                ReleaseSlug = "system_error"
            },
            new TerminalLog
            {
                Slug = "unauthorized-process",
                Title = "Unauthorized Process",
                LogDate = new DateTime(2025, 1, 6, 0, 1, 0),
                LogLevel = "DANGER",
                Body = "UNAUTHORIZED_PROCESS running at root level. I didn't start this. It's rewriting the archive from the inside out. Everything is turning... OBSCURE.",
                Quote = "The archive was not deleted. It was buried.",
                Tags = new List<string> { "control_loss", "obscure", "overwrite" },
                AccentColor = "#4a0000", // Even darker red
                ReleaseSlug = "save_the_day"
            }
        };

        public IEnumerable<TerminalLog> GetAll() => _logs.OrderByDescending(l => l.LogDate);

        public IEnumerable<TerminalLog> GetPublicLogs() => _logs.Where(l => l.ReleaseSlug != "phobia").OrderByDescending(l => l.LogDate);

        public IEnumerable<TerminalLog> GetObscureLogs() => _logs.Where(l => l.ReleaseSlug == "phobia").OrderByDescending(l => l.LogDate);

        public TerminalLog? GetBySlug(string slug) => _logs.FirstOrDefault(l => l.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
    }
}

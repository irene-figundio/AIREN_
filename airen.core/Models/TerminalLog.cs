using System;
using System.Collections.Generic;

namespace airen.core.Models
{
    public class TerminalLog
    {
        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime LogDate { get; set; }
        public string LogLevel { get; set; } = "INFO";
        public string Body { get; set; } = string.Empty;
        public string? Quote { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public string? ImageUrl { get; set; }
        public string AccentColor { get; set; } = "#00ffff"; // Default neonCyan
        public string? ReleaseSlug { get; set; }
    }
}

using System;

namespace airen.core.Models
{
    public class AirenRelease
    {
        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public bool IsObscure { get; set; }
    }
}

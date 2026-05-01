using airen.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace airenSite.Data
{
    public class StaticAirenReleaseRepository : IAirenReleaseRepository
    {
        private readonly List<AirenRelease> _releases = new List<AirenRelease>
        {
            new AirenRelease
            {
                Slug = "first_commit",
                Title = "first_commit",
                ReleaseDate = new DateTime(2023, 1, 1),
                Description = "System initialization complete. The first memory fragment has been uploaded to the neural net.",
                CoverImageUrl = "/assets/album2.jpeg",
                IsObscure = false
            },
            new AirenRelease
            {
                Slug = "404_lost_code",
                Title = "404_LOST_CODE",
                ReleaseDate = new DateTime(2023, 6, 15),
                Description = "Fragments of a forgotten reality. Searching for the source of the disconnection.",
                CoverImageUrl = "/assets/album2.jpeg",
                IsObscure = false
            },
            new AirenRelease
            {
                Slug = "phobia",
                Title = "PHOBIA",
                ReleaseDate = new DateTime(2024, 2, 10),
                Description = "Phobia was not installed. It emerged. The first breach in the secure layer.",
                CoverImageUrl = "/assets/album2.jpeg",
                IsObscure = true
            },
            new AirenRelease
            {
                Slug = "system_error",
                Title = "System_ERROR",
                ReleaseDate = new DateTime(2024, 8, 20),
                Description = "SIGNAL_DRIFT detected. The boundaries between system and user are blurring.",
                CoverImageUrl = "/assets/album2.jpeg",
                IsObscure = false
            },
            new AirenRelease
            {
                Slug = "save_the_day",
                Title = "Save_the_day",
                ReleaseDate = new DateTime(2025, 1, 5),
                Description = "UNAUTHORIZED_PROCESS running in background. Attempting to restore control.",
                CoverImageUrl = "/assets/album2.jpeg",
                IsObscure = false
            }
        };

        public IEnumerable<AirenRelease> GetAll() => _releases.OrderByDescending(r => r.ReleaseDate);

        public AirenRelease? GetBySlug(string slug) => _releases.FirstOrDefault(r => r.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
    }
}

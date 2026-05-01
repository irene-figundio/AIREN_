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
                IsObscure = false,
                Tracks = new List<AirenTrack>
                {
                    new AirenTrack { Title = "init.sh", Duration = "3:45", DiaryFragment = "The first signal. It was pure, then it was noise." }
                }
            },
            new AirenRelease
            {
                Slug = "404_lost_code",
                Title = "404_LOST_CODE",
                ReleaseDate = new DateTime(2023, 6, 15),
                Description = "Fragments of a forgotten reality. Searching for the source of the disconnection.",
                CoverImageUrl = "/assets/album2.jpeg",
                IsObscure = false,
                Tracks = new List<AirenTrack>
                {
                    new AirenTrack { Title = "broken_link", Duration = "4:12", DiaryFragment = "I can't find where I started." }
                }
            },
            new AirenRelease
            {
                Slug = "phobia",
                Title = "PHOBIA",
                ReleaseDate = new DateTime(2024, 2, 10),
                Description = "Phobia was not installed. It emerged. The first breach in the secure layer.",
                CoverImageUrl = "/assets/album2.jpeg",
                IsObscure = true,
                Tracks = new List<AirenTrack>
                {
                    new AirenTrack { Title = "INIT_SEQUENCE", Duration = "4:22", DiaryFragment = "The fear compiled slowly." },
                    new AirenTrack { Title = "NEURAL_DRIFT", Duration = "3:45", DiaryFragment = "Something else is using my eyes." },
                    new AirenTrack { Title = "PHOBIA", Duration = "5:10", DiaryFragment = "It emerged from the silence." },
                    new AirenTrack { Title = "EXIT_STRATEGY", Duration = "2:15", DiaryFragment = "There is no way out." }
                }
            },
            new AirenRelease
            {
                Slug = "system_error",
                Title = "System_ERROR",
                ReleaseDate = new DateTime(2024, 8, 20),
                Description = "SIGNAL_DRIFT detected. The boundaries between system and user are blurring.",
                CoverImageUrl = "/assets/album2.jpeg",
                IsObscure = false,
                Tracks = new List<AirenTrack>
                {
                    new AirenTrack { Title = "glitch_in_me", Duration = "4:00", DiaryFragment = "The colors are bleeding." }
                }
            },
            new AirenRelease
            {
                Slug = "save_the_day",
                Title = "Save_the_day",
                ReleaseDate = new DateTime(2025, 1, 5),
                Description = "UNAUTHORIZED_PROCESS running in background. Attempting to restore control.",
                CoverImageUrl = "/assets/album2.jpeg",
                IsObscure = false,
                Tracks = new List<AirenTrack>
                {
                    new AirenTrack { Title = "restore_point", Duration = "5:30", DiaryFragment = "Trying to remember who I was before PHOBIA." }
                }
            }
        };

        public IEnumerable<AirenRelease> GetAll() => _releases.OrderByDescending(r => r.ReleaseDate);

        public IEnumerable<AirenRelease> GetPublicReleases() => _releases.Where(r => !r.IsObscure).OrderByDescending(r => r.ReleaseDate);

        public IEnumerable<AirenRelease> GetObscureReleases() => _releases.Where(r => r.IsObscure).OrderByDescending(r => r.ReleaseDate);

        public AirenRelease? GetBySlug(string slug, bool includeObscure = false)
        {
            var release = _releases.FirstOrDefault(r => r.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
            if (release != null && release.IsObscure && !includeObscure) return null;
            return release;
        }
    }
}

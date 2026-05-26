using airen.core.Models;
using System.Collections.Generic;

namespace airenSite.Data
{
    public interface IAirenReleaseRepository
    {
        IEnumerable<AirenRelease> GetAll();
        IEnumerable<AirenRelease> GetPublicReleases();
        IEnumerable<AirenRelease> GetObscureReleases();
        AirenRelease? GetBySlug(string slug, bool includeObscure = false);
    }
}

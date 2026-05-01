using airen.core.Models;
using System.Collections.Generic;

namespace airenSite.Data
{
    public interface IAirenReleaseRepository
    {
        IEnumerable<AirenRelease> GetAll();
        AirenRelease? GetBySlug(string slug);
    }
}

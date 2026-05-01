using airen.core.Models;
using System.Collections.Generic;

namespace airenSite.Data
{
    public interface ITerminalLogRepository
    {
        IEnumerable<TerminalLog> GetAll();
        TerminalLog? GetBySlug(string slug);
    }
}

using airen.core.Models;
using System.Collections.Generic;

namespace airenSite.Data
{
    public interface ITerminalLogRepository
    {
        IEnumerable<TerminalLog> GetAll();
        IEnumerable<TerminalLog> GetPublicLogs();
        IEnumerable<TerminalLog> GetObscureLogs();
        TerminalLog? GetBySlug(string slug);
    }
}

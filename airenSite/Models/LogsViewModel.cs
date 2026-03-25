using System.Collections.Generic;
using airen.core.Models;

namespace airenSite.Models
{
    public class LogsViewModel
    {
        public IEnumerable<Post_history> PostHistories { get; set; } = new List<Post_history>();
    }
}

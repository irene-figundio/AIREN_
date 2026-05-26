using System;
using System.ComponentModel.DataAnnotations;

namespace airen.core.Models
{
    public class Story_state
    {
        [Key]
        public DateTime story_date { get; set; }
        public string? global_phase { get; set; }
        public string? current_conflict { get; set; }
        public string? world_rules { get; set; }
        public string? forbidden_facts { get; set; }
        public string? visual_style_global { get; set; }
        public string? last_global_event { get; set; }
    }
}

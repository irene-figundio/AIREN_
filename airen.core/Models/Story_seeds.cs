using System;
using System.ComponentModel.DataAnnotations;

namespace airen.core.Models
{
    public class Story_seeds
    {
        [Key]
        public int seed_id { get; set; }
        public int character_id { get; set; }
        public string? micro_event { get; set; }
        public string? location { get; set; }
        public string? emotion { get; set; }
        public int priority { get; set; }
        public bool used { get; set; }
    }
}

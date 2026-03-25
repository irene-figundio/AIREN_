using System;
using System.ComponentModel.DataAnnotations;

namespace airen.core.Models
{
    public class Character
    {
        [Key]
        public int character_id { get; set; }
        public string? name { get; set; }
        public bool active { get; set; }
        public string? voice_style { get; set; }
        public string? bio_short { get; set; }
        public string? linguistic_tics { get; set; }
        public string? current_goal { get; set; }
        public string? default_location { get; set; }
        public string? visual_prompt_base { get; set; }
        public string? negative_prompt { get; set; }
        public decimal posting_frequency_weight { get; set; }
        public DateTime? last_post_at { get; set; }
    }
}

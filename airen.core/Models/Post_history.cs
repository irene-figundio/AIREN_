using System;
using System.ComponentModel.DataAnnotations;

namespace airen.core.Models
{
    public class Post_history
    {
        [Key]
        public int post_id { get; set; }
        public DateTime created_at { get; set; }
        public int character_id { get; set; }
        public string? scene_title { get; set; }
        public string? micro_event { get; set; }
        public string? emotion { get; set; }
        public string? caption { get; set; }
        public string? image_prompt { get; set; }
        public string? image_url { get; set; }
        public string? status { get; set; }
        public string? published_to { get; set; }
        public string? continuity_location { get; set; }
        public string? continuity_goal { get; set; }
        public string? continuity_new_fact { get; set; }
        public string? continuity_open_loop { get; set; }
    }
}

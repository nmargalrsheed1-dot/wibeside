
using System;
using System.ComponentModel.DataAnnotations;

namespace AlBattanaUniversity.Models
{
    public class NewsImage
    {
        public int ImageID { get; set; }

        public int NewsID { get; set; }

        [Required]
        [StringLength(500)]
        public string ImagePath { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public NewsAndAnnouncement? News { get; set; }
    }
}

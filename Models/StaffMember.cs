using System.ComponentModel.DataAnnotations;

namespace AlBattanaUniversity.Models
{
    public class StaffMember
    {
        [Key]
        public int MemberID { get; set; }

        public int CategoryID { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? EnglishName { get; set; }

        [StringLength(150)]
        public string? JobTitle { get; set; }

        [StringLength(150)]
        public string? Department { get; set; }

        [StringLength(200)]
        public string? Specialty { get; set; }

        public string? Bio { get; set; }

        [StringLength(200)]
        public string? Email { get; set; }

        [StringLength(500)]
        public string? ImagePath { get; set; }

        [StringLength(500)]
        public string? CVPath { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public StaffCategory? Category { get; set; }
    }
}
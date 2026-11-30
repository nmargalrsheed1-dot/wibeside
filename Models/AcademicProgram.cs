using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlBattanaUniversity.Models
{
    [Table("AcademicPrograms")]
    public class AcademicProgram
    {
        [Key]
        public int ProgramID { get; set; }

        [Required]
        [StringLength(200)]
        public string ProgramName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Degree { get; set; } = string.Empty;

        public string? Description { get; set; }

        [StringLength(100)]
        public string? ProgramDuration { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
    }
}
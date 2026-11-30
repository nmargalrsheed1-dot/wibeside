using System.ComponentModel.DataAnnotations;

namespace AlBattanaUniversity.Models
{
    public class StaffCategory
    {
        [Key]
        public int CategoryID { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        [StringLength(20)]
        public string? Icon { get; set; }

        public ICollection<StaffMember> StaffMembers { get; set; }
            = new List<StaffMember>();
    }
}
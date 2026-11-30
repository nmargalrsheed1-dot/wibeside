using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AlBattanaUniversity.ViewModels
{
    public class StaffMemberFormViewModel
    {
        public int MemberID { get; set; }

        [Required(ErrorMessage = "يرجى إدخال الاسم الكامل")]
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

        [EmailAddress(ErrorMessage = "يرجى إدخال بريد إلكتروني صحيح")]
        [StringLength(200)]
        public string? Email { get; set; }

        [Required(ErrorMessage = "يرجى اختيار الفئة")]
        public int CategoryID { get; set; }

        public string? EmployeeQualification { get; set; }

        public IFormFile? ImageFile { get; set; }

        public IFormFile? CVFile { get; set; }

        public string? ExistingImagePath { get; set; }

        public string? ExistingCVPath { get; set; }
    }
}

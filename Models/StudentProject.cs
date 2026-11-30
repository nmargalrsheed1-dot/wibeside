using System;
using System.ComponentModel.DataAnnotations;

namespace AlBattanaUniversity.Models
{
	public class StudentProject
	{
		public int ProjectID { get; set; }

		[Required(ErrorMessage = "يرجى إدخال اسم المشروع")]
		[StringLength(200)]
		public string ProjectName { get; set; } = string.Empty;

		[Required(ErrorMessage = "يرجى إدخال وصف المشروع")]
		public string Description { get; set; } = string.Empty;

		[Required(ErrorMessage = "يرجى إدخال أسماء الطلاب")]
		public string StudentNames { get; set; } = string.Empty;

		public string? ImagePath { get; set; }

		public string? ProjectUrl { get; set; }

		public bool IsActive { get; set; } = true;

		public DateTime CreatedAt { get; set; }
	}
}
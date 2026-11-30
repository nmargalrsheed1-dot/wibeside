using System;
using System.ComponentModel.DataAnnotations;

namespace AlBattanaUniversity.Models
{
	public class AdmissionContent
	{
		public int AdmissionID { get; set; }

		[Required]
		[StringLength(50)]
		public string SectionType { get; set; } = string.Empty;

		[Required(ErrorMessage = "يرجى إدخال العنوان")]
		[StringLength(200)]
		public string Title { get; set; } = string.Empty;

		[Required(ErrorMessage = "يرجى إدخال التفاصيل")]
		public string Content { get; set; } = string.Empty;

		public int DisplayOrder { get; set; } = 0;

		public bool IsPublished { get; set; } = true;

		public DateTime CreatedAt { get; set; }

		public DateTime? UpdatedAt { get; set; }
	}
}
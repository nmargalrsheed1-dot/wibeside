
using System;
using System.ComponentModel.DataAnnotations;

namespace AlBattanaUniversity.Models
{
	public class NewsAndAnnouncement
	{
		public int NewsID { get; set; }

		[Required(ErrorMessage = "يرجى إدخال عنوان الخبر")]
		[StringLength(200)]
		public string Title { get; set; } = string.Empty;

		[Required(ErrorMessage = "يرجى إدخال تفاصيل الخبر")]
		public string Content { get; set; } = string.Empty;

		[Required(ErrorMessage = "يرجى تحديد نوع المحتوى")]
		[StringLength(50)]
		public string NewsType { get; set; } = "خبر";

		[StringLength(500)]
		public string? ImagePath { get; set; }

		public bool IsPublished { get; set; } = true;

		public DateTime CreatedAt { get; set; }

		public DateTime? PublishedAt { get; set; }
	}
}

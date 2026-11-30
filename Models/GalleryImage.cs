
using System;
using System.ComponentModel.DataAnnotations;

namespace AlBattanaUniversity.Models
{
	public class GalleryImage
	{
		public int ImageID { get; set; }

		[Required(ErrorMessage = "يرجى إدخال عنوان الصورة")]
		[StringLength(200)]
		public string ImageTitle { get; set; } = string.Empty;

		public string? Description { get; set; }

		[Required]
		[StringLength(500)]
		public string ImagePath { get; set; } = string.Empty;

		public bool IsActive { get; set; } = true;

		public DateTime CreatedAt { get; set; }
	}
}

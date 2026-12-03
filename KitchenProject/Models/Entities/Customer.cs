using KitchenProject.Classes;
using System.ComponentModel.DataAnnotations;

namespace KitchenProject.Models.Entities
{
	public class Customer:BaseEntity
	{
		//كود لكل عميل
		[StringLength(20)]
		public required string CustomerNo { get; set; }

		[Required(ErrorMessage = "اسم العميل مطلوب")]
		[StringLength(60, ErrorMessage = "اسم العميل لا يتجاوز 60 حرفاً")]
		[SafeName(strictlyLettersOnly: true)]
		public required string Name { get; set; }

		[Required(ErrorMessage = "رقم الهاتف مطلوب")]
		[RegularExpression(@"^\d{10}$", ErrorMessage = "رقم الهاتف 10 أرقام، مثل 0912345678")]
		public required string Phone { get; set; }

		[MaxLength(14)]
		public string? Phone2 { get; set; }

		[MaxLength(30), EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
		public string? Email { get; set; }

		// الإجباري الاسم والهاتف فقط حتى تكون إضافة العميل سريعة على الموظف
		[MaxLength(250)]
		public string? Address { get; set; }

		[MaxLength(100)]
		public string? City { get; set; }

		public string? Notes { get; set; }

		public ICollection<Project> Projects { get; set; } = new List<Project>();
	}
}

using KitchenProject.Classes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KitchenProject.Models.Entities
{
	// باقات التصميم التي تُعرض على الزبون قبل الخروج لأخذ القياسات
	// سعر الباقة = رسوم الزيارة والتصميم: تُخصم من كراسة المواصفات إذا كمّل الزبون، ولا تُرجع إذا لم يكمّل
	public class DesignPackage : BaseEntity
	{
		[Required(ErrorMessage = "اسم الباقة مطلوب")]
		[MaxLength(100)]
		[SafeName]
		public string Name { get; set; } = "";

		[MaxLength(500)]
		public string? Description { get; set; }

		[Range(0, 100000000, ErrorMessage = "سعر الباقة لا يمكن أن يكون سالباً")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal Price { get; set; }

		public int SortOrder { get; set; }

		public bool IsActive { get; set; } = true;
	}
}

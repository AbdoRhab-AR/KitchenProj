using KitchenProject.Classes;
using KitchenProject.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KitchenProject.Models.Entities
{
	public class Item :BaseEntity
	{
		[Required(ErrorMessage = "كود الصنف مطلوب")]
		[MaxLength(30)]
		public required string Code { get; set; }

		[Required(ErrorMessage = "اسم الصنف مطلوب")]
		[MaxLength(150)]
		[SafeName]
		public required string Name { get; set; } 

		public ItemType Type { get; set; } = ItemType.Raw;

		// للأصناف الجاهزة فقط
		[ValidateNever]
		public ItemGroup? Group { get; set; }
		public Guid? ItemGroupId { get; set; }

		[MaxLength(100)]
		public string? Category { get; set; }

		[MaxLength(30)]
		public string Unit { get; set; } = "قطعة";

		// آخر سعر شراء (للخام)
		[Range(0, 100000000, ErrorMessage = "السعر غير صالح")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal PurchasePrice { get; set; }

		// سعر البيع الافتراضي في عروض الأسعار (للجاهز)
		[Range(0, 100000000, ErrorMessage = "السعر غير صالح")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal SalePrice { get; set; }

		// التسعير بالمقاس: سعر البيع يغطي هذا المقاس الأساسي، وكل متر زيادة بسعر متر الزيادة
		// مثال: أساسي 2.11 م بسعر 1500، والزبون يبي 2.30 م => 1500 + (0.19 × 1800) = 1842 (0 = الصنف لا يُسعّر بالمقاس)
		[Range(0, 1000, ErrorMessage = "المقاس الأساسي غير صالح")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal BaseLength { get; set; }

		[Range(0, 100000000, ErrorMessage = "سعر متر الزيادة غير صالح")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal ExtraMeterPrice { get; set; }

		// حد إعادة الطلب: تنبيه عندما يقل الرصيد عنه
		[Range(0, 100000000, ErrorMessage = "الحد الأدنى غير صالح")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal MinQuantity { get; set; }

		public string? Notes { get; set; }

		public bool IsActive { get; set; } = true;
		public ICollection<PurchaseItem> PurchaseItems { get; set; } = new List<PurchaseItem>();
		public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
	}
}

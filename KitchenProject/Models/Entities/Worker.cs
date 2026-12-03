using KitchenProject.Classes;
using KitchenProject.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KitchenProject.Models.Entities
{
	// عامل المصنع: ياخذ أجره بالمتر على كل مشروع، والأجر يتجمع في رصيده لين تدفعله الشركة
	public class Worker : BaseEntity
	{
		[Required(ErrorMessage = "اسم العامل مطلوب")]
		[MaxLength(100)]
		[SafeName]
		public string Name { get; set; } = "";

		[MaxLength(20)]
		public string? Phone { get; set; }

		[MaxLength(250)]
		public string? Notes { get; set; }

		public bool IsActive { get; set; } = true;

		public ICollection<WorkerWage> Wages { get; set; } = new List<WorkerWage>();
		public ICollection<WorkerPayment> Payments { get; set; } = new List<WorkerPayment>();
	}

	// أجر عامل على مشروع: عدد الأمتار × سعر المتر وقت التسجيل (مستحق للعامل)
	public class WorkerWage : BaseEntity
	{
		[ValidateNever]
		public Worker Worker { get; set; } = null!;
		public Guid WorkerId { get; set; }

		[ValidateNever]
		public Project Project { get; set; } = null!;
		public Guid ProjectId { get; set; }

		[Range(0.01, 100000, ErrorMessage = "عدد الأمتار غير صالح")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal Meters { get; set; }

		[Range(0, 100000000, ErrorMessage = "سعر المتر غير صالح")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal Rate { get; set; }

		[Column(TypeName = "decimal(18,2)")]
		public decimal Amount { get; set; }

		public DateTime WageDate { get; set; } = DateTime.Today;

		[MaxLength(250)]
		public string? Notes { get; set; }

		[MaxLength(100)]
		public string? CreatedBy { get; set; }
	}

	// دفعة للعامل من رصيده المستحق
	public class WorkerPayment : BaseEntity
	{
		[ValidateNever]
		public Worker Worker { get; set; } = null!;
		public Guid WorkerId { get; set; }

		[Range(0.01, 100000000, ErrorMessage = "المبلغ يجب أن يكون أكبر من صفر")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal Amount { get; set; }

		public DateTime PaymentDate { get; set; } = DateTime.Today;

		public PaymentMethod Payment { get; set; } = PaymentMethod.Cash;

		[MaxLength(250)]
		public string? Notes { get; set; }

		[MaxLength(100)]
		public string? CreatedBy { get; set; }
	}
}

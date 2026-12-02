using KitchenProject.Classes;
using KitchenProject.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;

namespace KitchenProject.Models.Entities
{
	public class Project : BaseEntity
	{
		[MaxLength(30)]
		public required string ProjectNo { get; set; }

		[ValidateNever]
		public Customer Customer { get; set; }

		[Required(ErrorMessage = "يجب اختيار العميل")]
		[Display(Name = "العميل")]
		public Guid CustomerId { get; set; }

		[Required(ErrorMessage = "اسم المشروع مطلوب")]
		[MaxLength(150)]
		[SafeName]
		public required string ProjectName { get; set; }

		[MaxLength(100)]
		public string? KitchenType { get; set; }

		public ProjectStatus Status { get; set; }
		[ValidateNever]
		public ApplicationUser? SalesUser { get; set; }
		public string? SalesUserId { get; set; }
		[ValidateNever]
		public ApplicationUser? EngineerUser { get; set; }
		public string? EngineerUserId { get; set; }
		[ValidateNever]
		public ApplicationUser? DesignerUser { get; set; }
		public string? DesignerUserId { get; set; }

		[MaxLength(250)]
		public string? Address { get; set; }

		[Column(TypeName = "decimal(18,2)")]
		public decimal EstimatedAmount { get; set; }

		[Column(TypeName = "decimal(18,2)")]
		public decimal FinalAmount { get; set; }

		// باقة التصميم المختارة قبل المعاينة، ورسوم الزيارة (سعر الباقة افتراضياً)
		[ValidateNever]
		public DesignPackage? DesignPackage { get; set; }
		public Guid? DesignPackageId { get; set; }

		[Range(0, 100000000, ErrorMessage = "رسوم الزيارة لا يمكن أن تكون سالبة")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal VisitFee { get; set; }

		// رسوم الإلغاء المستحقة على العميل (اختيارية عند إلغاء المشروع)
		[Range(0, 100000000, ErrorMessage = "رسوم الإلغاء لا يمكن أن تكون سالبة")]
		[Column(TypeName = "decimal(18,2)")]
		public decimal CancellationFee { get; set; }

		[MaxLength(500)]
		public string? CancellationReason { get; set; }

		[DisplayFormat(DataFormatString = "{0:dd-MM-yyyy hh:mm:ss tt}")]
		public DateTime? StartDate { get; set; }
		[DisplayFormat(DataFormatString = "{0:dd-MM-yyyy hh:mm:ss tt}")]
		public DateTime? ExpectedDeliveryDate { get; set; }
		[DisplayFormat(DataFormatString = "{0:dd-MM-yyyy hh:mm:ss tt}")]
		public DateTime? DeliveredAt { get; set; }
		[DisplayFormat(DataFormatString = "{0:dd-MM-yyyy hh:mm:ss tt}")]
		public DateTime? ClosedAt { get; set; }

		public string? Notes { get; set; }


		public ICollection<SiteVisit> SiteVisits { get; set; } = new List<SiteVisit>();
		public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
		public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
		public ICollection<CustomerPayment> CustomerPayments { get; set; } = new List<CustomerPayment>();
		public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
		public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
	}
}

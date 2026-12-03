using KitchenProject.Models.Entities;
using KitchenProject.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace KitchenProject.ViewModels
{
	// إذن صرف خامات لمشروع (أو مرتجع منه) بعدة أصناف
	public class StockIssueViewModel
	{
		[Required(ErrorMessage = "يجب اختيار المشروع")]
		public Guid? ProjectId { get; set; }

		[Required(ErrorMessage = "يجب اختيار المخزن")]
		public Guid WarehouseId { get; set; }

		// Issue = صرف للمشروع، Return = مرتجع من المشروع للمخزن
		public StockTransactionType Type { get; set; } = StockTransactionType.Issue;

		public DateTime Date { get; set; } = DateTime.Today;

		public string? Notes { get; set; }

		public List<StockIssueLine> Lines { get; set; } = new();
	}

	public class StockIssueLine
	{
		public Guid ItemId { get; set; }
		public decimal Quantity { get; set; } = 1;
	}

	// تحويل خامات بين مخزنين: يُسجل كحركتين (صادر من المصدر ووارد للوجهة) برقم TRF- واحد
	public class StockTransferViewModel
	{
		[Required(ErrorMessage = "يجب اختيار المخزن المحوَّل منه")]
		public Guid FromWarehouseId { get; set; }

		[Required(ErrorMessage = "يجب اختيار المخزن المحوَّل إليه")]
		public Guid ToWarehouseId { get; set; }

		public DateTime Date { get; set; } = DateTime.Today;

		public string? Notes { get; set; }

		public List<StockIssueLine> Lines { get; set; } = new();
	}

	// سطر في شاشة أرصدة المخزن
	public class StockRow
	{
		public required Item Item { get; set; }
		public decimal Balance { get; set; }
		public decimal AverageCost { get; set; }
		public decimal Value => Balance * AverageCost;
		public bool IsLow => Item.IsActive && Item.MinQuantity > 0 && Balance <= Item.MinQuantity;
	}
}

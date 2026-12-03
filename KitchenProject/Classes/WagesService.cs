using KitchenProject.Models;
using KitchenProject.Models.Entities;
using KitchenProject.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace KitchenProject.Classes
{
	// أجور عمال المصنع بالمتر: أمتار المشروع تُحسب تلقائياً من عرض السعر المعتمد
	public class WagesService
	{
		private readonly ApplicationDbContext _db;

		public WagesService(ApplicationDbContext db) => _db = db;

		public async Task<decimal> RateAsync() =>
			await _db.SiteInfo.AsNoTracking().Select(s => (decimal?)s.WorkerMeterRate).FirstOrDefaultAsync() ?? 0;

		// أمتار البند: المقاس × الكمية للأصناف المسعّرة بالمقاس، أو الكمية لو الوحدة بالمتر الطولي
		public static decimal LineMeters(QuoteItem item) =>
			item.Length > 0
				? item.Length.Value * item.Quantity
				: IsMeterUnit(item.Unit) ? item.Quantity : 0;

		private static bool IsMeterUnit(string? unit)
		{
			var u = (unit ?? "").Trim();
			return u.Contains("متر طولي") || u == "متر" || u == "م" || u == "م.ط";
		}

		// أمتار كل مشروع من آخر عرض سعر معتمد (المشروع بدون عرض معتمد = 0 والموظف يكتبها)
		public async Task<Dictionary<Guid, decimal>> ProjectMetersAsync(IEnumerable<Guid> projectIds)
		{
			var ids = projectIds.Distinct().ToList();
			var quotes = await _db.Quotes.AsNoTracking()
				.Where(q => ids.Contains(q.ProjectId) && q.Status == DesignStatus.Approved)
				.Include(q => q.Items)
				.ToListAsync();

			return quotes
				.GroupBy(q => q.ProjectId)
				.ToDictionary(g => g.Key, g => Math.Round(g.OrderByDescending(q => q.Created).First().Items.Sum(LineMeters), 2));
		}

		// الأمتار الي تسجلت أجورها لكل مشروع
		public async Task<Dictionary<Guid, decimal>> AssignedMetersAsync(IEnumerable<Guid> projectIds)
		{
			var ids = projectIds.Distinct().ToList();
			return await _db.WorkerWages.AsNoTracking()
				.Where(w => ids.Contains(w.ProjectId))
				.GroupBy(w => w.ProjectId)
				.Select(g => new { g.Key, Meters = g.Sum(w => w.Meters) })
				.ToDictionaryAsync(x => x.Key, x => x.Meters);
		}

		public async Task<List<WorkerWage>> ProjectWagesAsync(Guid projectId) =>
			await _db.WorkerWages.AsNoTracking()
				.Include(w => w.Worker)
				.Where(w => w.ProjectId == projectId)
				.OrderBy(w => w.WageDate).ThenBy(w => w.Created)
				.ToListAsync();

		public async Task<List<Worker>> ActiveWorkersAsync() =>
			await _db.Workers.AsNoTracking().Where(w => w.IsActive).OrderBy(w => w.Name).ToListAsync();

		// رصيد كل عامل: مجموع أجوره - مجموع ما دُفع له
		public async Task<Dictionary<Guid, (decimal Wages, decimal Paid)>> BalancesAsync()
		{
			var wages = await _db.WorkerWages.AsNoTracking().GroupBy(w => w.WorkerId)
				.Select(g => new { g.Key, Total = g.Sum(w => w.Amount) }).ToDictionaryAsync(x => x.Key, x => x.Total);
			var paid = await _db.WorkerPayments.AsNoTracking().GroupBy(p => p.WorkerId)
				.Select(g => new { g.Key, Total = g.Sum(p => p.Amount) }).ToDictionaryAsync(x => x.Key, x => x.Total);

			return wages.Keys.Union(paid.Keys)
				.ToDictionary(id => id, id => (wages.GetValueOrDefault(id), paid.GetValueOrDefault(id)));
		}
	}
}

using KitchenProject.Models.Entities;

namespace KitchenProject.Classes
{
	// تقسيم بنود عرض السعر حسب القسم (مطبخ، حجرة ملابس...) بنفس ترتيب إدخالها
	public static class QuoteSections
	{
		public const string General = "بنود عامة";

		public static List<IGrouping<string, QuoteItem>> Group(IEnumerable<QuoteItem> items) =>
			items.OrderBy(i => i.Created)
				.GroupBy(i => string.IsNullOrWhiteSpace(i.Section) ? General : i.Section.Trim())
				.ToList();
	}
}

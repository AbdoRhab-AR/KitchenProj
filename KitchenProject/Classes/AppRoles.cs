using System.Security.Claims;

namespace KitchenProject.Classes
{
	// أدوار النظام والشاشات (الكونترولرات) المسموحة لكل دور
	// المبرمج والمدير يدخلون كل الشاشات، وباقي الأدوار حسب الجدول أدناه
	public static class AppRoles
	{
		public const string Prog = "Prog";
		public const string ProgRoleId = "109400b7-ee44-4b6c-bef8-0cc59de1543e"; // مبذور في ModelBuilderExtensions
		public const string Admin = "Admin";
		public const string Sales = "Sales";
		public const string Engineer = "Engineer";
		public const string Designer = "Designer";
		public const string Warehouse = "Warehouse";
		public const string Accountant = "Accountant";
		public const string Production = "Production";

		// الأدوار التي يمكن إسنادها من شاشة المستخدمين (المبرمج مخفي)
		// مهندس المعاينة هو نفسه المصمم: دور "Engineer" باقٍ للتوافق فقط ولا يُسند لمستخدمين جدد
		public static readonly string[] Assignable = { Admin, Sales, Designer, Production, Warehouse, Accountant };

		public static readonly Dictionary<string, string> Names = new()
		{
			[Prog] = "المبرمج",
			[Admin] = "المدير",
			[Sales] = "المبيعات",
			[Engineer] = "مصمم / مهندس معاينة",
			[Designer] = "مصمم / مهندس معاينة",
			[Production] = "مسؤول التنفيذ",
			[Warehouse] = "أمين المخزن",
			[Accountant] = "المحاسب"
		};

		public static string GetName(string? role) =>
			role != null && Names.TryGetValue(role, out var name) ? name : role ?? "-";

		// شاشات مفتوحة لكل مستخدم مسجل
		private static readonly string[] Common = { "Home", "Account" };

		// إجراءات الاطلاع فقط (عرض وطباعة)، يرمز لها بـ "view" في الجدول أدناه
		private static readonly string[] ViewActions =
		{
			"Index", "Details", "Print", "Receipt", "SpecSheet", "Movements", "Profit", "CostSheet",
			"Transactions", "TransactionsPrint", "Aging", "AgingPrint", "Statement", "StatementPrint"
		};

		// المشاريع والعملاء محور النظام: يطلع عليها الجميع، والتعديل للمدير والمبيعات
		private static readonly string[] EveryoneViews = { "Customers:view", "Projects:view" };

		private const string AccountantAccounting =
			"Accounting:Index|SyncNow|JournalDetails|JournalDetailsPrint|CreateJournal|EditJournal|DeleteJournal" +
			"|Accounts|CreateAccount|EditAccount|DeleteAccount|Ledger|LedgerPrint|Cheques|UpdateChequeStatus" +
			"|TrialBalance|TrialBalancePrint|IncomeStatement|IncomeStatementPrint|BalanceSheet|BalanceSheetPrint";

		// "Controller" = كل الشاشة (اطلاع وتعديل)
		// "Controller:view" = اطلاع فقط، و "Controller:view|Action" = اطلاع + إجراءات محددة
		private static readonly Dictionary<string, string[]> Screens = new()
		{
			// المصمم يحدد موعد المعاينة، والمبيعات تتصل بالزبون وتؤكده (Confirm)
			[Sales] = new[] { "Customers", "Projects", "SiteVisits:view|Confirm", "DesignPackages:view", "Quotes", "Contracts", "Payments" },
			// المصمم يقيس ويصمم ويعمل عرض السعر فقط، وطلب المواد من شغل مسؤول التنفيذ
			[Engineer] = new[] { "Projects:view|UploadPics|DeletePic", "SiteVisits", "Quotes:view", "Contracts:view", "Items:view" },
			[Designer] = new[] { "Projects:view|UploadPics|DeletePic", "SiteVisits", "DesignPackages:view", "Quotes", "Contracts:view", "Items:view" },
			// مسؤول التنفيذ يشوف المشروع وعرضه ويطلب المواد، وأمين المخزن يصرفها بعد الاعتماد
			[Production] = new[] { "Quotes:view", "Contracts:view", "Items:view", "Stock:view", "MaterialRequests:view|Create|Cancel" },
			[Warehouse] = new[] { "Items", "ItemGroups", "Stock", "Purchases", "Suppliers", "SupplierPayments", "Warehouses", "MaterialRequests:view|Create|Cancel|Issue|ToPurchase" },
			// المحاسب: كل المحاسبة ما عدا إقفال الفترات والأرصدة الافتتاحية (قرارات المدير، وتنعمل مرة وحدة)
			[Accountant] = new[] { "Payments", "SupplierPayments", "Expenses", "Workers", "Reports", AccountantAccounting, "Contracts:view", "Quotes:view", "Purchases:view", "Suppliers:view", "Items:view", "Stock:view", "MaterialRequests:view" }
		};

		public static bool IsFullAccess(ClaimsPrincipal user) => user.IsInRole(Prog) || user.IsInRole(Admin);

		// action = null يعني: هل يرى الشاشة أصلاً (لإظهار الرابط في القائمة)
		public static bool CanAccess(ClaimsPrincipal user, string controller, string? action = null)
		{
			if (user.Identity?.IsAuthenticated != true)
				return false;
			if (IsFullAccess(user) || Common.Contains(controller, StringComparer.OrdinalIgnoreCase))
				return true;

			return Screens.Where(s => user.IsInRole(s.Key))
				.SelectMany(s => s.Value)
				.Concat(EveryoneViews)
				.Any(entry => Allows(entry, controller, action));
		}

		private static bool Allows(string entry, string controller, string? action)
		{
			var parts = entry.Split(':');
			if (!parts[0].Equals(controller, StringComparison.OrdinalIgnoreCase))
				return false;
			if (parts.Length == 1 || action == null)
				return true;

			var allowed = parts[1].Split('|').SelectMany(a => a == "view" ? ViewActions : new[] { a });
			return allowed.Contains(action, StringComparer.OrdinalIgnoreCase);
		}

		// ثوابت ثابتة لبذر الأدوار في قاعدة البيانات (HasData يحتاج قيماً لا تتغير)
		public static readonly (string Id, string Name, string Stamp)[] Seed =
		{
			("2f1d6c3a-0b7e-4a51-9d0e-1a2b3c4d5e01", Admin,      "a7c1e3f5-1111-4a00-8000-000000000001"),
			("2f1d6c3a-0b7e-4a51-9d0e-1a2b3c4d5e02", Sales,      "a7c1e3f5-1111-4a00-8000-000000000002"),
			("2f1d6c3a-0b7e-4a51-9d0e-1a2b3c4d5e03", Engineer,   "a7c1e3f5-1111-4a00-8000-000000000003"),
			("2f1d6c3a-0b7e-4a51-9d0e-1a2b3c4d5e04", Designer,   "a7c1e3f5-1111-4a00-8000-000000000004"),
			("2f1d6c3a-0b7e-4a51-9d0e-1a2b3c4d5e05", Warehouse,  "a7c1e3f5-1111-4a00-8000-000000000005"),
			("2f1d6c3a-0b7e-4a51-9d0e-1a2b3c4d5e06", Accountant, "a7c1e3f5-1111-4a00-8000-000000000006"),
			("2f1d6c3a-0b7e-4a51-9d0e-1a2b3c4d5e07", Production, "a7c1e3f5-1111-4a00-8000-000000000007")
		};
	}
}

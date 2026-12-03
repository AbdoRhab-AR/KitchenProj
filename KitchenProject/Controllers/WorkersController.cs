using KitchenProject.Classes;
using KitchenProject.Models.Entities;
using KitchenProject.Models.Enums;
using KitchenProject.Models.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KitchenProject.Controllers
{
	[ViewLayout("_DashboardLayout")]

	// أجور عمال المصنع بالمتر: سعر واحد للمتر لكل العمال، والأمتار تنحسب من عرض السعر المعتمد
	// الأجر يتجمع في رصيد العامل (مستحق) لين تدفعله الشركة
	public class WorkersController : Controller
	{
		private readonly IUnitOfWork<Worker> _worker;
		private readonly IUnitOfWork<WorkerWage> _wage;
		private readonly IUnitOfWork<WorkerPayment> _payment;
		private readonly IUnitOfWork<Project> _project;
		private readonly IUnitOfWork<SiteInfo> _siteInfo;
		private readonly WagesService _wages;

		// المشاريع الي تتسجل عليها أجور (بعد التعاقد)
		private static readonly ProjectStatus[] WorkStatuses =
			{ ProjectStatus.Contracted, ProjectStatus.InProgress, ProjectStatus.Delivered, ProjectStatus.Closed };

		public WorkersController(IUnitOfWork<Worker> worker,
								 IUnitOfWork<WorkerWage> wage,
								 IUnitOfWork<WorkerPayment> payment,
								 IUnitOfWork<Project> project,
								 IUnitOfWork<SiteInfo> siteInfo,
								 WagesService wages)
		{
			_worker = worker;
			_wage = wage;
			_payment = payment;
			_project = project;
			_siteInfo = siteInfo;
			_wages = wages;
		}

		// GET: Workers
		public async Task<IActionResult> Index()
		{
			ViewBag.ActivePage = "Workers";

			var workers = await _worker.Entity.GetAll()
				.OrderByDescending(w => w.IsActive).ThenBy(w => w.Name)
				.ToListAsync();

			ViewBag.Balances = await _wages.BalancesAsync();
			ViewBag.Rate = await _wages.RateAsync();
			ViewBag.Projects = await ProjectOptionsAsync();

			ViewBag.RecentWages = await _wage.Entity.GetAll()
				.Include(w => w.Worker).Include(w => w.Project)
				.OrderByDescending(w => w.Created)
				.Take(15)
				.ToListAsync();

			return View(workers);
		}

		// GET: Workers/Statement/5  كشف حساب العامل: أجوره ودفعاته والرصيد
		public async Task<IActionResult> Statement(Guid? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var worker = await _worker.Entity.GetAll()
				.Include(w => w.Wages).ThenInclude(x => x.Project)
				.Include(w => w.Payments)
				.AsSplitQuery()
				.FirstOrDefaultAsync(w => w.Id == id);
			if (worker == null)
			{
				return NotFound();
			}

			ViewBag.ActivePage = "Workers";
			return View(worker);
		}

		// POST: Workers/SaveWorker  (إضافة عندما Id فارغ، وإلا تعديل)
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> SaveWorker(Worker model)
		{
			model.Name = (model.Name ?? "").Trim();
			model.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
			model.Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim();

			if (string.IsNullOrEmpty(model.Name) || !SearchValidator.IsSafeEntityName(model.Name))
			{
				TempData["Error"] = "اسم العامل مطلوب ويجب ألا يحتوي على رموز غير مسموح بها";
				return RedirectToAction(nameof(Index));
			}

			if (await _worker.Entity.GetAll().AnyAsync(w => w.Name == model.Name && w.Id != model.Id))
			{
				TempData["Error"] = $"يوجد عامل آخر بنفس الاسم ({model.Name})";
				return RedirectToAction(nameof(Index));
			}

			if (model.Id == Guid.Empty)
			{
				model.Id = Guid.NewGuid();
				model.Created = DateTime.UtcNow;
				model.IsActive = true;
				_worker.Entity.Insert(model);
				TempData["Success"] = $"تمت إضافة العامل ({model.Name})";
			}
			else
			{
				var worker = await _worker.Entity.GetByIdAsync(model.Id);
				if (worker == null)
				{
					return NotFound();
				}

				worker.Name = model.Name;
				worker.Phone = model.Phone;
				worker.Notes = model.Notes;
				worker.IsActive = model.IsActive;
				worker.Modified = DateTime.UtcNow;
				TempData["Success"] = $"تم حفظ بيانات العامل ({worker.Name})";
			}

			await _worker.SaveAsync();
			return RedirectToAction(nameof(Index));
		}

		// POST: Workers/DeleteWorker/5  (فقط العامل الي ما عليه حركات، وإلا يتوقف)
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteWorker(Guid id)
		{
			var worker = await _worker.Entity.GetByIdAsync(id);
			if (worker == null)
			{
				return NotFound();
			}

			if (await _wage.Entity.GetAll().AnyAsync(w => w.WorkerId == id) || await _payment.Entity.GetAll().AnyAsync(p => p.WorkerId == id))
			{
				TempData["Error"] = $"لا يمكن حذف العامل ({worker.Name}) لأن عليه أجور أو دفعات. أوقفه بدلاً من الحذف.";
				return RedirectToAction(nameof(Index));
			}

			_worker.Entity.Delete(worker);
			await _worker.SaveAsync();
			TempData["Success"] = $"تم حذف العامل ({worker.Name})";
			return RedirectToAction(nameof(Index));
		}

		// POST: Workers/SetRate  سعر المتر الواحد لكل العمال (يطبق على الأجور الجديدة فقط)
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> SetRate(decimal rate)
		{
			if (rate < 0 || rate > 100000000)
			{
				TempData["Error"] = "سعر المتر غير صالح";
				return RedirectToAction(nameof(Index));
			}

			var site = await _siteInfo.Entity.GetAll().FirstOrDefaultAsync();
			if (site == null)
			{
				TempData["Error"] = "بيانات الشركة غير موجودة، احفظ الإعدادات أولاً";
				return RedirectToAction(nameof(Index));
			}

			site.WorkerMeterRate = Math.Round(rate, 2);
			site.Modified = DateTime.UtcNow;
			_siteInfo.Entity.Update(site);
			await _siteInfo.SaveAsync();
			TempData["Success"] = $"تم حفظ أجر المتر: {site.WorkerMeterRate:N2} د.ل";
			return RedirectToAction(nameof(Index));
		}

		// POST: Workers/AddWage  تسجيل أجر عامل على مشروع (الأمتار × سعر المتر الحالي)
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> AddWage(Guid workerId, Guid projectId, decimal meters, DateTime? wageDate, string? notes, string? returnUrl)
		{
			var worker = await _worker.Entity.GetByIdAsync(workerId);
			var project = await _project.Entity.GetByIdAsync(projectId);
			var rate = await _wages.RateAsync();

			string? error = null;
			if (worker == null || !worker.IsActive) error = "اختر العامل";
			else if (project == null) error = "اختر المشروع";
			else if (project.Status == ProjectStatus.Cancelled) error = "لا يمكن تسجيل أجور على مشروع ملغى";
			else if (meters <= 0 || meters > 100000) error = "اكتب عدد الأمتار";
			else if (rate <= 0) error = "حدد أجر المتر أولاً من صفحة أجور العمال";

			if (error != null)
			{
				TempData["Error"] = error;
				return BackTo(returnUrl);
			}

			meters = Math.Round(meters, 2);
			var wage = new WorkerWage
			{
				Id = Guid.NewGuid(),
				Created = DateTime.UtcNow,
				WorkerId = workerId,
				ProjectId = projectId,
				Meters = meters,
				Rate = rate,
				Amount = Math.Round(meters * rate, 2),
				WageDate = (wageDate ?? DateTime.Today).Date,
				Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()[..Math.Min(notes.Trim().Length, 250)],
				CreatedBy = User.Identity?.Name
			};
			_wage.Entity.Insert(wage);
			await _wage.SaveAsync();

			TempData["Success"] = $"تم تسجيل أجر {worker!.Name}: {meters:0.##} م × {rate:N2} = {wage.Amount:N2} د.ل على مشروع {project!.ProjectNo}";
			return BackTo(returnUrl);
		}

		// POST: Workers/DeleteWage/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteWage(Guid id, string? returnUrl)
		{
			var wage = await _wage.Entity.GetByIdAsync(id);
			if (wage == null)
			{
				TempData["Error"] = "تعذر العثور على الأجر";
			}
			else if ((await _wages.BalancesAsync()).GetValueOrDefault(wage.WorkerId) is var b && b.Wages - wage.Amount < b.Paid)
			{
				TempData["Error"] = "لا يمكن حذف الأجر: العامل استلم دفعات أكثر من أجوره بعد الحذف. احذف الدفعة الزايدة أولاً.";
			}
			else
			{
				_wage.Entity.Delete(wage);
				await _wage.SaveAsync();
				TempData["Success"] = $"تم حذف الأجر ({wage.Amount:N2} د.ل)";
			}
			return BackTo(returnUrl);
		}

		// POST: Workers/Pay  دفعة للعامل من رصيده
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Pay(Guid workerId, decimal amount, PaymentMethod payment, DateTime? paymentDate, string? notes, string? returnUrl)
		{
			var worker = await _worker.Entity.GetByIdAsync(workerId);
			if (worker == null)
			{
				TempData["Error"] = "اختر العامل";
				return BackTo(returnUrl);
			}

			var (wages, paid) = (await _wages.BalancesAsync()).GetValueOrDefault(workerId);
			var balance = wages - paid;
			amount = Math.Round(amount, 2);

			if (amount <= 0)
			{
				TempData["Error"] = "اكتب مبلغ الدفعة";
				return BackTo(returnUrl);
			}
			if (amount > balance)
			{
				TempData["Error"] = $"المبلغ ({amount:N2}) أكبر من المستحق للعامل {worker.Name} ({balance:N2})";
				return BackTo(returnUrl);
			}

			_payment.Entity.Insert(new WorkerPayment
			{
				Id = Guid.NewGuid(),
				Created = DateTime.UtcNow,
				WorkerId = workerId,
				Amount = amount,
				Payment = Enum.IsDefined(payment) ? payment : PaymentMethod.Cash,
				PaymentDate = (paymentDate ?? DateTime.Today).Date,
				Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()[..Math.Min(notes.Trim().Length, 250)],
				CreatedBy = User.Identity?.Name
			});
			await _payment.SaveAsync();

			TempData["Success"] = $"تم دفع {amount:N2} د.ل للعامل {worker.Name}، والباقي له {balance - amount:N2} د.ل";
			return BackTo(returnUrl);
		}

		// POST: Workers/DeletePayment/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeletePayment(Guid id, string? returnUrl)
		{
			var payment = await _payment.Entity.GetByIdAsync(id);
			if (payment == null)
			{
				TempData["Error"] = "تعذر العثور على الدفعة";
			}
			else
			{
				_payment.Entity.Delete(payment);
				await _payment.SaveAsync();
				TempData["Success"] = $"تم حذف الدفعة ({payment.Amount:N2} د.ل)";
			}
			return BackTo(returnUrl);
		}

		//---------------------------------------------------------------------

		private IActionResult BackTo(string? returnUrl) =>
			!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
				? Redirect(returnUrl)
				: RedirectToAction(nameof(Index));

		// المشاريع بعد التعاقد مع أمتارها من عرض السعر المعتمد والأمتار الي تسجلت أجورها
		private async Task<List<WageProjectOption>> ProjectOptionsAsync()
		{
			var projects = await _project.Entity.GetWhere(p => WorkStatuses.Contains(p.Status))
				.OrderByDescending(p => p.Created)
				.Select(p => new WageProjectOption { Id = p.Id, Label = p.ProjectNo + " - " + p.ProjectName + " (" + p.Customer.Name + ")" })
				.ToListAsync();

			var ids = projects.Select(p => p.Id).ToList();
			var meters = await _wages.ProjectMetersAsync(ids);
			var assigned = await _wages.AssignedMetersAsync(ids);
			foreach (var p in projects)
			{
				p.Meters = meters.GetValueOrDefault(p.Id);
				p.Assigned = assigned.GetValueOrDefault(p.Id);
			}
			return projects;
		}
	}

	// نافذة تسجيل الأجر: تُستخدم في صفحة العمال وصفحة المشروع (مع تثبيت المشروع)
	public class WageModalModel
	{
		public List<Worker> Workers { get; set; } = new();
		public List<WageProjectOption> Projects { get; set; } = new();
		public decimal Rate { get; set; }
		public Guid? FixedProjectId { get; set; }
		public string? ReturnUrl { get; set; }
	}

	public class WageProjectOption
	{
		public Guid Id { get; set; }
		public string Label { get; set; } = "";
		public decimal Meters { get; set; }
		public decimal Assigned { get; set; }
		public decimal Remaining => Math.Max(0, Meters - Assigned);
	}
}

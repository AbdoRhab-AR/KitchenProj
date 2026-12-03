using System.Security.Claims;
using KitchenProject.Classes;
using KitchenProject.Models.Entities;
using KitchenProject.Models.Enums;
using KitchenProject.Models.Interfaces;
using KitchenProject.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KitchenProject.Controllers
{
	[ViewLayout("_DashboardLayout")]
	//[Authorize(Policy = "ProgOrAdminOrEmployeePolicy")]

	public class ProjectsController : Controller
	{
		private readonly IUnitOfWork<Project> _project;
		private readonly IUnitOfWork<Customer> _customer;
		private readonly IUnitOfWork<Purchase> _purchase;
		private readonly IUnitOfWork<MaterialRequest> _materialRequest;
		private readonly IUnitOfWork<StockTransaction> _tx;
		private readonly IUnitOfWork<Expense> _expense;
		private readonly IUnitOfWork<DesignPackage> _package;
		private readonly LookupService _lookup;
		private readonly IWebHostEnvironment _env;
		private readonly WagesService _wages;

		public ProjectsController(IUnitOfWork<Project> project,
								  IUnitOfWork<Customer> customer,
								  IUnitOfWork<Purchase> purchase,
								  IUnitOfWork<MaterialRequest> materialRequest,
								  IUnitOfWork<StockTransaction> tx,
								  IUnitOfWork<Expense> expense,
								  IUnitOfWork<DesignPackage> package,
								  LookupService lookup,
								  IWebHostEnvironment env,
								  WagesService wages)
		{
			_wages = wages;
			_project = project;
			_customer = customer;
			_purchase = purchase;
			_materialRequest = materialRequest;
			_tx = tx;
			_expense = expense;
			_package = package;
			_lookup = lookup;
			_env = env;
		}

		// GET: Projects
		public async Task<IActionResult> Index(string? searchString, ProjectStatus? status, int page = 1)
		{
			ViewBag.ActivePage = "Projects";
			ViewBag.SearchString = searchString;
			ViewBag.Status = status;

			var query = _project.Entity.Include(p => p.Customer);

			if (!string.IsNullOrWhiteSpace(searchString))
			{
				if (!SearchValidator.TryValidateNameSearch(searchString, out var validName, out var searchError))
				{
					TempData["Error"] = searchError;
					ViewBag.SearchError = searchError;
					query = query.Where(_ => false);
				}
				else
				{
					query = query.Where(p => p.ProjectNo.Contains(validName) || p.Customer.Phone.Contains(validName)
										  || p.ProjectName.Contains(validName)
										  || p.Customer.Name.Contains(validName));
				}
			}

			if (status.HasValue)
			{
				query = query.Where(p => p.Status == status.Value);
			}

			var totalCount = await query.CountAsync();
			int pageSize = await _lookup.PageSizeAsync();
			var projects = await query.OrderByDescending(p => p.Created)
									  .Skip((page - 1) * pageSize)
									  .Take(pageSize)
									  .ToListAsync();

			ViewBag.CurrentPage = page;
			ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
			ViewBag.TotalCount = totalCount;

			// Metrics for Dashboard header cards
			var all = _project.Entity.GetAll();
			ViewBag.TotalProjectsCount = await all.CountAsync();
			ViewBag.ActiveProjectsCount = await all.CountAsync(p => p.Status != ProjectStatus.Delivered
																&& p.Status != ProjectStatus.Closed
																&& p.Status != ProjectStatus.Cancelled);
			ViewBag.InProgressCount = await all.CountAsync(p => p.Status == ProjectStatus.InProgress);
			ViewBag.DeliveredCount = await all.CountAsync(p => p.Status == ProjectStatus.Delivered
														   || p.Status == ProjectStatus.Closed);
			ViewBag.CancelledCount = await all.CountAsync(p => p.Status == ProjectStatus.Cancelled);

			ViewBag.StatusList = LookupService.EnumList(status);

			return View(projects);
		}

		// GET: Projects/Details/5
		public async Task<IActionResult> Details(Guid? id)
		{
			ViewBag.ActivePage = "Projects";

			if (id == null)
			{
				return NotFound();
			}

			var project = await _project.Entity.Include(p => p.Customer,
														p => p.SalesUser!,
														p => p.EngineerUser!,
														p => p.DesignerUser!,
														p => p.DesignPackage!,
														p => p.SiteVisits,
														p => p.Quotes,
														p => p.Contracts,
														p => p.CustomerPayments,
														p => p.Expenses)
				.AsSplitQuery()
				.FirstOrDefaultAsync(p => p.Id == id);

			if (project == null)
			{
				return NotFound();
			}

			// المواد المصروفة للمشروع (صرف - مرتجع) ومشترياته المباشرة
			ViewBag.Materials = await _tx.Entity.Include(t => t.Items)
				.Where(t => t.ProjectId == project.Id)
				.OrderByDescending(t => t.TransactionDate).ThenByDescending(t => t.Created)
				.ToListAsync();

			ViewBag.Purchases = await _purchase.Entity.Include(p => p.Suppliers)
				.Where(p => p.ProjectId == project.Id && p.Status != PurchaseStatuses.Cancelled)
				.OrderByDescending(p => p.PurchaseDate)
				.ToListAsync();

			// طلبات التوريد (المواد) الخاصة بالمشروع
			// (المهندس والمصمم يرون طلباتهم فقط، كما في شاشة الطلبات)
			var seesAllRequests = AppRoles.CanAccess(User, "MaterialRequests", "Issue") || User.IsInRole(AppRoles.Accountant);
			var me = User.FindFirstValue(ClaimTypes.NameIdentifier);
			ViewBag.MaterialRequests = AppRoles.CanAccess(User, "MaterialRequests")
				? await _materialRequest.Entity.Include(r => r.Items)
					.Where(r => r.ProjectId == project.Id && (seesAllRequests || r.RequestedById == me))
					.OrderByDescending(r => r.Created)
					.ToListAsync()
				: new List<MaterialRequest>();

			ViewBag.ProjectPics = CollectProjectPics(project);

			// أجور عمال المصنع بالمتر (تدخل في مصروفات المشروع)، والأمتار من عرض السعر المعتمد
			var wages = await _wages.ProjectWagesAsync(project.Id);
			ViewBag.Wages = wages;
			if (AppRoles.CanAccess(User, "Workers", "AddWage") && project.Status != ProjectStatus.Cancelled)
			{
				var meters = (await _wages.ProjectMetersAsync(new[] { project.Id })).GetValueOrDefault(project.Id);
				ViewBag.WageModal = new WageModalModel
				{
					Workers = await _wages.ActiveWorkersAsync(),
					Rate = await _wages.RateAsync(),
					FixedProjectId = project.Id,
					ReturnUrl = Url.Action(nameof(Details), new { id = project.Id }),
					Projects = new()
					{
						new WageProjectOption
						{
							Id = project.Id,
							Label = $"{project.ProjectNo} - {project.ProjectName}",
							Meters = meters,
							Assigned = wages.Sum(w => w.Meters)
						}
					}
				};
			}

			return View(project);
		}

		// GET: Projects/SpecSheet/5
		// ورقة المواصفات التي يوقعها المصمم والعميل (المقاسات + المواصفات المتفق عليها)
		public async Task<IActionResult> SpecSheet(Guid? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var project = await _project.Entity.Include(p => p.Customer,
														p => p.DesignerUser!,
														p => p.EngineerUser!,
														p => p.SiteVisits,
														p => p.Quotes,
														p => p.Contracts)
				.AsSplitQuery()
				.FirstOrDefaultAsync(p => p.Id == id);

			if (project == null)
			{
				return NotFound();
			}

			// المعاينة المعتمدة أولاً، ثم الأحدث غير الملغاة
			ViewBag.Visit = project.SiteVisits
				.Where(v => v.Status != SiteVisitStatus.Cancelled)
				.OrderByDescending(v => v.Status == SiteVisitStatus.Approved)
				.ThenByDescending(v => v.VisitDate)
				.FirstOrDefault();

			ViewBag.Specifications = project.Contracts
				.Where(c => c.Status != ContractStatuses.Cancelled && !string.IsNullOrWhiteSpace(c.Specifications))
				.OrderByDescending(c => c.Created)
				.Select(c => c.Specifications)
				.FirstOrDefault();

			ViewBag.ProjectPics = CollectProjectPics(project);

			return View(project);
		}

		// POST: Projects/UploadPics
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> UploadPics(Guid id, List<IFormFile>? files)
		{
			var exists = await _project.Entity.GetAll().AnyAsync(p => p.Id == id);
			if (!exists)
			{
				return NotFound();
			}

			var (urls, error) = await FileUploads.SavePicsAsync(files, _env, "project", id);
			if (error != null)
			{
				TempData["Error"] = error;
			}
			else if (urls.Count == 0)
			{
				TempData["Error"] = "اختر صورة واحدة أو أكثر للرفع";
			}
			else
			{
				TempData["Success"] = $"تم رفع {urls.Count} صورة/مخطط وحفظها في مجلد المشروع (wwwroot/pic) بنجاح";
			}

			return RedirectToAction(nameof(Details), new { id });
		}

		// POST: Projects/DeletePic
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult DeletePic(Guid id, string url)
		{
			FileUploads.DeletePic(url, _env);
			TempData["Success"] = "تم حذف الصورة / المخطط من مجلد المشروع بنجاح";
			return RedirectToAction(nameof(Details), new { id });
		}

		// GET: Projects/Create?customerId=5
		public async Task<IActionResult> Create(Guid? customerId)
		{
			ViewBag.ActivePage = "Projects";

			var model = new Project
			{
				ProjectNo = await GenerateProjectNoAsync(),
				ProjectName = "",
				Status = ProjectStatus.New,
				CustomerId = customerId ?? Guid.Empty
			};

			if (customerId.HasValue)
			{
				var customer = await _customer.Entity.GetByIdAsync(customerId.Value);
				if (customer != null)
				{
					model.Address = customer.Address;
				}
			}

			// اختيار فريق العمل تلقائياً (يمكن تغييره قبل الحفظ):
			// موظف المبيعات = المستخدم الحالي إن كان من المبيعات، وإلا الأقل انشغالاً
			// المصمم (وهو نفسه مهندس المعاينة) = الأقل انشغالاً
			var me = User.FindFirstValue(ClaimTypes.NameIdentifier);
			model.SalesUserId = User.IsInRole(AppRoles.Sales) && await _lookup.IsEligibleUserAsync(me, AppRoles.Sales)
				? me
				: await _lookup.LeastBusyUserAsync(p => p.SalesUserId, AppRoles.Sales);
			model.DesignerUserId = await _lookup.LeastBusyUserAsync(p => p.DesignerUserId, AppRoles.Designer, AppRoles.Engineer);
			model.EngineerUserId = model.DesignerUserId;
			ViewBag.AutoAssigned = true;

			await FillSelectListsAsync(model);
			return View(model);
		}

		// POST: Projects/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Project project)
		{
			ViewBag.ActivePage = "Projects";

			if (project.CustomerId == Guid.Empty)
			{
				ModelState.AddModelError(nameof(Project.CustomerId), "يجب اختيار العميل");
			}

			await ValidateTeamMembersAsync(project);
			await ApplyDesignPackageAsync(project);
			await FillDefaultNameAsync(project);

			// المرحلة والقيم والتواريخ يحسبها النظام من المعاينة والعرض والعقد وصرف المواد
			project.Status = ProjectStatus.New;
			project.EstimatedAmount = 0;
			project.FinalAmount = 0;
			project.StartDate = null;

			if (await _project.Entity.GetAll().AnyAsync(p => p.ProjectNo == project.ProjectNo))
			{
				// رقم آخر حجزه مستخدم ثاني أثناء تعبئة النموذج
				project.ProjectNo = await GenerateProjectNoAsync();
			}

			if (ModelState.IsValid)
			{
				project.Id = Guid.NewGuid();
				project.Created = DateTime.UtcNow;
				ApplyStatusDates(project);

				_project.Entity.Insert(project);
				await _project.SaveAsync();

				TempData["Success"] = $"تم إنشاء المشروع \"{project.ProjectName}\" بنجاح برقم {project.ProjectNo}";
				return RedirectToAction(nameof(Details), new { id = project.Id });
			}

			await FillSelectListsAsync(project);
			return View(project);
		}

		// GET: Projects/Edit/5
		public async Task<IActionResult> Edit(Guid? id)
		{
			ViewBag.ActivePage = "Projects";

			if (id == null)
			{
				return NotFound();
			}

			var project = await _project.Entity.GetByIdAsync(id.Value);
			if (project == null)
			{
				return NotFound();
			}

			await FillSelectListsAsync(project, includeCurrentTeamSelection: true);
			return View(project);
		}

		// POST: Projects/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(Guid id, Project project)
		{
			ViewBag.ActivePage = "Projects";

			if (id != project.Id)
			{
				return NotFound();
			}

			var existing = await _project.Entity.GetWhere(p => p.Id == id)
				.Select(p => new
				{
					p.Created, p.SalesUserId, p.EngineerUserId, p.DesignerUserId, p.Status, p.CancellationFee, p.CancellationReason,
					p.EstimatedAmount, p.FinalAmount, p.StartDate, p.DeliveredAt, p.ClosedAt
				})
				.FirstOrDefaultAsync();
			if (existing == null)
			{
				return NotFound();
			}

			if (project.CustomerId == Guid.Empty)
			{
				ModelState.AddModelError(nameof(Project.CustomerId), "يجب اختيار العميل");
			}

			await ValidateTeamMembersAsync(project, existing.SalesUserId, existing.DesignerUserId);
			await ApplyDesignPackageAsync(project);
			await FillDefaultNameAsync(project);

			// تواريخ التسليم والإغلاق لا تظهر في النموذج، فتبقى كما هي
			project.DeliveredAt = existing.DeliveredAt;
			project.ClosedAt = existing.ClosedAt;

			// المرحلة والقيم وتاريخ البدء يعدلها المدير فقط، والباقي تبقى كما حسبها النظام
			if (!AppRoles.IsFullAccess(User))
			{
				project.Status = existing.Status;
				project.EstimatedAmount = existing.EstimatedAmount;
				project.FinalAmount = existing.FinalAmount;
				project.StartDate = existing.StartDate;
				foreach (var key in new[] { nameof(Project.Status), nameof(Project.EstimatedAmount), nameof(Project.FinalAmount), nameof(Project.StartDate) })
					ModelState.Remove(key);
			}

			if (ModelState.IsValid)
			{
				try
				{
					project.Created = existing.Created;
					project.Modified = DateTime.UtcNow;
					// الحفاظ على رسوم وسبب الإلغاء إذا لم يكن المشروع ملغى عند فتح النموذج
					if (existing.Status != ProjectStatus.Cancelled)
					{
						project.CancellationFee = existing.CancellationFee;
						project.CancellationReason = string.IsNullOrWhiteSpace(project.CancellationReason)
							? existing.CancellationReason
							: project.CancellationReason.Trim();
					}
					else
					{
						project.CancellationReason = string.IsNullOrWhiteSpace(project.CancellationReason)
							? null
							: project.CancellationReason.Trim();
					}
					ApplyStatusDates(project);

					_project.Entity.Update(project);
					await _project.SaveAsync();

					TempData["Success"] = $"تم تحديث بيانات المشروع \"{project.ProjectName}\" بنجاح";
				}
				catch (DbUpdateConcurrencyException)
				{
					var exists = await _project.Entity.GetAll().AnyAsync(p => p.Id == project.Id);
					if (!exists)
					{
						return NotFound();
					}
					else
					{
						throw;
					}
				}
				return RedirectToAction(nameof(Details), new { id = project.Id });
			}

			await FillSelectListsAsync(project, includeCurrentTeamSelection: true);
			return View(project);
		}

		// POST: Projects/Delete/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(Guid id)
		{
			var project = await _project.Entity.GetByIdAsync(id);
			if (project == null)
			{
				TempData["Error"] = "تعذر العثور على المشروع المراد حذفه";
				return RedirectToAction(nameof(Index));
			}

			// العقود والدفعات والمخزون مربوطة بـ Restrict، فلا نحذف مشروعاً عليه حركات مالية أو مخزنية
			var hasLinkedRecords = await _project.Entity.GetAll()
				.Where(p => p.Id == id)
				.AnyAsync(p => p.Contracts.Any() || p.CustomerPayments.Any()
							|| p.StockTransactions.Any() || p.Expenses.Any() || p.Quotes.Any());
			hasLinkedRecords = hasLinkedRecords || await _purchase.Entity.GetAll().AnyAsync(p => p.ProjectId == id);
			hasLinkedRecords = hasLinkedRecords || await _materialRequest.Entity.GetAll().AnyAsync(r => r.ProjectId == id);

			if (hasLinkedRecords)
			{
				TempData["Error"] = $"لا يمكن حذف المشروع \"{project.ProjectName}\" لوجود عقود أو دفعات أو عروض أسعار أو حركات مخزنية مرتبطة به. يمكنك تغيير حالته إلى (ملغى) بدلاً من الحذف.";
				return RedirectToAction(nameof(Details), new { id });
			}

			var visitIds = await _project.Entity.GetWhere(p => p.Id == id)
				.SelectMany(p => p.SiteVisits.Select(v => v.Id))
				.ToListAsync();

			_project.Entity.Delete(project);
			await _project.SaveAsync();
			FileUploads.DeleteAllPics(_env, "project", id);
			foreach (var vid in visitIds)
			{
				FileUploads.DeleteAllPics(_env, "visit", vid);
			}
			TempData["Success"] = $"تم حذف المشروع \"{project.ProjectName}\" بنجاح";

			return RedirectToAction(nameof(Index));
		}

		// POST: Projects/Advance  زر واحد في صفحة المشروع: تم التسليم ← إغلاق المشروع
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Advance(Guid id, ProjectStatus to)
		{
			var project = await _project.Entity.GetByIdAsync(id);
			if (project == null)
				return NotFound();

			var allowed = to switch
			{
				ProjectStatus.Delivered => project.Status is ProjectStatus.Contracted or ProjectStatus.InProgress,
				ProjectStatus.Closed => project.Status == ProjectStatus.Delivered,
				_ => false
			};
			if (!allowed)
			{
				TempData["Error"] = "لا يمكن نقل المشروع لهذه المرحلة الآن";
				return RedirectToAction(nameof(Details), new { id });
			}

			project.Status = to;
			project.Modified = DateTime.UtcNow;
			ApplyStatusDates(project);
			await _project.SaveAsync();

			TempData["Success"] = to == ProjectStatus.Delivered ? "تم تسجيل تسليم المشروع" : "تم إغلاق المشروع";
			return RedirectToAction(nameof(Details), new { id });
		}

		// POST: Projects/Cancel
		// إلغاء المشروع مع إمكانية تسجيل أتعاب المهندس والمصمم كمصروفات و/أو رسوم إلغاء على العميل
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Cancel(CancelProjectViewModel model)
		{
			var project = await _project.Entity.GetByIdAsync(model.ProjectId);
			if (project == null)
			{
				TempData["Error"] = "تعذر العثور على المشروع";
				return RedirectToAction(nameof(Index));
			}

			if (project.Status == ProjectStatus.Cancelled)
			{
				TempData["Error"] = $"المشروع \"{project.ProjectName}\" ملغى بالفعل";
				return RedirectToAction(nameof(Details), new { id = project.Id });
			}

			if (!ModelState.IsValid)
			{
				TempData["Error"] = "تأكد من صحة القيم المدخلة (لا يمكن أن تكون الأتعاب سالبة)";
				return RedirectToAction(nameof(Details), new { id = project.Id });
			}

			var teamNames = await _project.Entity.GetWhere(p => p.Id == project.Id)
				.Select(p => new
				{
					EngineerName = p.EngineerUser != null ? p.EngineerUser.UserName : null,
					DesignerName = p.DesignerUser != null ? p.DesignerUser.UserName : null
				})
				.FirstOrDefaultAsync();

			var reason = string.IsNullOrWhiteSpace(model.CancellationReason) ? null : model.CancellationReason.Trim();
			var customerFee = model.CustomerCancellationFee ?? 0m;

			// رسوم الزيارة المدفوعة لا تُرجع إذا لم يكمّل الزبون، فتبقى ضمن رسوم الإلغاء على الأقل
			var visitFeePaid = await VisitFeePaidAsync(project.Id);
			var keptVisitFee = visitFeePaid > 0 && visitFeePaid >= customerFee;
			customerFee = Math.Max(customerFee, visitFeePaid);

			project.Status = ProjectStatus.Cancelled;
			project.CancellationFee = customerFee;
			project.CancellationReason = reason;
			project.Modified = DateTime.UtcNow;

			var feeParts = new List<string>();
			// المصمم هو نفسه مهندس المعاينة، فالأتعاب خانة واحدة
			var teamFees = new (decimal Amount, string ExpenseType, string RoleLabel, string? UserName)[]
			{
				((model.DesignerFee ?? 0m) + (model.EngineerFee ?? 0m), "أتعاب تصميم ومعاينة", "أتعاب المصمم / مهندس المعاينة", teamNames?.DesignerName ?? teamNames?.EngineerName)
			};

			foreach (var fee in teamFees)
			{
				if (fee.Amount <= 0)
				{
					continue;
				}

				var who = string.IsNullOrWhiteSpace(fee.UserName) ? "" : $" ({fee.UserName})";
				_expense.Entity.Insert(new Expense
				{
					Id = Guid.NewGuid(),
					ProjectId = project.Id,
					ExpenseType = fee.ExpenseType,
					Amount = fee.Amount,
					ExpenseDate = DateTime.Today,
					Payment = model.PaymentMethod,
					Description = $"{fee.RoleLabel}{who} - عند إلغاء المشروع",
					Notes = reason,
					Created = DateTime.UtcNow
				});
				feeParts.Add($"{fee.ExpenseType}: {fee.Amount:N2}");
			}

			if (customerFee > 0)
			{
				feeParts.Add(keptVisitFee
					? $"رسوم الزيارة المدفوعة ({visitFeePaid:N2}) لا تُرجع وسُجلت كرسوم إلغاء"
					: $"رسوم على العميل: {customerFee:N2}");
			}

			await _project.SaveAsync();

			TempData["Success"] = feeParts.Count > 0
				? $"تم إلغاء المشروع \"{project.ProjectName}\" وتسجيل الأتعاب ({string.Join("، ", feeParts)})"
				: $"تم إلغاء المشروع \"{project.ProjectName}\" بدون أتعاب";

			return RedirectToAction(nameof(Details), new { id = project.Id });
		}

		//---------------------------------------------------------------------

		private List<(string Url, string Label)> CollectProjectPics(Project project)
		{
			var list = new List<(string Url, string Label)>();
			foreach (var u in FileUploads.GetPics(_env, "project", project.Id))
			{
				list.Add((u, "تصميم / مخطط المشروع"));
			}
			foreach (var v in project.SiteVisits.OrderByDescending(x => x.VisitDate))
			{
				foreach (var u in FileUploads.GetPics(_env, "visit", v.Id))
				{
					list.Add((u, $"معاينة {v.VisitDate:yyyy/MM/dd}"));
				}
			}
			foreach (var q in project.Quotes.OrderByDescending(x => x.Created))
			{
				foreach (var u in FileUploads.GetPics(_env, "quote", q.Id))
				{
					list.Add((u, $"تصميم عرض {q.QuoteNo}"));
				}
			}
			return list;
		}

		// صافي رسوم الزيارة المحصّلة على المشروع (بدون الصكوك الراجعة)
		private Task<decimal> VisitFeePaidAsync(Guid projectId) =>
			_project.Entity.GetWhere(p => p.Id == projectId)
				.SelectMany(p => p.CustomerPayments)
				.Where(x => x.IsVisitFee && !(x.Payment == PaymentMethod.Chek && x.ChequeStatus == ChequeStatus.Bounced))
				.SumAsync(x => x.IsRefund ? -x.Amount : x.Amount);

		private Task<string> GenerateProjectNoAsync() =>
			DocumentNumbers.NextAsync(_project.Entity.GetAll().Select(p => p.ProjectNo), "PRJ-");

		// اسم المشروع اختياري: لو تُرك فارغاً يصبح "نوع المطبخ / مطبخ - اسم العميل"
		private async Task FillDefaultNameAsync(Project project)
		{
			if (!string.IsNullOrWhiteSpace(project.ProjectName) || project.CustomerId == Guid.Empty)
				return;

			var customerName = await _customer.Entity.GetWhere(c => c.Id == project.CustomerId)
				.Select(c => c.Name).FirstOrDefaultAsync();
			if (customerName == null)
				return;

			var kind = string.IsNullOrWhiteSpace(project.KitchenType) ? "مطبخ" : "مطبخ " + project.KitchenType.Trim();
			var name = $"{kind} - {customerName}";
			project.ProjectName = name.Length > 150 ? name[..150] : name;
			ModelState.Remove(nameof(Project.ProjectName));
		}

		private static void ApplyStatusDates(Project project)
		{
			if (project.Status == ProjectStatus.InProgress && project.StartDate == null)
				project.StartDate = DateTime.UtcNow;

			if (project.Status == ProjectStatus.Delivered && project.DeliveredAt == null)
				project.DeliveredAt = DateTime.UtcNow;

			if (project.Status == ProjectStatus.Closed && project.ClosedAt == null)
				project.ClosedAt = DateTime.UtcNow;
		}

		private async Task ValidateTeamMembersAsync(Project project,
			string? existingSalesUserId = null,
			string? existingDesignerUserId = null)
		{
			project.SalesUserId = string.IsNullOrWhiteSpace(project.SalesUserId) ? null : project.SalesUserId;
			project.DesignerUserId = string.IsNullOrWhiteSpace(project.DesignerUserId) ? null : project.DesignerUserId;
			// مهندس المعاينة هو نفسه المصمم
			project.EngineerUserId = project.DesignerUserId;

			if (project.SalesUserId != null && project.SalesUserId != existingSalesUserId
				&& !await _lookup.IsEligibleUserAsync(project.SalesUserId, AppRoles.Sales))
			{
				ModelState.AddModelError(nameof(Project.SalesUserId), "المستخدم المختار في خانة المبيعات غير فعال أو لا يملك صلاحية المبيعات");
			}

			if (project.DesignerUserId != null && project.DesignerUserId != existingDesignerUserId
				&& !await _lookup.IsEligibleUserAsync(project.DesignerUserId, AppRoles.Designer, AppRoles.Engineer))
			{
				ModelState.AddModelError(nameof(Project.DesignerUserId), "المستخدم المختار في خانة المصمم / مهندس المعاينة غير فعال أو لا يملك هذه الصلاحية");
			}
		}

		// الباقة المختارة: رسوم الزيارة تساوي سعر الباقة إذا لم تُكتب قيمة أخرى
		private async Task ApplyDesignPackageAsync(Project project)
		{
			if (project.DesignPackageId == null || project.DesignPackageId == Guid.Empty)
			{
				project.DesignPackageId = null;
				return;
			}

			var package = await _package.Entity.GetByIdAsync(project.DesignPackageId.Value);
			if (package == null)
			{
				ModelState.AddModelError(nameof(Project.DesignPackageId), "الباقة المختارة غير موجودة");
				return;
			}

			if (project.VisitFee <= 0)
			{
				project.VisitFee = package.Price;
			}
		}

		private async Task FillSelectListsAsync(Project project, bool includeCurrentTeamSelection = false)
		{
			var customers = await _customer.Entity.GetAll()
				.OrderBy(c => c.Name)
				.Select(c => new { c.Id, c.Name, c.Address, Text = c.Name + " (" + c.CustomerNo + ")" })
				.ToListAsync();
			ViewBag.Customers = new SelectList(customers, "Id", "Text", project.CustomerId);
			ViewBag.CustomerAddresses = customers.ToDictionary(c => c.Id.ToString(), c => c.Address ?? "");

			ViewBag.SalesUsers = await _lookup.UsersAsync(
				project.SalesUserId,
				includeCurrentTeamSelection && ModelState.GetFieldValidationState(nameof(Project.SalesUserId)) != ModelValidationState.Invalid,
				AppRoles.Sales);
			ViewBag.DesignerUsers = await _lookup.UsersAsync(
				project.DesignerUserId,
				includeCurrentTeamSelection && ModelState.GetFieldValidationState(nameof(Project.DesignerUserId)) != ModelValidationState.Invalid,
				AppRoles.Designer, AppRoles.Engineer);

			var packages = await _package.Entity.GetWhere(p => p.IsActive || p.Id == project.DesignPackageId)
				.OrderBy(p => p.SortOrder).ThenBy(p => p.Name)
				.Select(p => new { p.Id, p.Name, p.Price, p.Description })
				.ToListAsync();
			ViewBag.DesignPackages = new SelectList(packages.Select(p => new { p.Id, Text = $"{p.Name} — {p.Price:N2}" }), "Id", "Text", project.DesignPackageId);
			ViewBag.DesignPackagePrices = packages.ToDictionary(p => p.Id.ToString(), p => p.Price);
			ViewBag.DesignPackageDescriptions = packages.ToDictionary(p => p.Id.ToString(), p => p.Description ?? "");
			ViewBag.StatusList = LookupService.EnumList<ProjectStatus>(project.Status);
		}
	}
}

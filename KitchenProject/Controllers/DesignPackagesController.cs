using KitchenProject.Classes;
using KitchenProject.Models.Entities;
using KitchenProject.Models.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KitchenProject.Controllers
{
	[ViewLayout("_DashboardLayout")]

	// باقات التصميم التي تعرضها المبيعات على الزبون قبل الخروج لأخذ القياسات
	// سعر الباقة = رسوم الزيارة والتصميم (تُخصم من كراسة المواصفات إذا كمّل الزبون، ولا تُرجع إذا لم يكمّل)
	public class DesignPackagesController : Controller
	{
		private readonly IUnitOfWork<DesignPackage> _package;
		private readonly IUnitOfWork<Project> _project;

		public DesignPackagesController(IUnitOfWork<DesignPackage> package, IUnitOfWork<Project> project)
		{
			_package = package;
			_project = project;
		}

		// GET: DesignPackages
		public async Task<IActionResult> Index()
		{
			ViewBag.ActivePage = "DesignPackages";

			var packages = await _package.Entity.GetAll()
				.OrderBy(p => p.SortOrder).ThenBy(p => p.Name)
				.ToListAsync();

			ViewBag.ProjectCounts = await _project.Entity.GetWhere(p => p.DesignPackageId != null)
				.GroupBy(p => p.DesignPackageId!.Value)
				.Select(g => new { g.Key, Count = g.Count() })
				.ToDictionaryAsync(x => x.Key, x => x.Count);

			return View(packages);
		}

		// POST: DesignPackages/Save  (إضافة عندما Id فارغ، وإلا تعديل)
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Save(DesignPackage model)
		{
			model.Name = (model.Name ?? "").Trim();
			model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

			if (string.IsNullOrEmpty(model.Name) || !SearchValidator.IsSafeEntityName(model.Name))
			{
				TempData["Error"] = "اسم الباقة مطلوب ويجب ألا يحتوي على رموز أو أوامر غير مسموح بها";
				return RedirectToAction(nameof(Index));
			}

			if (model.Price < 0)
			{
				TempData["Error"] = "سعر الباقة لا يمكن أن يكون سالباً";
				return RedirectToAction(nameof(Index));
			}

			if (await _package.Entity.GetAll().AnyAsync(p => p.Name == model.Name && p.Id != model.Id))
			{
				TempData["Error"] = $"يوجد باقة أخرى بنفس الاسم ({model.Name})";
				return RedirectToAction(nameof(Index));
			}

			if (model.Id == Guid.Empty)
			{
				model.Id = Guid.NewGuid();
				model.Created = DateTime.UtcNow;
				model.IsActive = true;
				_package.Entity.Insert(model);
				TempData["Success"] = $"تمت إضافة الباقة ({model.Name}) بسعر {model.Price:N2}";
			}
			else
			{
				var package = await _package.Entity.GetByIdAsync(model.Id);
				if (package == null)
				{
					return NotFound();
				}

				package.Name = model.Name;
				package.Description = model.Description;
				package.Price = model.Price;
				package.SortOrder = model.SortOrder;
				package.IsActive = model.IsActive;
				package.Modified = DateTime.UtcNow;
				TempData["Success"] = $"تم حفظ الباقة ({package.Name})";
			}

			await _package.SaveAsync();
			return RedirectToAction(nameof(Index));
		}

		// POST: DesignPackages/Delete/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(Guid id)
		{
			var package = await _package.Entity.GetByIdAsync(id);
			if (package == null)
			{
				return NotFound();
			}

			if (await _project.Entity.GetAll().AnyAsync(p => p.DesignPackageId == id))
			{
				TempData["Error"] = $"لا يمكن حذف الباقة ({package.Name}) لأنها مستخدمة في مشاريع. أوقفها بدلاً من الحذف.";
				return RedirectToAction(nameof(Index));
			}

			_package.Entity.Delete(package);
			await _package.SaveAsync();
			TempData["Success"] = $"تم حذف الباقة ({package.Name})";
			return RedirectToAction(nameof(Index));
		}
	}
}

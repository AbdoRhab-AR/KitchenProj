using System.ComponentModel.DataAnnotations;

namespace KitchenProject.Models.Enums
{
	public enum SiteVisitStatus
	{
		[Display(Name = "مجدولة")]
		Scheduled=1,

		[Display(Name = "تم أخذ القياسات")]
		Completed=2,

		[Display(Name = "معتمدة")]
		Approved=3,

		[Display(Name = "ملغاة")]
		Cancelled=4
	}
}

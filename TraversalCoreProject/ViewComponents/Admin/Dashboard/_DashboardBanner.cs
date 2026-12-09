using DataAccessLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Admin.Dashboard
{
    public class _DashboardBanner : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            using (var context = new Context())
            {
                ViewBag.totalSubscribe = context.Newsletters.Count();
                ViewBag.totalMembers = context.Users.Count();
            }
            return View();
        }
    }
}

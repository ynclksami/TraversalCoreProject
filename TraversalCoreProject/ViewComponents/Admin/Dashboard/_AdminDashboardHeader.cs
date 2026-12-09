using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Admin.Dashboard
{
    public class _AdminDashboardHeader : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

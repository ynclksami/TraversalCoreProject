using DataAccessLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Admin.Dashboard
{
    public class _Cards1Statistic : ViewComponent
    {
        Context context = new Context();
        public IViewComponentResult Invoke()
        {
            ViewBag.destinationCount = context.Destinations.Count();
            ViewBag.userCount = context.Users.Count();

            return View();
        }
    }
}

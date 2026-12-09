using DataAccessLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.UI
{
    public class _StatisticsPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            using var count = new Context();
            ViewBag.rota = count.Destinations.Count();
            ViewBag.turRehber = count.Guides.Count();
            ViewBag.mutluMusteri = "285";
            ViewBag.odul = "25";
            return View();
        }
    }
}

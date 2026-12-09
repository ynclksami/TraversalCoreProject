using DataAccessLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Member.Dashboard
{
    public class _GuideList : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            using (var context = new Context())
            {
                var values = context.Guides.Take(5).ToList();
                return View(values);
            }

        }
    }
}

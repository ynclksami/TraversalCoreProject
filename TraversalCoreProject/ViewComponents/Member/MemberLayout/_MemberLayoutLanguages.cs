using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Member.MemberLayout
{
    public class _MemberLayoutLanguages : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

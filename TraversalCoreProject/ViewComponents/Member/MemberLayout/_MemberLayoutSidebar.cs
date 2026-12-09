using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Member.MemberLayout
{
    public class _MemberLayoutSidebar : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

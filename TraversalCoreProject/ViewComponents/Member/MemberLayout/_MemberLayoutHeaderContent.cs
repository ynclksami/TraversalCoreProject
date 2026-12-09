using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Member.MemberLayout
{
    public class _MemberLayoutHeaderContent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

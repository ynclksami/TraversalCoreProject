using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Member.MemberLayout
{
    public class _MemberLayoutHead : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

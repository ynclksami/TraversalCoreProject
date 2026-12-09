using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.Areas.Member.Controllers
{
    public class InformationController : Controller
    {
        [Area("Member")]
        [Route("Member/[controller]/[action]/{id?}")]
        [Authorize(Roles = "Admin,Member, Manager, Editor , Visitor")]
        public IActionResult Index()
        {
            return View();
        }
    }
}

using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]/{id?}")]
    [Authorize(Roles = "Admin")]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public IActionResult Index()
        {
            var reservations = _reservationService.TGetListReservations();
            return View(reservations);
        }
        public IActionResult ApprovalReservation(int id)
        {
            _reservationService.TApprovalReservations(id);
            return RedirectToAction("Index");
        }
        public IActionResult DeleteReservation(int id)
        {
            var value = _reservationService.TGetByID(id);
            _reservationService.TDelete(value);
            return RedirectToAction("Index");
        }
    }
}

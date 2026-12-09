using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.UI
{
    public class _PopulerDestinationsPartial : ViewComponent
    {
        // DestinationManager destinationManager = new DestinationManager(new EfDestinationDal());
        private readonly IDestinationService _destinationtService;
        public _PopulerDestinationsPartial(IDestinationService destinationtService)
        {
            _destinationtService = destinationtService;
        }
        public IViewComponentResult Invoke()
        {
            var values = _destinationtService.TGetList();
            return View(values);
        }
    }
}

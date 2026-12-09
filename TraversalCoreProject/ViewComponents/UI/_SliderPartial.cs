using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.UI
{
    public class _SliderPartial : ViewComponent
    {
        private readonly IDestinationService _destinationService;

        public _SliderPartial(IDestinationService destinationService)
        {
            _destinationService = destinationService;
        }

        public IViewComponentResult Invoke()
        {
            var destinations = _destinationService.TGetList();
            return View(destinations);
        }
    }
}

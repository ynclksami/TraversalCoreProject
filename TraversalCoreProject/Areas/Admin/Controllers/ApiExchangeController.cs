using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TraversalCoreProject.Areas.Admin.Models;

namespace TraversalCoreProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]/{id?}")]
    [Authorize(Roles = "Admin")]
    public class ApiExchangeController : Controller
    {
        // https://rapidapi.com/ntd119/api/booking-com13/ sitesinden bilgiler 
        public async Task<IActionResult> Index()
        {
            List<BookingExchangeViewModel> bookingExchangeViewModels = new List<BookingExchangeViewModel>();
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://booking-com13.p.rapidapi.com/currencies?language_code=en-us"),
                Headers =
    {
        { "X-RapidAPI-Key", "cf0f154e91msh5b813d6399529d8p1bbbc9jsnc488a4aa5f20" },
        { "X-RapidAPI-Host", "booking-com13.p.rapidapi.com" },
    },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<BookingExchangeViewModel>(body);  // nested dönüşümü için 2. bir model oluşturduk  
                return View(values.data);
            }

        }
    }
}

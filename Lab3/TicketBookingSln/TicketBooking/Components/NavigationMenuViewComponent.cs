using Microsoft.AspNetCore.Mvc;
using TicketBooking.Models;
using System.Linq;

namespace TicketBooking.Components
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private IBookingRepository repository;

        public NavigationMenuViewComponent(IBookingRepository repo)
        {
            repository = repo;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.SelectedCategory = RouteData?.Values["category"] as string ?? HttpContext.Request.Query["category"].ToString();
                                     
            var categories = repository.Events
                .Select(x => x.Category)
                .Distinct()
                .OrderBy(x => x);

            return View(categories);
        }
    }
}
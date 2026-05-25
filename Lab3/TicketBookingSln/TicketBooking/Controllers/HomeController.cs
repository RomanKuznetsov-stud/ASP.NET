using Microsoft.AspNetCore.Mvc;
using TicketBooking.Models;
using TicketBooking.Models.ViewModels;

namespace TicketBooking.Controllers
{
    public class HomeController : Controller
    {
        private IBookingRepository repository;
        public int PageSize = 1; 

        public HomeController(IBookingRepository repo)
        {
            repository = repo;
        }

        public ActionResult Index(string? category, int page = 1)
        {
            var eventsQuery = repository.Events.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                eventsQuery = eventsQuery.Where(r => r.Category == category);
            }

            var events = eventsQuery
                .OrderBy(r => r.EventID)
                .Skip((page - 1) * PageSize)
                .Take(PageSize);

            var pagingInfo = new PagingInfo
            {
                CurrentPage = page,
                ItemsPerPage = PageSize,
                TotalItems = eventsQuery.Count()
            };

            var viewModel = new EventsListViewModel
            {
                Events = events,
                PagingInfo = pagingInfo,
                CurrentCategory = category
            };

            return View(viewModel);
        }
    }
}
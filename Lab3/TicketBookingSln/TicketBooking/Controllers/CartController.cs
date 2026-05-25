using Microsoft.AspNetCore.Mvc;
using TicketBooking.Models;

namespace TicketBooking.Controllers
{
    public class CartController : Controller
    {
        private readonly IBookingRepository _repository;

        public CartController(IBookingRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObject<TicketCartSession>("Cart") ?? new TicketCartSession();

            var selectedEvents = _repository.Events
                .Where(e => e.EventID != null && cart.SelectedEventIds.Contains(e.EventID.Value))
                .ToList();

            return View("ViewCart", selectedEvents);
        }

        [HttpPost]
        public IActionResult AddToCart(long eventId, string returnUrl) 
        {
            var cart = HttpContext.Session.GetObject<TicketCartSession>("Cart") ?? new TicketCartSession();

            if (!cart.SelectedEventIds.Contains(eventId))
            {
                var ev = _repository.Events.FirstOrDefault(r => r.EventID == eventId);
                if (ev != null)
                {
                    cart.SelectedEventIds.Add(eventId);
                    HttpContext.Session.SetObject("Cart", cart);
                    TempData["SuccessMessage"] = $"Квиток на подію '{ev.Title}' додано до вашого бронювання!";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Цей квиток вже є у вашому бронюванні!";
            }

            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(long eventId)
        {
            var cart = HttpContext.Session.GetObject<TicketCartSession>("Cart") ?? new TicketCartSession();
            if (cart.SelectedEventIds.Contains(eventId))
            {
                cart.SelectedEventIds.Remove(eventId);
                HttpContext.Session.SetObject("Cart", cart);
                TempData["SuccessMessage"] = "Квиток видалено з бронювання.";
            }
            return RedirectToAction("Index");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
namespace MvcApp.Controllers
{
    public class LabController : Controller
    {
        public IActionResult Info()
        {
            var LabInfo = new
            {
                LabNumber = 1,
                Topic = "Вступ до ASP.NET Core",
                Goal = "Ознайомитися з основними принципами роботи .NET,навчитися налаштовувати середовище розробки та встановлювати необхідні компоненти,набути навичок створення рішень та проектів різних типів,набути навичок обробки запитів з використанням middleware",
                StudentName = "Кузнєцов Роман"
            };
            return View(LabInfo);
        }
    }
}

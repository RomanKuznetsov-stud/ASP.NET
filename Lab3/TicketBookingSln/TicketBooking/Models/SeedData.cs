using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;
namespace TicketBooking.Models
{
    public static class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            BookingDbContext context = app.ApplicationServices
                .CreateScope().ServiceProvider
                .GetRequiredService<BookingDbContext>();

            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }

            if (!context.Events.Any())
            {
                context.Events.AddRange(
                   new Event
                    {
                       Title = "The Weeknd: After Hours Til Dawn",
                       Description = "Грандіозне світове турне на Олімпійському стадіоні",
                       Category = "Концерти",
                       Price = 1500,
                       Date = new DateTime(2026, 07, 20)
                    },
                    new Event
                    {
                        Title = "Вистава 'Гамлет'",
                        Description = "Сучасна інтерпретація класики від провідного театру",
                        Category = "Театр",
                        Price = 450,
                        Date = new DateTime(2026, 06, 15)
                    },
                    new Event
                    {
                        Title = "Україна vs Англія",
                        Description = "Матч групового етапу Ліги Націй УЄФА",
                        Category = "Спорт",
                        Price = 850,
                        Date = new DateTime(2026, 09, 05)
                    },
                    new Event
                    {
                        Title = "Imagine Dragons World Tour",
                        Description = "Шоу світового рівня з використанням візуальних ефектів",
                        Category = "Концерти",
                        Price = 2200,
                        Date = new DateTime(2026, 08, 12)
                    },
                    new Event
                    {
                        Title = "Kyiv Tech Summit 2026",
                        Description = "Найбільша IT-конференція Східної Європи",
                        Category = "Конференції",
                        Price = 3000,
                        Date = new DateTime(2026, 10, 10)
                    },
                    new Event
                    {
                        Title = "Балет 'Тіні забутих предків'",
                        Description = "Унікальна хореографічна постановка за мотивами повісті",
                        Category = "Театр",
                        Price = 700,
                        Date = new DateTime(2026, 06, 28)
                    },
                    new Event
                    {
                        Title = "Футбольний фристайл шоу",
                        Description = "Показові виступи найкращих майстрів м'яча",
                        Category = "Спорт",
                        Price = 250,
                        Date = new DateTime(2026, 07, 10)
                    }
                );
                context.SaveChanges();
            }
        }
    }
}

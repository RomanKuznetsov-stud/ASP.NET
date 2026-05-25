using Microsoft.EntityFrameworkCore;
using TicketBooking.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<BookingDbContext>(opts => {
    opts.UseSqlServer(builder.Configuration["ConnectionStrings:TicketBookingConnection"]);
});

builder.Services.AddScoped<IBookingRepository, EFBookingRepository>();

var app = builder.Build();
app.UseStaticFiles();
app.MapDefaultControllerRoute();
SeedData.EnsurePopulated(app);
app.Run();

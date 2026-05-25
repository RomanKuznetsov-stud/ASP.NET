using Microsoft.EntityFrameworkCore;
using TicketBooking.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<BookingDbContext>(opts => {
    opts.UseSqlServer(builder.Configuration["ConnectionStrings:TicketBookingConnection"]);
});
builder.Services.AddScoped<IBookingRepository, EFBookingRepository>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapDefaultControllerRoute();
SeedData.EnsurePopulated(app);
app.Run();
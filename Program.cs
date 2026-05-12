using Microsoft.EntityFrameworkCore;
using WebApplication13.DAL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(static options =>
    options.UseSqlServer("Server=localhost;Database=WebApplication13;Trusted_Connection=True;TrustServerCertificate=True;"));

var app = builder.Build();

app.UseStaticFiles();
app.MapControllerRoute(
              name: "areas",
              pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
              );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
using Microsoft.EntityFrameworkCore;
using kütühane.Models;

var builder = WebApplication.CreateBuilder(args);

// Senin oluþturduðun Data klasöründeki AppDbContext'i buraya baðlýyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
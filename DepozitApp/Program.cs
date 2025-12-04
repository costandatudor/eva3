using Microsoft.EntityFrameworkCore;
using DepozitApp.Models;
using DepozitApp.Seed;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<DepozitContext>(options =>
 options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Apply migrations and seed database
using (var scope = app.Services.CreateScope())
{
 var db = scope.ServiceProvider.GetRequiredService<DepozitContext>();
 try
 {
 db.Database.Migrate();
 DbSeeder.Seed(db);
 }
 catch (Exception ex)
 {
 // log or ignore for development
 Console.WriteLine(ex.Message);
 }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
 app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Home}/{action=Index}/{id?}")
 .WithStaticAssets();


app.Run();

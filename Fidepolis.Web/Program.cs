using Fidepolis.Data;
using Fidepolis.Business;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

// La base de datos SQLite se guarda en la carpeta del proyecto web
var databasePath = Path.Combine(builder.Environment.ContentRootPath, "fidepolis.db");
builder.Services.AddDbContext<CinemaDbContext>(options => options.UseSqlite($"Data Source={databasePath}"));
builder.Services.AddScoped<ICinemaRepository, EfCinemaRepository>();
builder.Services.AddScoped<ICinemaService, CinemaService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    CinemaDbInitializer.Initialize(scope.ServiceProvider.GetRequiredService<CinemaDbContext>());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Movies}/{action=Index}/{id?}");
app.Run();

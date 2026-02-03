using Microsoft.EntityFrameworkCore;
using SimpleStore.BLL.Services;
using SimpleStore.DAL;
using SimpleStore.DAL.Repositories;
using SimpleStore.Web.Filters;
using SimpleStore.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
});

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);




var app = builder.Build();


app.UseMiddleware<RequestLoggingMiddleware>();


app.UseStaticFiles();
app.UseRouting();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}"
);


app.Run();
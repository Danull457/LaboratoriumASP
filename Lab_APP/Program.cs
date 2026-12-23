using BookStore.Web.Gravity.Data;
using Lab_APP.Filters;
using Lab_APP.Models;
using Lab_APP.Models.Ef;
using Microsoft.EntityFrameworkCore;
using Lab_APP.Services;
using IBookService = Lab_APP.Services.IBookService;
using Microsoft.AspNetCore.Identity;


namespace Lab_APP;



public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connection =builder.Configuration["Database:ConnectionString"];
        // Add services to the container.
        builder.Services.AddControllersWithViews();
        
        builder.Services.AddSingleton<RequestStats>(); 
        builder.Services.AddControllersWithViews(options =>
        {
            options.Filters.Add<GlobalExceptionFilter>();
        });
        builder.Services.AddScoped<LogActionFilter>();
        builder.Services.AddSingleton<RequestCounter>();

        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
        builder.Services.AddDbContext<GravityContext>(options =>
            options.UseSqlite(
                builder.Configuration.GetConnectionString("Gravity")));
        
        builder.Services.AddScoped<IBookService, BookService>();
        
       

        builder.Services.AddDbContext<GravityContext>(o =>
            o.UseSqlite(builder.Configuration.GetConnectionString("Gravity")));
        
        builder.Services.AddIdentity<IdentityUser, IdentityRole>(o =>
            {
                o.Password.RequiredLength = 8;
                o.Password.RequireDigit = true;
                o.Password.RequireUppercase = true;
                o.Password.RequireNonAlphanumeric = false;
                o.User.RequireUniqueEmail = true;
                o.Lockout.MaxFailedAccessAttempts = 5;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        builder.Services.ConfigureApplicationCookie(o =>
        {
            o.LoginPath = "/Account/Login";
            o.AccessDeniedPath = "/Account/AccessDenied";
        });
        
        builder.Services.AddAuthorization(o =>
        {
            o.AddPolicy("AdminOnly",
                p => p.RequireRole("Admin"));

            o.AddPolicy("CanDeleteBooks",
                p => p.RequireRole("Admin")
                    .RequireClaim("permission", "books.delete"));
        });
        
        var app = builder.Build();
        
        using (var scope = app.Services.CreateScope())
        {
            await DbSeeder.InitializeAsync(
                scope.ServiceProvider);
        }
        app.UseMiddleware<RequestCounterMiddleware>();
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute(
            "/Home/HttpStatus",
            "?code={0}"
        );
        
        app.UseMiddleware<RequestTimingMiddleware>();
        app.UseMiddleware<RequestCounterMiddleware>();
        

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthentication();
        
        app.UseAuthorization();

        app.MapStaticAssets();
        
        app.MapControllerRoute(
            
            name: "admin-area",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
        app.MapControllerRoute("books-by-year", "books/year/{year:int:min(1450)}",
            new { controller = "Book", action = "ByYear" });                    // ograniczenie int + min
        app.MapControllerRoute("books-by-isbn", "books/isbn/{isbn:regex(^\\d{{13}}$)}",
            new { controller = "Book", action = "ByIsbn" });                    // regex: dokładnie 13 cyfr
        app.MapControllerRoute("docs", "docs/{*path}",
            new { controller = "Home", action = "Docs" });                      // catch-all
        app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");   // segmenty opcjonalne
        app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}
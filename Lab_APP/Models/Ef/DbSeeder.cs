using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Lab_APP.Models.Ef;

public static class DbSeeder
{
    public static async Task InitializeAsync(
        IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();

        var roles = services.GetRequiredService<
            RoleManager<IdentityRole>>();

        var users = services.GetRequiredService<
            UserManager<IdentityUser>>();

        var config = services.GetRequiredService<
            IConfiguration>();

        await db.Database.MigrateAsync();

        if (!await roles.RoleExistsAsync("Admin"))
        {
            Check(await roles.CreateAsync(
                new IdentityRole("Admin")));
        }

        var admin = await users.FindByEmailAsync(
            "admin@bookstore.local");

        if (admin is null)
        {
            admin = new IdentityUser
            {
                UserName = "admin@bookstore.local",
                Email = "admin@bookstore.local",
                EmailConfirmed = true
            };

            var password = config["Seed:AdminPassword"]
                ?? throw new InvalidOperationException(
                    "Brak hasła administratora.");

            Check(await users.CreateAsync(
                admin, password));
        }

        if (!await users.IsInRoleAsync(admin, "Admin"))
        {
            Check(await users.AddToRoleAsync(
                admin, "Admin"));
        }

        var claims = await users.GetClaimsAsync(admin);

        if (!claims.Any(c =>
            c.Type == "permission" &&
            c.Value == "books.delete"))
        {
            Check(await users.AddClaimAsync(admin,
                new Claim("permission", "books.delete")));
        }
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ", result.Errors
                    .Select(e => e.Description)));
        }
    }
}
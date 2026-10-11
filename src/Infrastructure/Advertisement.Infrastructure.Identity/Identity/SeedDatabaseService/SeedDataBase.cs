using Advertisement.Domain.Entities.User;
using Advertisement.Infrastructure.Identity.Identity.Manager;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Identity.Identity.SeedDatabaseService;

public interface ISeedDataBase
{
    Task Seed();
}

public class SeedDataBase(AppUserManager userManager, AppRoleManager roleManager) : ISeedDataBase
{
    public async Task Seed()
    {
        if (!roleManager.Roles.AsNoTracking().Any(r => r.Name.Equals("Admin")))
        {
            var role = new Role
            {
                Name = "Admin",
                DisplayName = "Admin"
            };

            await roleManager.CreateAsync(role);
        }

        if (!roleManager.Roles.AsNoTracking().Any(r => r.Name.Equals("Customer")))
        {
            var customerRole = new Role
            {
                Name = "Customer",
                DisplayName = "Customer"
            };

            await roleManager.CreateAsync(customerRole);
        }

        if (!userManager.Users.AsNoTracking().Any(u => u.UserName.Equals("admin")))
        {
            var user = new User
            {
                UserName = "admin",
                Email = "admin@site.com",
                PhoneNumberConfirmed = true,
                FullName = "Admin",
                EmailConfirmed = true,
                PhoneNumber = "1234567890",
            };

            await userManager.CreateAsync(user, "sellrepair45");
            await userManager.AddToRoleAsync(user, "Admin");
        }
    }
}
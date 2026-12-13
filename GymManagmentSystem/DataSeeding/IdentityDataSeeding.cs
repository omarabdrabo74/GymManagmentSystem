using GymManagmentSystem.Enteties.Identity;
using Microsoft.AspNetCore.Identity;
using MVC05.Enteties;

namespace GymManagmentSystem.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task IdentitySeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)

        {
            //add roles
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            //add user
            if (!userManager.Users.Any())
            {
                var superadmin = new ApplicationUser()
                {
                    FirstName="Gym",
                    LastName="Admin",
                    UserName="GymAdmin",
                    Email="admin@gym.com",
                    PhoneNumber="010000000"
                };
                var admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "desk@gym.com",
                    PhoneNumber = "011000000"
                };
                var admin02 = new ApplicationUser()
                {
                    FirstName = "omar",
                    LastName = "abdrabo",
                    UserName = "omarabdrabo",
                    Email = "omarabdrabo896@gmail.com",
                    PhoneNumber = "01273849179"
                };
                var result = await userManager.CreateAsync(superadmin, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(superadmin, "SuperAdmin");
                if (!result.Succeeded)
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

                result = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
                if (!result.Succeeded)
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

                result = await userManager.CreateAsync(admin02, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin02, "Admin");
                if (!result.Succeeded)
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

            }
        }
    }
}

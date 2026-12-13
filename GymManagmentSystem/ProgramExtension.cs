using GymManagmentSystem.DataSeeding;
using GymManagmentSystem.Enteties.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC05.Contexts;
using MVC05.DataSeeding;
using System.Runtime.CompilerServices;

namespace MVC05
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrationAndSeedData( this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            if ((await dbcontext.Database.GetPendingMigrationsAsync()).Any()) { 
               await dbcontext.Database.MigrateAsync();
            }
            var folderpath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbcontext, folderpath);
            var rolemanager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var usermanager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            await IdentityDataSeeding.IdentitySeedAsync(usermanager,rolemanager);
            return app;
        }
    }
}

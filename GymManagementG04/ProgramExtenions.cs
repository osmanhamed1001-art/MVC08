using GymManagementG04.DataSeeding;
using GymManagementG04.DbContexts;
using GymManagementG04.Entitys.Identitys;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace GymManagementG04
{
    public static class ProgramExtenions
    {
        public static async Task<WebApplication> MagrationSeedData(this WebApplication app) 
        {
            using  var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if(( await dbContext.Database.GetPendingMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();
            }


            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");


           await GymDataSeeding.SeedAsync(dbContext, folderPath);

           var userManager= scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
           var roleManager= scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

           await IdentityDateSeeding.IdentitySeedAsync(userManager, roleManager);
            return app;

        }


    }
}

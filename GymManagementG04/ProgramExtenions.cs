using GymManagementG04.DataSeeding;
using GymManagementG04.DbContexts;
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
            return app;

        }


    }
}

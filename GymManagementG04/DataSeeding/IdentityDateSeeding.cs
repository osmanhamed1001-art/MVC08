using GymManagementG04.Entitys.Identitys;
using Microsoft.AspNetCore.Identity;

namespace GymManagementG04.DataSeeding
{
    public static class IdentityDateSeeding
    {
        public static async Task IdentitySeedAsync(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            //Add Roles
           if(!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            //Add User
            if(!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FristName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "Admin@gym.com",
                    PhoneNumber="01123356789"

                };
               var result= await userManager.CreateAsync(superAdmin, "P@ssw0rd");
               if(result.Succeeded) await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                var admin = new ApplicationUser()
                {
                    FristName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "Desk@gym.com",
                    PhoneNumber="01123456789"

                };
                result = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");

                var admin2 = new ApplicationUser()
                {
                    FristName = "Osman",
                    LastName = "Hamed",
                    UserName = "OsmanHamed",
                    Email = "osmanhamed1001@gmail.com",
                    PhoneNumber = "01067208548"

                };

                result = await userManager.CreateAsync(admin2, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin2, "Admin");

            }

        }

    }
}

using Microsoft.AspNetCore.Identity;

namespace GymManagementG04.Entitys.Identitys
{
    public class ApplicationUser:IdentityUser
    {
        public string FristName { get; set; }
        public string LastName { get; set; }
    }
}

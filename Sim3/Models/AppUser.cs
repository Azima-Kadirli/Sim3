using Microsoft.AspNetCore.Identity;

namespace Sim3.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}

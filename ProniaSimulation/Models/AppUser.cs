using Microsoft.AspNetCore.Identity;

namespace ProniaSimulation.Models
{
    public class AppUser:IdentityUser
    {
        public string Fullname { get; set; } = string.Empty;
    }
}

using Microsoft.AspNetCore.Identity;

namespace GymManagmentSystem.Enteties.Identity
{
    public class ApplicationUser:IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
    }
}

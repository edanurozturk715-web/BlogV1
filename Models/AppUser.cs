namespace BlogV1.Models
{
    using Microsoft.AspNetCore.Identity;

    namespace BlogV1.Models
    {
        public class AppUser : IdentityUser
        {
            public string FullName { get; set; }
        }
    }
}

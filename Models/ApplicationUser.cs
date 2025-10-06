using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace as1_Bertrand_000161378.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "City")]
        public string? City { get; set; }

    }
}

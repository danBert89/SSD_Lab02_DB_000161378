using System.ComponentModel.DataAnnotations;

namespace as1_Bertrand_000161378.Models
{
    public class Company
    {

        [Key]
        public int id {  get; set; }
        [Required, Display(Name = "Company Name")]
        public string Name { get; set; }

        [Required, Display(Name = "Years in Business")]
        public int YearsInBusiness { get; set; }

        [Required, Display(Name = "Website")]
        public string Website { get; set; }

        [Display(Name = "Province")]
        public string? Province { get; set; }



    }
}

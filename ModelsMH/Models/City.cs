using System.ComponentModel.DataAnnotations;

namespace ModelsMH
{
    public class City
    {
        public int CityID { get; set; }

        [Required(ErrorMessage = "City name is required.")]
        [StringLength(50, MinimumLength = 2)]
        public string CityName { get; set; }
    }
}
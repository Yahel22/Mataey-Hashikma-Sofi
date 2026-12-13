using System.ComponentModel.DataAnnotations;

namespace ModelsMH.Models
{
    public class Products_Type
    {
        public int Typeid { get; set; }

        [Required(ErrorMessage = "Product type name is required.")]
        [StringLength(50, MinimumLength = 2)]
        public string Typename { get; set; }
    }
}
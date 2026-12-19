using System.ComponentModel.DataAnnotations;

namespace ModelsMH.Models
{
    public class CartItem
    {
        [Required]
        public string CustomerID { get; set; } = "";

        [Range(1, int.MaxValue)]
        public int ProductID { get; set; }

        [Range(1, 10000)]
        public int Amount { get; set; }
    }
}
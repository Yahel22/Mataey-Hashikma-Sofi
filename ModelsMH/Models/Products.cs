using System.ComponentModel.DataAnnotations;

namespace ModelsMH.Models
{
    public class Products
    {
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(50, MinimumLength = 2)]
        public string ProductName { get; set; }

        [Range(0.01, 10000, ErrorMessage = "Price must be between 0.01 and 10000.")]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public string ImageURL { get; set; }

        [Range(0, 10000, ErrorMessage = "Stock quantity must be between 0 and 10000.")]
        public int StockQuantity { get; set; }

        [Range(1, 2, ErrorMessage = "Choose 1 for fruits or 2 for vegetables.")]
        public int ProductType { get; set; }
    }
}


namespace ModelsMH.Models
{
    public class Products
    {
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public string ImageURL { get; set; }

        public int StockQuantity { get; set; }

        public int ProductType { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace ModelsMH.Models
{
    public class OrderItems
    {
        public int Ordersid { get; set; }

        public int ProductsID { get; set; }

        [Range(1, 10000, ErrorMessage = "Amount must be greater than zero.")]
        public int Amount { get; set; }

        [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }
    }
}
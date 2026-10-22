
using System;
using System.ComponentModel.DataAnnotations;

namespace ModelsMH.Models
{
    public class Orders
    {
        [Key]
        public int Ordersid { get; set; }

        [Required(ErrorMessage = "Customer is required.")]
        public int CustomerID { get; set; }

        [Required(ErrorMessage = "Product is required.")]
        public int ProductsID { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(1, 10000, ErrorMessage = "Amount must be greater than zero.")]
        public int Amount { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Order date is required.")]
        public DateTime OrderDate { get; set; }

        public bool Ifpaid { get; set; }
    }
}

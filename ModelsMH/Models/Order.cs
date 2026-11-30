
using System;
using System.ComponentModel.DataAnnotations;

namespace ModelsMH.Models
{
    public class Orders
    {
        [Key]
        public int Ordersid { get; set; }

        [Required(ErrorMessage = "Customer is required.")]
        public string CustomerID { get; set; }

        public DateTime OrderDate { get; set; }

        public bool Ifpaid { get; set; }
    }
}
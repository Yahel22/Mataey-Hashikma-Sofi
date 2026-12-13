using System;
using System.ComponentModel.DataAnnotations;

namespace ModelsMH.Models
{
    public class Payment
    {
        [Key]
        public int Paymentid { get; set; }

        [Required(ErrorMessage = "Customer is required.")]
        public string Customerid { get; set; }

        [Range(0.01, 100000, ErrorMessage = "Amount must be greater than zero.")]
        public decimal AmountToPay { get; set; }

        [Required(ErrorMessage = "Card number is required.")]
        [CreditCard(ErrorMessage = "Invalid card number.")]
        public string CardNumber { get; set; }

        [Required(ErrorMessage = "Expiration date is required.")]
        public DateTime? ExpirationDate { get; set; }

        [Required(ErrorMessage = "CVV is required.")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "CVV must be 3 digits.")]
        public string CVV { get; set; }
    }
}

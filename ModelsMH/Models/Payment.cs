
using System;
using System.ComponentModel.DataAnnotations;

namespace ModelsMH.Models
{
    public class Payment
    {
        public int Paymentid { get; set; }

        public int Customerid { get; set; }

        public decimal AmountToPay { get; set; }

        [Required(ErrorMessage = "Card number is required")]
        [CreditCard(ErrorMessage = "Invalid card number")]
        public string CardNumber { get; set; }

        [Required(ErrorMessage = "Expiration date is required")]
        public DateTime ExpirationDate { get; set; }

        [Required(ErrorMessage = "CVV is required")]
        [StringLength(4, MinimumLength = 3)]
        public string CVV { get; set; }
    }
}


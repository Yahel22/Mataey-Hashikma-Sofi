using System;
using System.ComponentModel.DataAnnotations;

namespace ModelsMH.VieModels
{
    public class Payment_ViewModel
    {
        public decimal AmountToPay { get; set; }

        public string CardNumber { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public string CVV { get; set; }
    }
}
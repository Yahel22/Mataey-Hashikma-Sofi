using System.Collections.Generic;
using ModelsMH.Models;

namespace ModelsMH.VieModels
{
    public class Orders_ViewModel
    {
        public Orders Order { get; set; }

        public List<OrderItem_ViewModel> Items { get; set; }
            = new List<OrderItem_ViewModel>();

        public decimal TotalPrice
        {
            get
            {
                decimal total = 0;

                foreach (OrderItem_ViewModel item in Items)
                {
                    total += item.TotalPrice;
                }

                return total;
            }
        }
    }

    public class OrderItem_ViewModel
    {
        public Products Product { get; set; }

        public int Amount { get; set; }

        public decimal Price { get; set; }

        public decimal TotalPrice
        {
            get
            {
                return Amount * Price;
            }
        }
    }
}
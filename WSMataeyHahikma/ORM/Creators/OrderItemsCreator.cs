using System;
using System.Data;
using ModelsMH.Models;

namespace WSMataeyHahikma.ORM.Creators
{
    public class OrderItemsCreator : IModelCreator<OrderItems>
    {
        public OrderItems CreateModel(IDataReader dataReader)
        {
            OrderItems orderItem = new OrderItems()
            {
                Ordersid = Convert.ToInt32(dataReader["Ordersid"]),
                ProductsID = Convert.ToInt32(dataReader["ProductsID"]),
                Amount = Convert.ToInt32(dataReader["Amount"]),
                Price = Convert.ToDecimal(dataReader["Price"])
            };

            return orderItem;
        }
    }
}
using System;
using System.Data;
using ModelsMH.Models;

namespace WSMataeyHahikma.ORM.Creators
{
    public class CartItemCreator : IModelCreator<CartItem>
    {
        public CartItem CreateModel(IDataReader dataReader)
        {
            CartItem item = new CartItem()
            {
                CustomerID = Convert.ToString(dataReader["CustomerID"]) ?? "",
                ProductID = Convert.ToInt32(dataReader["ProductID"]),
                Amount = Convert.ToInt32(dataReader["Amount"])
            };

            return item;
        }
    }
}
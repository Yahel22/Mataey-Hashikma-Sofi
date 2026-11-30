using System;
using System.Data;
using ModelsMH.Models;

namespace WSMataeyHahikma.ORM.Creators
{
    public class OrderCreator : IModelCreator<Orders>
    {
        public Orders CreateModel(IDataReader dataReader)
        {
            Orders orders = new Orders()
            {
                Ordersid = Convert.ToInt32(dataReader["Ordersid"]),
                CustomerID = Convert.ToString(dataReader["CustomerID"]),
                OrderDate = Convert.ToDateTime(dataReader["OrderDate"]),
                Ifpaid = Convert.ToBoolean(dataReader["Ifpaid"])
            };

            return orders;
        }
    }
}
using System;
using System.Data;
using ModelsMH.Models;

namespace WSMataeyHahikma.ORM.Creators
{
    public class CustomerCreator : IModelCreator<Customer>
    {
        public Customer CreateModel(IDataReader dataReader)
        {
            Customer customer = new Customer()
            {
                CustomerID = Convert.ToString(dataReader["Customerid"]),
                CustomerName = Convert.ToString(dataReader["CustomerName"]),
                CustomerLastName = Convert.ToString(dataReader["CustomerLastName"]),
                CustomerEmail = Convert.ToString(dataReader["CustomerEmail"]),
                CustomerPassword = Convert.ToString(dataReader["CustomerPassword"]),
                CustomerTel = Convert.ToString(dataReader["CustomerTel"])
            };

            return customer;
        }
    }
}
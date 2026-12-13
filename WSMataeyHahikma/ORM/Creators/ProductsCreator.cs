
using System;
using System.Data;
using ModelsMH.Models;

namespace WSMataeyHahikma.ORM.Creators
{
    public class ProductsCreator : IModelCreator<Products>
    {
        public Products CreateModel(IDataReader dataReader)
        {
            Products products = new Products()
            {
                ProductID = Convert.ToInt32(dataReader["ProductID"]),
                ProductName = Convert.ToString(dataReader["ProductName"]),
                Price = Convert.ToDecimal(dataReader["Price"]),
                Description = Convert.ToString(dataReader["Description"]),
                ImageURL = Convert.ToString(dataReader["ImageURL"]),
                ProductType = Convert.ToInt32(dataReader["ProductType"]),
                StockQuantity = dataReader["StockQuantity"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(dataReader["StockQuantity"])
            };

            return products;
        }
    }
}
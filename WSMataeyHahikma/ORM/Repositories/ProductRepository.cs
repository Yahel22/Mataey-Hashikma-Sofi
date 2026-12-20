using System.Data;
using Microsoft.AspNetCore.Mvc;
using ModelsMH.Models;
using WSMataeyHahikma.ORM.Creators;



namespace WSMataeyHahikma.ORM.Repositories
{
    public class ProductRepository : Repository, IRepository<Products>
    {
        public ProductRepository(DBContext dbContext, UOWModelCreator modelCreator) : base(dbContext, modelCreator)
        {


        }

        public bool Delete(string id)
        {
            string sql = $"DELETE FROM Products WHERE ProductId = {id}";
            return dbContext.Datachange(sql) > 0;
        }

        public bool Insert(Products model)
        {
            string sql = $@"INSERT INTO Products (ProductName, ProductDescription, ProductPrice, ProductStock, ProductImage)
                            VALUES (@ProductName, @ProductDescription, @ProductPrice, @ProductStock, @ProductImage)";
            dbContext.AddParameter("@ProductName", model.ProductName);
            dbContext.AddParameter("@ProductDescription", model.Description);
            dbContext.AddParameter("@ProductPrice", model.Price);
            dbContext.AddParameter("@ProductStock", model.StockQuantity);
            dbContext.AddParameter("@ProductImage", model.ImageURL);

           
            return dbContext.Datachange(sql) > 0;
        }

        public Products Select(string id)
        {
            int productId = Convert.ToInt32(id);
            string sql = $"SELECT * FROM Products WHERE ProductId = {productId}";

            using (IDataReader reader = dbContext.select(sql))
            {
                if (reader.Read())
                {
                    return uOWModelCreator.ProductCreator.CreateModel(reader);
                }

                return null;
            }
        }

        public List<Products> SelectAll()
        {
            string sql = "SELECT * FROM Products";
            List<Products> products = new List<Products>();
            using (IDataReader reader = dbContext.select(sql))
            {
                while (reader.Read())
                {
                    Products product = uOWModelCreator.ProductCreator.CreateModel(reader);
                    products.Add(product);
                }
            }
            return products;
        }

        public bool Update(Products model)
        {
            string sql = $@"UPDATE Products 
                            SET ProductName = @ProductName, 
                                ProductDescription = @ProductDescription, 
                                ProductPrice = @ProductPrice, 
                                ProductStock = @ProductStock, 
                                ProductImage = @ProductImage
                            WHERE ProductId = @ProductId";
            dbContext.AddParameter("@ProductName", model.ProductName);
            dbContext.AddParameter("@ProductDescription", model.Description);
            dbContext.AddParameter("@ProductPrice", model.Price);
            dbContext.AddParameter("@ProductStock", model.StockQuantity);
            dbContext.AddParameter("@ProductImage", model.ImageURL);
            dbContext.AddParameter("@ProductId", model.ProductID);

            return dbContext.Datachange(sql) > 0;
        }
        public bool ReduceStock(int productId, int amount)
        {
            if (amount < 1)
            {
                return false;
            }

            string sql = @"UPDATE [Products]
                   SET [ProductStock] = [ProductStock] - @Amount
                   WHERE [ProductID] = @ProductID
                     AND [ProductStock] >= @RequiredAmount";

            this.dbContext.AddParameter("@Amount", amount);
            this.dbContext.AddParameter("@ProductID", productId);
            this.dbContext.AddParameter("@RequiredAmount", amount);

            return this.dbContext.Datachange(sql) > 0;
        }
        public bool UpdateStock(int productId, int stockQuantity)
        {
            string sql = @"UPDATE [Products]
                   SET [ProductStock] = @StockQuantity
                   WHERE [ProductID] = @ProductID";

            this.dbContext.AddParameter("@StockQuantity", stockQuantity);
            this.dbContext.AddParameter("@ProductID", productId);

            return this.dbContext.Datachange(sql) > 0;
        }
        [HttpPost]
        public bool AddStock(int productId, int amount)
        {
            if (productId < 1 || amount < 1)
            {
                return false;
            }

            this.dbContext.OpenConnection();

            try
            {
                return this.uowRepository.ProductRepository.AddStock(productId, amount);
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
    }
}

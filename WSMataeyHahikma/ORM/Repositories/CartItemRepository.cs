using System.Collections.Generic;
using System.Data;
using ModelsMH.Models;
using WSMataeyHahikma.ORM.Creators;

namespace WSMataeyHahikma.ORM.Repositories
{
    public class CartItemRepository : Repository
    {
        public CartItemRepository(DBContext dbContext, UOWModelCreator modelCreator)
            : base(dbContext, modelCreator)
        {
        }

        public List<CartItem> SelectByCustomer(string customerId)
        {
            string sql = @"SELECT [CustomerID], [ProductID], [Amount]
                           FROM [CartItems]
                           WHERE [CustomerID] = @CustomerID";

            this.dbContext.AddParameter("@CustomerID", customerId);

            List<CartItem> items = new List<CartItem>();

            using (IDataReader reader = this.dbContext.select(sql))
            {
                while (reader.Read())
                {
                    CartItem item =
                        this.uOWModelCreator.CartItemCreator.CreateModel(reader);

                    items.Add(item);
                }
            }

            return items;
        }

        public bool Insert(CartItem item)
        {
            string sql = @"INSERT INTO [CartItems]
                           ([CustomerID], [ProductID], [Amount])
                           VALUES (@CustomerID, @ProductID, @Amount)";

            this.dbContext.AddParameter("@CustomerID", item.CustomerID);
            this.dbContext.AddParameter("@ProductID", item.ProductID);
            this.dbContext.AddParameter("@Amount", item.Amount);

            return this.dbContext.Datachange(sql) > 0;
        }

        public bool Update(CartItem item)
        {
            string sql = @"UPDATE [CartItems]
                           SET [Amount] = @Amount
                           WHERE [CustomerID] = @CustomerID
                             AND [ProductID] = @ProductID";

            this.dbContext.AddParameter("@Amount", item.Amount);
            this.dbContext.AddParameter("@CustomerID", item.CustomerID);
            this.dbContext.AddParameter("@ProductID", item.ProductID);

            return this.dbContext.Datachange(sql) > 0;
        }

        public bool Delete(string customerId, int productId)
        {
            string sql = @"DELETE FROM [CartItems]
                           WHERE [CustomerID] = @CustomerID
                             AND [ProductID] = @ProductID";

            this.dbContext.AddParameter("@CustomerID", customerId);
            this.dbContext.AddParameter("@ProductID", productId);

            return this.dbContext.Datachange(sql) > 0;
        }
    }
}
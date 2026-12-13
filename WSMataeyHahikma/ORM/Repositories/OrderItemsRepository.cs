using System.Collections.Generic;
using System.Data;
using ModelsMH.Models;
using WSMataeyHahikma.ORM.Creators;

namespace WSMataeyHahikma.ORM.Repositories
{
    public class OrderItemsRepository : Repository
    {
        public OrderItemsRepository(
            DBContext dbContext,
            UOWModelCreator modelCreator)
            : base(dbContext, modelCreator)
        {
        }

        public bool Insert(OrderItems model)
        {
            string sql = @"INSERT INTO [OrderItems]
                           ([Ordersid], [ProductsID], [Amount], [Price])
                           VALUES
                           (@Ordersid, @ProductsID, @Amount, @Price)";

            dbContext.AddParameter("@Ordersid", model.Ordersid);
            dbContext.AddParameter("@ProductsID", model.ProductsID);
            dbContext.AddParameter("@Amount", model.Amount);
            dbContext.AddParameter("@Price", model.Price);

            return dbContext.Datachange(sql) > 0;
        }

        public List<OrderItems> SelectByOrder(int ordersid)
        {
            string sql = @"SELECT * FROM [OrderItems]
                           WHERE [Ordersid] = @Ordersid";

            dbContext.AddParameter("@Ordersid", ordersid);

            List<OrderItems> items = new List<OrderItems>();

            using (IDataReader reader = dbContext.select(sql))
            {
                while (reader.Read())
                {
                    items.Add(
                        uOWModelCreator.OrderItemsCreator
                            .CreateModel(reader));
                }
            }

            return items;
        }

        public bool AddToCart(OrderItems model)
        {
            if (model.Amount < 1 || model.Amount > 10000)
            {
                return false;
            }

            string sql = @"SELECT * FROM [OrderItems]
                           WHERE [Ordersid] = @Ordersid
                           AND [ProductsID] = @ProductsID";

            dbContext.AddParameter("@Ordersid", model.Ordersid);
            dbContext.AddParameter("@ProductsID", model.ProductsID);

            OrderItems existingItem = null;

            using (IDataReader reader = dbContext.select(sql))
            {
                if (reader.Read())
                {
                    existingItem =
                        uOWModelCreator.OrderItemsCreator
                            .CreateModel(reader);
                }
            }

            if (existingItem == null)
            {
                return Insert(model);
            }

            int newAmount = existingItem.Amount + model.Amount;

            if (newAmount > 10000)
            {
                return false;
            }

            sql = @"UPDATE [OrderItems]
                    SET [Amount] = @Amount,
                        [Price] = @Price
                    WHERE [Ordersid] = @Ordersid
                    AND [ProductsID] = @ProductsID";

            dbContext.AddParameter("@Amount", newAmount);
            dbContext.AddParameter("@Price", model.Price);
            dbContext.AddParameter("@Ordersid", model.Ordersid);
            dbContext.AddParameter("@ProductsID", model.ProductsID);

            return dbContext.Datachange(sql) > 0;
        }
    }
}
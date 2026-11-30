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
            OrderItemsCreator creator = new OrderItemsCreator();

            using (IDataReader reader = dbContext.select(sql))
            {
                while (reader.Read())
                {
                    items.Add(creator.CreateModel(reader));
                }
            }

            return items;
        }
    }
}
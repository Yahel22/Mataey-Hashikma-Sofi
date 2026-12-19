
using System.Data;
using ModelsMH.Models;
using WSMataeyHahikma.ORM.Creators;


namespace WSMataeyHahikma.ORM.Repositories
{
    public class OrderRepository : Repository, IRepository<Orders>
    {
        public OrderRepository(DBContext dbContext, UOWModelCreator modelCreator) : base(dbContext, modelCreator)
        {
        }

        public bool Delete(string id)
        {
            string sql = "DELETE FROM [Orders] WHERE [Ordersid] = @Ordersid";
            dbContext.AddParameter("@Ordersid", Convert.ToInt32(id));
            return dbContext.Datachange(sql) > 0;
        }

        public bool Insert(Orders model)
        {
            string sql = @"INSERT INTO [Orders]
                   ([OrderDate], [CustomerID], [Ifpaid])
                   VALUES (@OrderDate, @CustomerID, @Ifpaid)";

            dbContext.AddParameter("@OrderDate", model.OrderDate);
            dbContext.AddParameter("@CustomerID", model.CustomerID);
            dbContext.AddParameter("@Ifpaid", model.Ifpaid);

            if (dbContext.Datachange(sql) == 0)
            {
                return false;
            }

            model.Ordersid = Convert.ToInt32(
                dbContext.GetValue("SELECT @@IDENTITY"));

            return true;
        }

        public Orders Select(string id)
        {
            string sql = "SELECT * FROM [Orders] WHERE [Ordersid] = @Ordersid";
            dbContext.AddParameter("@Ordersid", Convert.ToInt32(id));

            using (IDataReader reader = dbContext.select(sql))
            {
                if (reader.Read())
                {
                    return uOWModelCreator.OrderCreator.CreateModel(reader);
                }
                return null;
            }
        }

        public List<Orders> SelectAll()
        {
            string sql = "SELECT * FROM Orders";
            List<Orders> orders = new List<Orders>();
            using (IDataReader reader = dbContext.select(sql))
            {
                while (reader.Read())
                {
                    Orders order = uOWModelCreator.OrderCreator.CreateModel(reader);
                    orders.Add(order);
                }
            }
            return orders;
        }

        public bool Update(Orders model)
        {
            string sql = @"UPDATE [Orders]
                   SET [OrderDate] = @OrderDate,
                       [CustomerID] = @CustomerID,
                       [Ifpaid] = @Ifpaid
                   WHERE [Ordersid] = @Ordersid";

            dbContext.AddParameter("@OrderDate", model.OrderDate);
            dbContext.AddParameter("@CustomerID", model.CustomerID);
            dbContext.AddParameter("@Ifpaid", model.Ifpaid);
            dbContext.AddParameter("@Ordersid", model.Ordersid);

            return dbContext.Datachange(sql) > 0;
        }
        public Orders SelectActiveOrder(string customerId)
        {
            string sql = @"SELECT TOP 1 *
                   FROM [Orders]
                   WHERE [CustomerID] = @CustomerID
                   AND [Ifpaid] = False
                   ORDER BY [Ordersid] DESC";

            dbContext.AddParameter("@CustomerID", customerId);

            using (IDataReader reader = dbContext.select(sql))
            {
                if (reader.Read())
                {
                    return uOWModelCreator.OrderCreator.CreateModel(reader);
                }

                return null;
            }
        }
    }
}

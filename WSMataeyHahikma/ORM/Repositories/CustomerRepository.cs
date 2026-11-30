
using System.Data;
using ModelsMH.Models;
using WSMataeyHahikma.ORM.Creators;
using ModelsMH;
using ModelsMH.Models;
using System.Collections.Generic;

namespace WSMataeyHahikma.ORM.Repositories


{
    public class CustomerRepository : Repository, IRepository<Customer>
    {
        public CustomerRepository(DBContext dbContext,UOWModelCreator uOWModelCreator) : base(dbContext, uOWModelCreator)
        {

        }
        public bool Delete(string id)
        {
            string sql = $"DELETE FROM Customers WHERE Id = {id}";
            return dbContext.Datachange(sql)>0;
        }


        public bool Insert(Customer customer)
        {
            string sql = @"INSERT INTO Customer
               (Customerid, CustomerName, CustomerLastName,
                CustomerEmail, CustomerPassword, CustomerTel,
                CustomerCity)
               VALUES
               (@Customerid, @CustomerName, @CustomerLastName,
                @CustomerEmail, @CustomerPassword, @CustomerTel,
                @CustomerCity)";


            dbContext.AddParameter("@Customerid", customer.CustomerID);
            dbContext.AddParameter("@CustomerName", customer.CustomerName);
            dbContext.AddParameter("@CustomerLastName", customer.CustomerLastName);
            dbContext.AddParameter("@CustomerEmail", customer.CustomerEmail);
            dbContext.AddParameter("@CustomerPassword", customer.CustomerPassword);
            dbContext.AddParameter("@CustomerTel", customer.CustomerTel);
            dbContext.AddParameter("@CustomerCity", customer.CustomerCity);

                 return dbContext.Datachange(sql) > 0;


        }

        public Customer Select(string id)
        {
            string sql = "Select * from Customer where Customerid=@Customerid";
            dbContext.AddParameter("@Customerid", id);
            using (IDataReader reader = dbContext.select(sql))
            {
                reader.Read();
                return uOWModelCreator.CustomerCreator.CreateModel(reader);
            }
        }

        public List<Customer> SelectAll()
        {
            string sql = "Select * from Customer";
            List<Customer> customers = new List<Customer>();
            using (IDataReader reader = dbContext.select(sql))
            {
                while (reader.Read())
                {
                    customers.Add(uOWModelCreator.CustomerCreator.CreateModel(reader));
                }
            }
            return customers;

        }

        public bool Update( Customer model)
        {
            string sql = $@"update Customer set CustomerName=@CustomerName,
                        CustomerLastName=@CustomerLastName,
                            CustomerEmail=@CustomerEmail,
                        CustomerAdress=@CustomerAdress,
                        CustomerPassword=@CustomerPassword,
                          CustomerTel=@CustomerTel,
                           CustomerCity=@CustomerCity
                             where Customerid=@Customerid";
            dbContext.AddParameter("@Customerid", model.CustomerID);
            dbContext.AddParameter("@CustomerName", model.CustomerName);
            dbContext.AddParameter("@CustomerLastName", model.CustomerLastName);
            dbContext.AddParameter("@CustomerEmail", model.CustomerEmail);
            dbContext.AddParameter("@CustomerTel", model.CustomerTel);
            dbContext.AddParameter("@CustomerCity", model.CustomerCity);

            return dbContext.Datachange(sql) > 0;





        }
        public string Login(string email, string password)
        {
            string sql = @"SELECT Customerid FROM Customer
                   WHERE CustomerEmail=@CustomerEmail
                   AND CustomerPassword=@CustomerPassword";

            dbContext.AddParameter("@CustomerEmail", email);
            dbContext.AddParameter("@CustomerPassword", password);

            using (IDataReader reader = dbContext.select(sql))
            {
                if (reader.Read())
                {
                    return Convert.ToString(reader["Customerid"]);
                }

                return null;
            }
        }



    }
}

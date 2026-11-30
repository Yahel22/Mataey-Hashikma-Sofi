using System.Data;
using ModelsMH.Models;
using WSMataeyHahikma.ORM.Creators;




namespace WSMataeyHahikma.ORM.Repositories
{
    public class PaymentRepository : Repository, IRepository<Payment>
    {
        public PaymentRepository(DBContext dbContext, UOWModelCreator uOWModelCreator) : base(dbContext, uOWModelCreator)
        {

        }
        public bool Delete(string id)
        {
            string sql = $"DELETE FROM Payment WHERE Paymentid = {id}";
            return dbContext.Datachange(sql) > 0;
        }

        public bool Insert(Payment model)
        {
            string sql = $@"INSERT INTO Payment (Paymentid, PaymentType, PaymentAmount, PaymentDate, Customerid)
                            VALUES (@Paymentid, @PaymentType, @PaymentAmount, @PaymentDate, @Customerid)";
            dbContext.AddParameter("@Paymentid", model.Paymentid);
            dbContext.AddParameter("@Customerid", model.Customerid);
            dbContext.AddParameter("@Card Numer", model.CardNumber);
            dbContext.AddParameter("@CVV",model.CVV);

            return dbContext.Datachange(sql) > 0;
        }

        public Payment Select(string id)
        {
            throw new NotImplementedException();
        }

        public List<Payment> SelectAll()
        {
            throw new NotImplementedException();
        }

        public bool Update(Payment model)
        {
            throw new NotImplementedException();
        }
    }
}

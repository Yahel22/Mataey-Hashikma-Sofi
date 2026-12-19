using System.Data;
using ModelsMH.Models;

namespace WSMataeyHahikma.ORM.Creators
{
    public class PaymentCreator : IModelCreator<Payment>
    {
        public Payment CreateModel(IDataReader dataReader)
        {
            Payment payment = new Payment()
            {
                Paymentid = Convert.ToInt32(dataReader["PaymentID"]),
                Customerid = Convert.ToString(dataReader["CustomerID"]),
                AmountToPay = Convert.ToInt32(dataReader["Amount to pay"]),
                CardNumber = Convert.ToString(dataReader["Card Number"]),
                ExpirationDate = Convert.ToDateTime(dataReader["Expiration Date"]),
                CVV = Convert.ToString(dataReader["CVV"])

            };
            return payment;

        }
    }
}

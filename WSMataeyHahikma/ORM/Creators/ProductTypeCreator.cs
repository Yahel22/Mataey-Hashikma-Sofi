
using System.Data;
using ModelsMH.Models;
namespace WSMataeyHahikma.ORM.Creators
{
    public class ProductTypeCreator : IModelCreator<Products_Type>
    {
        Products_Type IModelCreator<Products_Type>.CreateModel(IDataReader dataReader)
        {
            Products_Type products_Type = new Products_Type()
            {
                Typeid = Convert.ToInt32(dataReader["ProductTypeID"]),
                Typename = Convert.ToString(dataReader["ProductTypeName"])
            };
            return products_Type;


        }

    }
}
   

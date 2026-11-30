using System;
using System.Data;
using ModelsMH;

namespace WSMataeyHahikma.ORM.Creators
{
    public class CityCrator : IModelCreator<City>
    {
        public City CreateModel(IDataReader dataReader)
        {
            City city = new City();

            city.CityID = Convert.ToInt32(dataReader["CityID"]);
            city.CityName = dataReader["CityName"].ToString();

            return city;
        }
    }
}
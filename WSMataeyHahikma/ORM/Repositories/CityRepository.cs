
using System.Data;
using ModelsMH;
using WSMataeyHahikma.ORM.Creators;




namespace WSMataeyHahikma.ORM.Repositories
{
    public class CityRepository : Repository, IRepository<City>
    {
        public CityRepository(DBContext dbContext, UOWModelCreator uOWModelCreator) : base(dbContext, uOWModelCreator)
        {
        }
        public bool Delete(string id)
        {
            string sql = $"DELETE FROM City WHERE CityID = {id}";
            return dbContext.Datachange(sql) > 0;
        }

        public bool Insert(City model)
        {
            string sql = $"INSERT INTO City (CityName) VALUES ('{model.CityName}')";
            return dbContext.Datachange(sql) > 0;

        }

        public City Select(string id)
        {
            string sql = "SELECT * FROM City WHERE CityID = @CityID";
            dbContext.AddParameter("@CityID", id);

            using (IDataReader reader = dbContext.select(sql))
            {
                reader.Read();
                return uOWModelCreator.CityCreator.CreateModel(reader);
            }
        }


        public List<City> SelectAll()
        {
            string sql = "SELECT * FROM City";
            List<City> cities = new List<City>();
            using (IDataReader reader = dbContext.select(sql))
            {
                while (reader.Read())
                {
                    City city = uOWModelCreator.CityCreator.CreateModel(reader);
                    cities.Add(city);
                }
            }
            return cities;
        }

        public bool Update(City model)
        {
            string sql = $"UPDATE City SET CityName = @CityName WHERE CityID = @CityID";
            dbContext.AddParameter("@CityName", model.CityName);
            dbContext.AddParameter("@CityID", model.CityID);
            return dbContext.Datachange(sql) > 0;
        }
    }
        
}

using WSMataeyHahikma.ORM.Creators;

namespace WSMataeyHahikma.ORM.Repositories
{
    public class Repository
    {
        protected DBContext dbContext;
        protected UOWModelCreator uOWModelCreator;

        public Repository(DBContext dbContext,UOWModelCreator modelCreator)
        {
            this.dbContext = dbContext;
            this.uOWModelCreator = modelCreator;
        }
    }
}

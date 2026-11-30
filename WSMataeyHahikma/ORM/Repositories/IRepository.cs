namespace WSMataeyHahikma.ORM.Repositories
{
    public interface IRepository<T>
    {
        bool Delete(string id );
        bool Insert(T model);//create
        bool Update(T model);
        T Select(string id);
       List<T> SelectAll();



    }
}

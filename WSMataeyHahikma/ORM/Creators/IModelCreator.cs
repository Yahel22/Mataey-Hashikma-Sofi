using System.Data;

namespace WSMataeyHahikma.ORM.Creators
{
    public interface IModelCreator<T>
    {
        T CreateModel(IDataReader dataReader);


    }
}

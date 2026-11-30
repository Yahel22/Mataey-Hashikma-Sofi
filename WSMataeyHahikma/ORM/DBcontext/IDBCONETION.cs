using System.Data;

namespace WSMataeyHahikma.ORM
{
    public interface IDBCONETION
    {
        void OpenConnection();
        void CloseConnection();

        IDataReader select(string sql);

        int Datachange(string sql); 


        void openTransaction();

        void commit();

        void rollback();

        void closeTransaction();









    }
}

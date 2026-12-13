using System.Data;
using System.Data.OleDb;


namespace WSMataeyHahikma.ORM
{
    public class DBContext : IDBCONETION
    {
        OleDbConnection connection;
        OleDbCommand command;
        OleDbDataReader reader;
        OleDbTransaction transaction;

        public DBContext()
        {
            this.connection = new OleDbConnection();
            this.connection.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""C:\Handasat Tohna\מטעי השקמה יב\Mataey Hashikma\WSMataeyHahikma\AppData\mataeyhashikma.accdb""";
            this.command = new OleDbCommand();
            this.command.Connection = this.connection;
        }
        public void CloseConnection()
        {
            this.connection.Close();
        }

        public void CloseTransaction()
        {
            if(this.transaction != null)
            {
                this.transaction.Dispose();
                
            }
        }

        public void commit()        {
           this.transaction.Commit();

        }

        public int Datachange(string sql)
        {
            this.command.CommandText = sql;
            int records = this.command.ExecuteNonQuery();
            this.command.Parameters.Clear();
            return records;
        }




        public void OpenConnection()
        {
            this.connection.Open();
        }

        public void openTransaction()
        {
            this.transaction = this.connection.BeginTransaction();
            this.command.Transaction = this.transaction;
        }

        public void closeTransaction()
        {
            if (this.transaction != null)
            {
                this.command.Transaction = null;
                this.transaction.Dispose();
                this.transaction = null;
            }
        }

        public void rollback()
        {
            this.transaction.Rollback();
        }

        public IDataReader select(string sql)
        {
            this.command.CommandText = sql;
            IDataReader dataReader = this.command.ExecuteReader();
            this.command.Parameters.Clear();
            return dataReader;
        }

        public void AddParameter(string parameterName, object value)
        {
            this.command.Parameters.Add(new OleDbParameter( parameterName, value));
        }
        public object GetValue(string sql)
        {
            this.command.CommandText = sql;
            object value = this.command.ExecuteScalar();
            this.command.Parameters.Clear();
            return value;
        }


    }
}

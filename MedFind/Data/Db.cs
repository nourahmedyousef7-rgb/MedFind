// Data/Db.cs  - Kareem (Member 1)
// Every screen talks to the database only through this class (full code in the handoff, section 7)
using System;
using System.Data;
using System.Data.SqlClient;

namespace MedFind
{
    public static class Db
    {
        // "localhost" by default; a member whose SQL Server is different puts its name
        // in server.txt next to the .exe (bin\Debug, ignored by Git)
        public static readonly string ConnStr = "";

        // SELECT: returns the rows (empty table if none)
        public static DataTable Query(string sql, params SqlParameter[] ps)
        {
            throw new NotImplementedException();
        }

        // INSERT, UPDATE, DELETE: returns the number of rows affected
        public static int Execute(string sql, params SqlParameter[] ps)
        {
            throw new NotImplementedException();
        }

        // One value (COUNT, SUM, OUTPUT INSERTED.id)
        public static object Scalar(string sql, params SqlParameter[] ps)
        {
            throw new NotImplementedException();
        }

        // Inside a transaction: same connection and transaction for every statement
        public static int Execute(SqlConnection con, SqlTransaction tx,
                                  string sql, params SqlParameter[] ps)
        {
            throw new NotImplementedException();
        }

        // Parameter helper: null becomes DBNull
        public static SqlParameter P(string name, object value)
        {
            throw new NotImplementedException();
        }
    }
}

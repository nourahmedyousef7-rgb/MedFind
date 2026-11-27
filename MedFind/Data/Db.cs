// Data/Db.cs  - every screen talks to the database only through this class
using System;
using System.Data;
using System.Data.SqlClient;

namespace MedFind
{
    public static class Db
    {
        // Server name: "localhost" by default; a member whose SQL Server is different
        // puts their server name in server.txt (in bin\Debug, ignored by Git)
        static readonly string Server =
            System.IO.File.Exists("server.txt")
                ? System.IO.File.ReadAllText("server.txt").Trim()
                : "localhost";

        public static readonly string ConnStr =
            $"Server={Server};Database=MedFind;Integrated Security=True;";

        public static DataTable Query(string sql, params SqlParameter[] ps)
        {
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                var table = new DataTable();
                new SqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }

        public static int Execute(string sql, params SqlParameter[] ps)
        {
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                con.Open();
                return cmd.ExecuteNonQuery();      // number of rows affected
            }
        }

        public static object Scalar(string sql, params SqlParameter[] ps)
        {
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        // Used inside a transaction: same connection and transaction for every statement
        public static int Execute(SqlConnection con, SqlTransaction tx,
                                  string sql, params SqlParameter[] ps)
        {
            using (var cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(SqlConnection con, SqlTransaction tx,
                            string sql, params SqlParameter[] ps)
        {
            using (var cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteScalar();
            }
        }

        // Db.cs: runs several statements as one transaction.
        // work returns true to commit, false to roll back; any error also rolls back.
        public static bool InTransaction(Func<SqlConnection, SqlTransaction, bool> work)
        {
            using (var con = new SqlConnection(ConnStr))
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        if (work(con, tx)) { tx.Commit(); return true; }
                        tx.Rollback();
                        return false;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }   
    }
}
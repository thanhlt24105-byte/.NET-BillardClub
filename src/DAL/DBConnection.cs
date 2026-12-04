using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public static class DBConnection
    {
        public static SqlConnection Create()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["BilliardsDB"].ConnectionString);
        }

        // Mô hình ngắt kết nối: SqlDataAdapter tự mở/đóng kết nối khi Fill
        public static DataTable Query(string sql, params SqlParameter[] ps)
        {
            using (var cn = Create())
            using (var da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddRange(ps);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void InTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            using (var cn = Create())
            {
                cn.Open();
                using (var tran = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        work(cn, tran);
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public static SqlCommand Command(SqlConnection cn, SqlTransaction tran, string sql, params SqlParameter[] ps)
        {
            var cmd = new SqlCommand(sql, cn, tran);
            cmd.Parameters.AddRange(ps);
            return cmd;
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value);
        }
    }
}

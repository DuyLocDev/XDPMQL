using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

// Lop DAL: noi duy nhat lam viec voi SQL Server
namespace QuanLyKhoVPP.DAL
{
    internal static class DataProvider
    {
        public static SqlConnection Open()
        {
            var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["Kho"].ConnectionString);
            cn.Open();
            return cn;
        }

        public static SqlCommand Command(SqlConnection cn, SqlTransaction tx, string proc, params object[] args)
        {
            var cmd = new SqlCommand(proc, cn, tx);
            cmd.CommandType = CommandType.StoredProcedure;
            for (int i = 0; i < args.Length; i += 2)
                cmd.Parameters.AddWithValue((string)args[i], args[i + 1] ?? DBNull.Value);
            return cmd;
        }

        public static DataSet Query(string proc, params object[] args)
        {
            using (var cn = Open())
            using (var da = new SqlDataAdapter(Command(cn, null, proc, args)))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public static DataTable Table(string proc, params object[] args)
        {
            return Query(proc, args).Tables[0];
        }

        public static void Exec(string proc, params object[] args)
        {
            using (var cn = Open())
                Command(cn, null, proc, args).ExecuteNonQuery();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
namespace DAL
{
    public class Connect
    {

        SqlConnection conn = new SqlConnection(
    @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLySinhVien;Integrated Security=True;TrustServerCertificate=True");
        SqlCommand cmd;
        public DataTable LoadData(string sql)
        {
            using(SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable(); 
                da.Fill(dt);
                return dt;
            }
        }
        public void ExecuteNonQuery(SqlCommand cmd)
        {
            cmd.Connection = conn;
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

    }
}

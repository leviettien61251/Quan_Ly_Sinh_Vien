using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class Nganh_DAL : Connect
    {
        // Lấy toàn bộ dữ liệu ngành
        public DataTable Load()
        {
            return LoadData(@"SELECT MaNganh, TenNganh, LienHe, MaKhoa FROM Nganh");
        }

        // Thêm ngành mới
        public void Insert(Nganh_DTO nganh)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO Nganh (MaNganh, TenNganh, LienHe, MaKhoa)
                                              VALUES (@MaNganh, @TenNganh, @LienHe, @MaKhoa)");
            cmd.Parameters.AddWithValue("@MaNganh", nganh.MaNganh);
            cmd.Parameters.AddWithValue("@TenNganh", nganh.TenNganh);
            cmd.Parameters.AddWithValue("@LienHe", string.IsNullOrEmpty(nganh.LienHe) ? (object)DBNull.Value : nganh.LienHe);
            cmd.Parameters.AddWithValue("@MaKhoa", nganh.MaKhoa);

            ExecuteNonQuery(cmd);
        }

        // Cập nhật ngành
        public void Update(Nganh_DTO nganh)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE Nganh 
                                              SET TenNganh = @TenNganh, LienHe = @LienHe, MaKhoa = @MaKhoa
                                              WHERE MaNganh = @MaNganh");
            cmd.Parameters.AddWithValue("@MaNganh", nganh.MaNganh);
            cmd.Parameters.AddWithValue("@TenNganh", nganh.TenNganh);
            cmd.Parameters.AddWithValue("@LienHe", string.IsNullOrEmpty(nganh.LienHe) ? (object)DBNull.Value : nganh.LienHe);
            cmd.Parameters.AddWithValue("@MaKhoa", nganh.MaKhoa);

            ExecuteNonQuery(cmd);
        }

        // Xóa ngành theo mã
        public void Delete(string maNganh)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM Nganh WHERE MaNganh = @MaNganh");
            cmd.Parameters.AddWithValue("@MaNganh", maNganh);

            ExecuteNonQuery(cmd);
        }
    }
}
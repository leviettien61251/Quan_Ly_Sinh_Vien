using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class Khoa_DAL : Connect
    {
        // Lấy toàn bộ dữ liệu khoa
        public DataTable Load()
        {
            return LoadData(@"SELECT MaKhoa, TenKhoa, LienHe FROM Khoa");
        }

        // Thêm khoa mới
        public void Insert(Khoa_DTO khoa)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO Khoa (MaKhoa, TenKhoa, LienHe)
                                              VALUES (@MaKhoa, @TenKhoa, @LienHe)");
            cmd.Parameters.AddWithValue("@MaKhoa", khoa.MaKhoa);
            cmd.Parameters.AddWithValue("@TenKhoa", khoa.TenKhoa);
            cmd.Parameters.AddWithValue("@LienHe", string.IsNullOrEmpty(khoa.LienHe) ? (object)DBNull.Value : khoa.LienHe);

            ExecuteNonQuery(cmd);
        }

        // Cập nhật khoa
        public void Update(Khoa_DTO khoa)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE Khoa 
                                              SET TenKhoa = @TenKhoa, LienHe = @LienHe
                                              WHERE MaKhoa = @MaKhoa");
            cmd.Parameters.AddWithValue("@MaKhoa", khoa.MaKhoa);
            cmd.Parameters.AddWithValue("@TenKhoa", khoa.TenKhoa);
            cmd.Parameters.AddWithValue("@LienHe", string.IsNullOrEmpty(khoa.LienHe) ? (object)DBNull.Value : khoa.LienHe);

            ExecuteNonQuery(cmd);
        }

        // Xóa khoa theo mã
        public void Delete(string maKhoa)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM Khoa WHERE MaKhoa = @MaKhoa");
            cmd.Parameters.AddWithValue("@MaKhoa", maKhoa);

            ExecuteNonQuery(cmd);
        }
    }
}
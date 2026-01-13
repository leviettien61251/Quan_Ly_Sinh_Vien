using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class Lop_DAL : Connect
    {
        // Lấy toàn bộ dữ liệu
        public DataTable Load()
        {
            return LoadData(@"SELECT MaLop, TenLop, LienHe, MaNganh FROM Lop");
        }

        // Thêm lớp mới
        public bool Insert(Lop_DTO lop)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO Lop (MaLop, TenLop, LienHe, MaNganh)
                                          VALUES (@MaLop, @TenLop, @LienHe, @MaNganh)");
                cmd.Parameters.AddWithValue("@MaLop", lop.MaLop);
                cmd.Parameters.AddWithValue("@TenLop", lop.TenLop);
                cmd.Parameters.AddWithValue("@LienHe", string.IsNullOrEmpty(lop.LienHe) ? (object)DBNull.Value : lop.LienHe);
                cmd.Parameters.AddWithValue("@MaNganh", lop.MaNganh);

                ExecuteNonQuery(cmd);
                return true; // thêm thành công
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // lỗi trùng khóa chính
                {
                    return false;
                }
                throw;
            }
        }

        // Cập nhật lớp
        public void Update(Lop_DTO lop)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE Lop 
                                              SET TenLop = @TenLop, LienHe = @LienHe, MaNganh = @MaNganh 
                                              WHERE MaLop = @MaLop");
            cmd.Parameters.AddWithValue("@MaLop", lop.MaLop);
            cmd.Parameters.AddWithValue("@TenLop", lop.TenLop);
            cmd.Parameters.AddWithValue("@LienHe", string.IsNullOrEmpty(lop.LienHe) ? (object)DBNull.Value : lop.LienHe);
            cmd.Parameters.AddWithValue("@MaNganh", lop.MaNganh);

            ExecuteNonQuery(cmd);
        }

        // Xóa lớp
        public void Delete(string maLop)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM Lop WHERE MaLop = @MaLop");
            cmd.Parameters.AddWithValue("@MaLop", maLop);

            ExecuteNonQuery(cmd);
        }
    }
}
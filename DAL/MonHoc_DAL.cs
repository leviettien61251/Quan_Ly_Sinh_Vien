using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class MonHoc_DAL : Connect
    {
        // Lấy toàn bộ dữ liệu môn học
        public DataTable Load()
        {
            return LoadData(@"SELECT MaMonHoc, TenMonHoc FROM MonHoc");
        }

        // Thêm môn học mới
        public void Insert(MonHoc_DTO mh)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO MonHoc (MaMonHoc, TenMonHoc)
                                              VALUES (@MaMonHoc, @TenMonHoc)");
            cmd.Parameters.AddWithValue("@MaMonHoc", mh.MaMonHoc);
            cmd.Parameters.AddWithValue("@TenMonHoc", mh.TenMonHoc);

            ExecuteNonQuery(cmd);
        }

        // Cập nhật môn học
        public void Update(MonHoc_DTO mh)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE MonHoc 
                                              SET TenMonHoc = @TenMonHoc
                                              WHERE MaMonHoc = @MaMonHoc");
            cmd.Parameters.AddWithValue("@MaMonHoc", mh.MaMonHoc);
            cmd.Parameters.AddWithValue("@TenMonHoc", mh.TenMonHoc);

            ExecuteNonQuery(cmd);
        }

        // Xóa môn học theo mã
        public void Delete(string maMonHoc)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM MonHoc WHERE MaMonHoc = @MaMonHoc");
            cmd.Parameters.AddWithValue("@MaMonHoc", maMonHoc);

            ExecuteNonQuery(cmd);
        }
    }
}
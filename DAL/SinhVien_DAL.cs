using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class SinhVien_DAL : Connect
    {
        // Lấy toàn bộ dữ liệu sinh viên
        public DataTable Load()
        {
            return LoadData(@"SELECT MaSv, Ten, GioiTinh, NgaySinh, SDT, MaLop FROM SinhVien");
        }

        // Thêm sinh viên mới
        public void Insert(SinhVien_DTO sv)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO SinhVien (MaSv, Ten, GioiTinh, NgaySinh, SDT, MaLop)
                                              VALUES (@MaSv, @Ten, @GioiTinh, @NgaySinh, @SDT, @MaLop)");
            cmd.Parameters.AddWithValue("@MaSv", sv.MaSv);
            cmd.Parameters.AddWithValue("@Ten", sv.Ten);
            cmd.Parameters.AddWithValue("@GioiTinh", sv.GioiTinh);
            cmd.Parameters.AddWithValue("@NgaySinh", sv.NgaySinh);
            cmd.Parameters.AddWithValue("@SDT", sv.SDT);
            cmd.Parameters.AddWithValue("@MaLop", sv.MaLop);

            ExecuteNonQuery(cmd);
        }

        // Cập nhật thông tin sinh viên
        public void Update(SinhVien_DTO sv)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE SinhVien 
                                              SET Ten = @Ten, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, SDT = @SDT, MaLop = @MaLop
                                              WHERE MaSv = @MaSv");
            cmd.Parameters.AddWithValue("@MaSv", sv.MaSv);
            cmd.Parameters.AddWithValue("@Ten", sv.Ten);
            cmd.Parameters.AddWithValue("@GioiTinh", sv.GioiTinh);
            cmd.Parameters.AddWithValue("@NgaySinh", sv.NgaySinh);
            cmd.Parameters.AddWithValue("@SDT", sv.SDT);
            cmd.Parameters.AddWithValue("@MaLop", sv.MaLop);

            ExecuteNonQuery(cmd);
        }

        // Xóa sinh viên theo mã
        public void Delete(string maSv)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM SinhVien WHERE MaSv = @MaSv");
            cmd.Parameters.AddWithValue("@MaSv", maSv);

            ExecuteNonQuery(cmd);
        }
    }
}
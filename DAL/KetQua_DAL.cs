using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class KetQua_DAL : Connect
    {
        // Lấy toàn bộ dữ liệu kết quả
        public DataTable Load()
        {
            return LoadData(@"SELECT MaSv, MaMonHoc, LanThi, Diem, NgayNhapDiem FROM KetQua");
        }

        // Thêm kết quả mới
        public void Insert(KetQua_DTO kq)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO KetQua (MaSv, MaMonHoc, LanThi, Diem, NgayNhapDiem)
                                              VALUES (@MaSv, @MaMonHoc, @LanThi, @Diem, @NgayNhapDiem)");
            cmd.Parameters.AddWithValue("@MaSv", kq.MaSv);
            cmd.Parameters.AddWithValue("@MaMonHoc", kq.MaMonHoc);
            cmd.Parameters.AddWithValue("@LanThi", kq.LanThi);
            cmd.Parameters.AddWithValue("@Diem", kq.Diem);
            cmd.Parameters.AddWithValue("@NgayNhapDiem", kq.NgayNhapDiem);

            ExecuteNonQuery(cmd);
        }

        // Cập nhật kết quả
        public void Update(KetQua_DTO kq)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE KetQua 
                                              SET Diem = @Diem, NgayNhapDiem = @NgayNhapDiem
                                              WHERE MaSv = @MaSv AND MaMonHoc = @MaMonHoc AND LanThi = @LanThi");
            cmd.Parameters.AddWithValue("@MaSv", kq.MaSv);
            cmd.Parameters.AddWithValue("@MaMonHoc", kq.MaMonHoc);
            cmd.Parameters.AddWithValue("@LanThi", kq.LanThi);
            cmd.Parameters.AddWithValue("@Diem", kq.Diem);
            cmd.Parameters.AddWithValue("@NgayNhapDiem", kq.NgayNhapDiem);

            ExecuteNonQuery(cmd);
        }

        // Xóa kết quả theo mã sinh viên, môn học và lần thi
        public void Delete(string maSv, string maMonHoc, string lanThi)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM KetQua 
                                              WHERE MaSv = @MaSv AND MaMonHoc = @MaMonHoc AND LanThi = @LanThi");
            cmd.Parameters.AddWithValue("@MaSv", maSv);
            cmd.Parameters.AddWithValue("@MaMonHoc", maMonHoc);
            cmd.Parameters.AddWithValue("@LanThi", lanThi);

            ExecuteNonQuery(cmd);
        }
    }
}
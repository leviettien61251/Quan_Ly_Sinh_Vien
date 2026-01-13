using System.Data;
using DTO;
using DAL;

namespace BUS
{
    public class SinhVien_BUS
    {
        SinhVien_DAL dal = new SinhVien_DAL();

        // Lấy toàn bộ dữ liệu sinh viên
        public DataTable Load()
        {
            return dal.Load();
        }

        // Thêm sinh viên mới
        public void Insert(SinhVien_DTO sv)
        {
            dal.Insert(sv);
        }

        // Cập nhật thông tin sinh viên
        public void Update(SinhVien_DTO sv)
        {
            dal.Update(sv);
        }

        // Xóa sinh viên theo mã
        public void Delete(string maSv)
        {
            dal.Delete(maSv);
        }
    }
}
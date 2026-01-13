using System.Data;
using DTO;
using DAL;

namespace BUS
{
    public class Khoa_BUS
    {
        Khoa_DAL dal = new Khoa_DAL();

        // Lấy toàn bộ dữ liệu khoa
        public DataTable Load()
        {
            return dal.Load();
        }

        // Thêm khoa mới
        public void Insert(Khoa_DTO khoa)
        {
            dal.Insert(khoa);
        }

        // Cập nhật khoa
        public void Update(Khoa_DTO khoa)
        {
            dal.Update(khoa);
        }

        // Xóa khoa theo mã
        public void Delete(string maKhoa)
        {
            dal.Delete(maKhoa);
        }
    }
}
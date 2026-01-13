using System.Data;
using DTO;
using DAL;

namespace BUS
{
    public class MonHoc_BUS
    {
        MonHoc_DAL dal = new MonHoc_DAL();

        // Lấy toàn bộ dữ liệu môn học
        public DataTable Load()
        {
            return dal.Load();
        }

        // Thêm môn học mới
        public void Insert(MonHoc_DTO mh)
        {
            dal.Insert(mh);
        }

        // Cập nhật môn học
        public void Update(MonHoc_DTO mh)
        {
            dal.Update(mh);
        }

        // Xóa môn học theo mã
        public void Delete(string maMonHoc)
        {
            dal.Delete(maMonHoc);
        }
    }
}
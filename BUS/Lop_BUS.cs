using System.Data;
using DTO;
using DAL;

namespace BUS
{
    public class Lop_BUS
    {
        Lop_DAL dal = new Lop_DAL();

        // Lấy toàn bộ dữ liệu lớp
        public DataTable Load()
        {
            return dal.Load();
        }

        // Thêm lớp mới
        public void Insert(Lop_DTO lop)
        {
              dal.Insert(lop);
        }

        // Cập nhật lớp
        public void Update(Lop_DTO lop)
        {
            dal.Update(lop);
        }

        // Xóa lớp theo mã
        public void Delete(string maLop)
        {
            dal.Delete(maLop);
        }


    }
}
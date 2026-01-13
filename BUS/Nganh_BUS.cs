using System.Data;
using DTO;
using DAL;

namespace BUS
{
    public class Nganh_BUS
    {
        Nganh_DAL dal = new Nganh_DAL();

        // Lấy toàn bộ dữ liệu ngành
        public DataTable Load()
        {
            return dal.Load();
        }

        // Thêm ngành mới
        public void Insert(Nganh_DTO ob)
        {
            dal.Insert(ob);
        }

        // Cập nhật ngành
        public void Update(Nganh_DTO ob)
        {
            dal.Update(ob);
        }

        // Xóa ngành theo mã
        public void Delete(string MaNganh)
        {
            dal.Delete(MaNganh);
        }
    }
}
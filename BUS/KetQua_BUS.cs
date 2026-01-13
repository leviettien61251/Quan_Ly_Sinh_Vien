using System.Data;
using DTO;
using DAL;

namespace BUS
{
    public class KetQua_BUS
    {
        KetQua_DAL dal = new KetQua_DAL();

        // Lấy toàn bộ dữ liệu kết quả
        public DataTable Load()
        {
            return dal.Load();
        }

        // Thêm kết quả mới
        public void Insert(KetQua_DTO kq)
        {
            dal.Insert(kq);
        }

        // Cập nhật kết quả
        public void Update(KetQua_DTO kq)
        {
            dal.Update(kq);
        }

        // Xóa kết quả theo mã SV, mã môn học và lần thi
        public void Delete(string maSv, string maMonHoc, string lanThi)
        {
            dal.Delete(maSv, maMonHoc, lanThi);
        }
    }
}
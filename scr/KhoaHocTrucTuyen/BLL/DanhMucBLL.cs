using System.Data;
using KhoaHocTrucTuyen.DAL;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.BLL
{
    public static class DanhMucBLL
    {
        public static DataTable LayDanhSach(bool chiHienThi)
        {
            return DanhMucDAL.LayDanhSach(chiHienThi);
        }

        public static DataRow LayTheoMa(int maDM)
        {
            return DanhMucDAL.LayTheoMa(maDM);
        }

        /// <summary>Thêm mới khi MaDM bằng 0, ngược lại là sửa. Trả về null nếu thành công.</summary>
        public static string Luu(DanhMuc dm)
        {
            dm.TenDM = dm.TenDM.Trim();
            if (dm.TenDM == "" || dm.TenDM.Length > 100 || dm.MoTa.Length > 300)
            {
                return "Tên danh mục có từ 1 đến 100 ký tự, mô tả không quá 300 ký tự.";
            }

            KetQuaGhi kq = dm.MaDM == 0 ? DanhMucDAL.Them(dm) : DanhMucDAL.Sua(dm);
            return kq == KetQuaGhi.ThanhCong ? null : "Tên danh mục này đã có.";
        }

        /// <summary>Trả về null nếu xóa được, ngược lại là lý do.</summary>
        public static string Xoa(int maDM)
        {
            return DanhMucDAL.Xoa(maDM) == KetQuaGhi.ThanhCong
                ? null : "Danh mục còn khóa học nên không thể xóa. Bạn có thể sửa và bỏ chọn Hiển thị.";
        }
    }
}

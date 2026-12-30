using System.Data;
using KhoaHocTrucTuyen.DAL;

namespace KhoaHocTrucTuyen.BLL
{
    public static class DanhGiaBLL
    {
        public static DataTable LayMoiNhat(int soDong)
        {
            return DanhGiaDAL.LayMoiNhat(soDong);
        }

        public static DataTable LayTheoKhoaHoc(int maKH)
        {
            return DanhGiaDAL.LayTheoKhoaHoc(maKH);
        }

        /// <summary>
        /// Lưu đánh giá; đã đánh giá trước đây thì cập nhật đánh giá cũ.
        /// Trả về null nếu thành công, ngược lại là lý do.
        /// </summary>
        public static string Luu(int maND, int maKH, int soSao, string nhanXet)
        {
            nhanXet = nhanXet.Trim();
            if (soSao < 1 || soSao > 5)
            {
                return "Số sao phải từ 1 đến 5.";
            }
            if (nhanXet.Length > 500)
            {
                return "Nhận xét không được dài quá 500 ký tự.";
            }
            if (!DangKyBLL.DaDangKy(maND, maKH))
            {
                return "Bạn cần đăng ký khóa học trước khi đánh giá.";
            }

            nhanXet = nhanXet == "" ? null : nhanXet;
            if (DanhGiaDAL.Sua(maND, maKH, soSao, nhanXet) == 0)
            {
                DanhGiaDAL.Them(maND, maKH, soSao, nhanXet);
            }
            return null;
        }
    }
}

using System;
using System.Data;
using KhoaHocTrucTuyen.DAL;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.BLL
{
    public static class DangKyBLL
    {
        private const string DaDangKyRoi = "Bạn đã đăng ký khóa học này rồi.";

        public static DataTable LayTheoHocVien(int maND)
        {
            return DangKyDAL.LayTheoHocVien(maND);
        }

        public static DataTable LayMoiNhat(int soDong)
        {
            return DangKyDAL.LayMoiNhat(soDong);
        }

        public static DataTable LayDanhSach(string tuKhoa, string trangThai)
        {
            return DangKyDAL.LayDanhSach(TuKhoa.TaoMauLike(tuKhoa), trangThai);
        }

        /// <summary>Học viên có lượt đăng ký chưa hủy, tức là được học và được đánh giá.</summary>
        public static bool DaDangKy(int maND, int maKH)
        {
            string trangThai = DangKyDAL.LayTrangThai(maND, maKH);
            return trangThai != null && trangThai != TrangThaiDangKy.DaHuy;
        }

        /// <summary>Đăng ký khóa học. Trả về null nếu thành công, ngược lại là lý do.</summary>
        public static string DangKy(int maND, int maKH)
        {
            if (!KhoaHocBLL.DangMo(KhoaHocBLL.LayTheoMa(maKH)))
            {
                return "Khóa học đã đóng.";
            }

            switch (DangKyDAL.LayTrangThai(maND, maKH))
            {
                case null:
                    return DangKyDAL.Them(maND, maKH) == KetQuaGhi.ThanhCong ? null : DaDangKyRoi;
                case TrangThaiDangKy.DaHuy:
                    DangKyDAL.DangKyLai(maND, maKH);
                    return null;
                default:
                    return DaDangKyRoi;
            }
        }

        /// <summary>Hủy khóa học đang học. Trả về null nếu thành công, ngược lại là lý do.</summary>
        public static string Huy(int maND, int maKH)
        {
            return DangKyDAL.Huy(maND, maKH) > 0 ? null : "Chỉ hủy được khóa học đang học.";
        }

        /// <summary>Quản trị viên đổi trạng thái. Trả về null nếu thành công, ngược lại là lý do.</summary>
        public static string DoiTrangThai(int maDK, string trangThai)
        {
            if (Array.IndexOf(TrangThaiDangKy.TatCa, trangThai) < 0)
            {
                return "Trạng thái không hợp lệ.";
            }
            DangKyDAL.DoiTrangThai(maDK, trangThai);
            return null;
        }
    }
}

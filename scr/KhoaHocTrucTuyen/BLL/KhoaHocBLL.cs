using System;
using System.Data;
using KhoaHocTrucTuyen.DAL;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.BLL
{
    public static class KhoaHocBLL
    {
        /// <summary>Tìm các khóa học đang mở. Từ khóa rỗng và điều kiện null thì lấy tất cả.</summary>
        public static DataTable TimKiem(string tuKhoa, int? maDM, string trinhDo)
        {
            return KhoaHocDAL.TimKiem(TuKhoa.TaoMauLike(tuKhoa), maDM, trinhDo);
        }

        public static DataTable LayTatCa(string tuKhoa)
        {
            return KhoaHocDAL.LayTatCa(TuKhoa.TaoMauLike(tuKhoa));
        }

        /// <summary>Một khóa học, kể cả đang ẩn; null nếu không có.</summary>
        public static DataRow LayTheoMa(int maKH)
        {
            return KhoaHocDAL.LayTheoMa(maKH);
        }

        /// <summary>Khóa học chỉ mở khi cả khóa học và danh mục của nó đều đang hiển thị.</summary>
        public static bool DangMo(DataRow khoaHoc)
        {
            return khoaHoc != null && (bool)khoaHoc["TrangThai"] && (bool)khoaHoc["TrangThaiDM"];
        }

        /// <summary>Thêm mới khi MaKH bằng 0, ngược lại là sửa. Trả về null nếu thành công.</summary>
        public static string Luu(KhoaHoc kh)
        {
            kh.TenKH = kh.TenKH.Trim();
            if (kh.TenKH == "" || kh.TenKH.Length > 200)
            {
                return "Tên khóa học phải có từ 1 đến 200 ký tự.";
            }
            if (kh.MoTaNgan.Length > 500)
            {
                return "Mô tả ngắn không được dài quá 500 ký tự.";
            }
            if (Array.IndexOf(KhoaHoc.CacTrinhDo, kh.TrinhDo) < 0)
            {
                return "Trình độ không hợp lệ.";
            }
            if (kh.HocPhi < 0 || kh.ThoiLuongGio <= 0)
            {
                return "Học phí không được âm và thời lượng phải lớn hơn 0.";
            }

            // Khóa ngoại chỉ bảo đảm người này tồn tại, không bảo đảm là giảng viên.
            if (!NguoiDungDAL.LaGiangVien(kh.MaGiangVien))
            {
                return "Người phụ trách phải là giảng viên.";
            }

            KetQuaGhi kq = kh.MaKH == 0 ? KhoaHocDAL.Them(kh) : KhoaHocDAL.Sua(kh);
            return kq == KetQuaGhi.ThanhCong ? null : "Danh mục đã chọn không còn tồn tại.";
        }

        /// <summary>Trả về null nếu xóa được, ngược lại là lý do.</summary>
        public static string Xoa(int maKH)
        {
            return KhoaHocDAL.Xoa(maKH) == KetQuaGhi.ThanhCong
                ? null : "Khóa học đã có người đăng ký nên không thể xóa. Bạn hãy bấm Ẩn.";
        }

        public static void DoiTrangThai(int maKH)
        {
            KhoaHocDAL.DoiTrangThai(maKH);
        }
    }
}

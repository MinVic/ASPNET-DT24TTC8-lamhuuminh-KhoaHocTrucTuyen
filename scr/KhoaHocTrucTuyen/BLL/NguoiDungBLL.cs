using System;
using System.Data;
using KhoaHocTrucTuyen.DAL;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.BLL
{
    public static class NguoiDungBLL
    {
        public const int DoDaiMatKhauToiThieu = 8;

        /// <summary>
        /// Kiểm tra đăng nhập. Trả về người dùng nếu hợp lệ;
        /// ngược lại trả về null và lý do trong tham số loi.
        /// </summary>
        public static NguoiDung DangNhap(string tenDangNhap, string matKhau, out string loi)
        {
            NguoiDung nd = NguoiDungDAL.LayTheoTenDangNhap(tenDangNhap.Trim());

            // Không cho biết tên đăng nhập hay mật khẩu bị sai.
            if (nd == null || !MatKhau.KiemTra(matKhau, nd.MatKhauHash))
            {
                loi = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return null;
            }

            if (!nd.TrangThai)
            {
                loi = "Tài khoản đang bị khóa. Vui lòng liên hệ quản trị viên.";
                return null;
            }

            if (nd.VaiTro != VaiTro.Admin && nd.VaiTro != VaiTro.HocVien)
            {
                loi = "Tài khoản này không có quyền đăng nhập vào website.";
                return null;
            }

            loi = null;
            return nd;
        }

        /// <summary>Đăng ký tài khoản học viên. Trả về null nếu thành công, ngược lại là thông báo lỗi.</summary>
        public static string DangKy(NguoiDung nd, string matKhau)
        {
            string loi = ChuanHoaHoSo(nd) ?? KiemTraMatKhauMoi(matKhau);
            if (loi != null)
            {
                return loi;
            }
            if (NguoiDungDAL.TonTaiEmail(nd.Email))
            {
                return "Email này đã được dùng cho tài khoản khác.";
            }

            nd.VaiTro = VaiTro.HocVien;   // người tự đăng ký luôn là học viên
            return Them(nd, matKhau);
        }

        /// <summary>
        /// Thêm giảng viên để gắn với khóa học. Giảng viên không đăng nhập,
        /// nên mật khẩu là chuỗi ngẫu nhiên không ai biết.
        /// </summary>
        public static string ThemGiangVien(NguoiDung nd)
        {
            string loi = ChuanHoaHoSo(nd);
            if (loi != null)
            {
                return loi;
            }

            nd.VaiTro = VaiTro.GiangVien;
            return Them(nd, Guid.NewGuid().ToString());
        }

        /// <summary>Sửa họ tên, email, số điện thoại. Trả về null nếu thành công.</summary>
        public static string SuaHoSo(NguoiDung nd)
        {
            string loi = ChuanHoaHoSo(nd);
            if (loi != null)
            {
                return loi;
            }
            return NguoiDungDAL.SuaHoSo(nd) == KetQuaGhi.ThanhCong
                ? null : "Email này đã được dùng cho tài khoản khác.";
        }

        /// <summary>Đổi mật khẩu sau khi kiểm tra mật khẩu hiện tại. Trả về null nếu thành công.</summary>
        public static string DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            NguoiDung nd = NguoiDungDAL.LayTheoTenDangNhap(tenDangNhap);
            if (nd == null || !MatKhau.KiemTra(matKhauCu, nd.MatKhauHash))
            {
                return "Mật khẩu hiện tại không đúng.";
            }

            string loi = KiemTraMatKhauMoi(matKhauMoi);
            if (loi == null)
            {
                NguoiDungDAL.DoiMatKhau(nd.MaND, MatKhau.Bam(matKhauMoi));
            }
            return loi;
        }

        /// <summary>Khóa hoặc mở tài khoản. Quản trị viên không được tự khóa mình.</summary>
        public static string DoiTrangThai(int maND, int maNguoiThucHien)
        {
            if (maND == maNguoiThucHien)
            {
                return "Bạn không thể khóa tài khoản đang dùng.";
            }
            NguoiDungDAL.DoiTrangThai(maND);
            return null;
        }

        public static DataTable LayDanhSach(string tuKhoa, string vaiTro)
        {
            return NguoiDungDAL.LayDanhSach(TuKhoa.TaoMauLike(tuKhoa), vaiTro);
        }

        public static DataTable LayGiangVien()
        {
            return NguoiDungDAL.LayGiangVien();
        }

        public static bool DangHoatDong(int maND, string vaiTro)
        {
            return NguoiDungDAL.DangHoatDong(maND, vaiTro);
        }

        public static bool TonTaiTenDangNhap(string tenDangNhap)
        {
            return NguoiDungDAL.TonTaiTenDangNhap(tenDangNhap.Trim());
        }

        public static NguoiDung LayTheoTenDangNhap(string tenDangNhap)
        {
            return NguoiDungDAL.LayTheoTenDangNhap(tenDangNhap);
        }

        private static string Them(NguoiDung nd, string matKhau)
        {
            nd.MatKhauHash = MatKhau.Bam(matKhau);

            // Ràng buộc UNIQUE chặn trường hợp hai người đăng ký trùng cùng lúc.
            return NguoiDungDAL.Them(nd) == KetQuaGhi.ThanhCong
                ? null : "Tên đăng nhập hoặc email đã được sử dụng.";
        }

        // Bỏ khoảng trắng thừa và kiểm tra độ dài. Trả về null nếu hợp lệ.
        private static string ChuanHoaHoSo(NguoiDung nd)
        {
            nd.TenDangNhap = (nd.TenDangNhap ?? "").Trim();
            nd.HoTen = nd.HoTen.Trim();
            nd.Email = nd.Email.Trim();
            nd.SoDienThoai = nd.SoDienThoai.Trim();
            if (nd.SoDienThoai == "")
            {
                nd.SoDienThoai = null;
            }

            if (nd.HoTen == "" || nd.HoTen.Length > 100)
            {
                return "Họ tên phải có từ 1 đến 100 ký tự.";
            }
            if (nd.Email.Length > 120)
            {
                return "Email không được dài quá 120 ký tự.";
            }
            return null;
        }

        private static string KiemTraMatKhauMoi(string matKhau)
        {
            return matKhau.Length < DoDaiMatKhauToiThieu
                ? "Mật khẩu phải có ít nhất " + DoDaiMatKhauToiThieu + " ký tự." : null;
        }
    }
}

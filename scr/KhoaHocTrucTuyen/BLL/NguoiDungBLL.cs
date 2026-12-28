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
            nd.TenDangNhap = nd.TenDangNhap.Trim();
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
            if (matKhau.Length < DoDaiMatKhauToiThieu)
            {
                return "Mật khẩu phải có ít nhất " + DoDaiMatKhauToiThieu + " ký tự.";
            }
            if (NguoiDungDAL.TonTaiEmail(nd.Email))
            {
                return "Email này đã được dùng cho tài khoản khác.";
            }

            nd.VaiTro = VaiTro.HocVien;   // người tự đăng ký luôn là học viên
            nd.MatKhauHash = MatKhau.Bam(matKhau);

            // Ràng buộc UNIQUE chặn trường hợp hai người đăng ký trùng cùng lúc.
            return NguoiDungDAL.Them(nd) ? null : "Tên đăng nhập hoặc email đã được sử dụng.";
        }

        public static bool TonTaiTenDangNhap(string tenDangNhap)
        {
            return NguoiDungDAL.TonTaiTenDangNhap(tenDangNhap.Trim());
        }

        public static NguoiDung LayTheoTenDangNhap(string tenDangNhap)
        {
            return NguoiDungDAL.LayTheoTenDangNhap(tenDangNhap);
        }
    }
}

using System;
using System.Security.Principal;
using System.Web;
using System.Web.Security;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.Common
{
    /// <summary>Cấp, đọc và hủy vé xác thực của người dùng.</summary>
    public static class PhienDangNhap
    {
        /// <summary>Cấp vé xác thực chứa mã người dùng và vai trò, lưu trong cookie đã mã hóa.</summary>
        public static void CapVe(NguoiDung nd)
        {
            HttpContext ctx = HttpContext.Current;
            FormsAuthenticationTicket ve = new FormsAuthenticationTicket(
                1, nd.TenDangNhap, DateTime.Now, DateTime.Now.Add(FormsAuthentication.Timeout),
                false, nd.MaND + "|" + nd.VaiTro, FormsAuthentication.FormsCookiePath);

            HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ve));
            cookie.HttpOnly = true;
            cookie.Secure = ctx.Request.IsSecureConnection;
            cookie.Path = FormsAuthentication.FormsCookiePath;
            ctx.Response.Cookies.Add(cookie);
            ctx.Session["HoTen"] = nd.HoTen;
        }

        /// <summary>Đọc vai trò trong vé để Web.config và User.IsInRole dùng được. Gọi từ Global.asax.</summary>
        public static void GanVaiTro()
        {
            HttpContext ctx = HttpContext.Current;
            FormsIdentity danhTinh = ctx.User == null ? null : ctx.User.Identity as FormsIdentity;
            if (danhTinh != null)
            {
                string vaiTro = danhTinh.Ticket.UserData.Split('|')[1];
                ctx.User = new GenericPrincipal(danhTinh, new[] { vaiTro });
            }
        }

        public static void DangXuat()
        {
            HttpContext.Current.Session.Abandon();
            FormsAuthentication.SignOut();
        }

        /// <summary>
        /// Vé còn hạn nhưng tài khoản đã bị khóa hoặc đổi vai trò thì đăng xuất ngay.
        /// Hai Master Page gọi hàm này ở đầu mỗi trang.
        /// </summary>
        public static void ChanTaiKhoanBiKhoa()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx.User.Identity is FormsIdentity && !ConHieuLuc())
            {
                DangXuat();
                ctx.Response.Redirect("~/DangNhap.aspx");
            }
        }

        /// <summary>Đã đăng nhập, tài khoản chưa bị khóa và chưa đổi vai trò.</summary>
        public static bool ConHieuLuc()
        {
            FormsIdentity danhTinh = HttpContext.Current.User.Identity as FormsIdentity;
            return danhTinh != null && NguoiDungBLL.DangHoatDong(MaND, danhTinh.Ticket.UserData.Split('|')[1]);
        }

        /// <summary>Mã người dùng đang đăng nhập.</summary>
        public static int MaND
        {
            get
            {
                FormsIdentity danhTinh = (FormsIdentity)HttpContext.Current.User.Identity;
                return int.Parse(danhTinh.Ticket.UserData.Split('|')[0]);
            }
        }

        /// <summary>Họ tên người đang đăng nhập; đọc lại từ CSDL khi Session đã hết hạn.</summary>
        public static string HoTen
        {
            get
            {
                HttpContext ctx = HttpContext.Current;
                if (ctx.Session["HoTen"] == null)
                {
                    NguoiDung nd = NguoiDungBLL.LayTheoTenDangNhap(ctx.User.Identity.Name);
                    ctx.Session["HoTen"] = nd == null ? ctx.User.Identity.Name : nd.HoTen;
                }
                return (string)ctx.Session["HoTen"];
            }
            set
            {
                HttpContext.Current.Session["HoTen"] = value;
            }
        }
    }
}

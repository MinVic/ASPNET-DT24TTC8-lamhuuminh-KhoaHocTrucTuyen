using System;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen
{
    public partial class DangNhap : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            if (Request.QueryString["dangky"] == "1")
            {
                HienThongBao("Đăng ký thành công. Mời bạn đăng nhập.", "success");
            }
            else if (Request.IsAuthenticated)
            {
                // Đã đăng nhập mà vẫn bị chuyển về đây nghĩa là sai vai trò.
                if (Request.QueryString["ReturnUrl"] == null)
                {
                    Response.Redirect("~/Default.aspx");
                }
                HienThongBao("Tài khoản của bạn không có quyền xem trang này. Hãy đăng nhập bằng tài khoản khác.", "warning");
            }
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string loi;
            NguoiDung nd = NguoiDungBLL.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text, out loi);
            if (nd == null)
            {
                HienThongBao(loi, "danger");
                return;
            }

            PhienDangNhap.CapVe(nd);

            string trangTiep = Request.QueryString["ReturnUrl"];
            if (LaDuongDanNoiBo(trangTiep))
            {
                Response.Redirect(trangTiep);
            }
            Response.Redirect(nd.VaiTro == VaiTro.Admin ? "~/Admin/Default.aspx" : "~/Default.aspx");
        }

        // Chỉ chuyển đến trang trong website, tránh bị lợi dụng để dẫn sang trang giả mạo.
        private static bool LaDuongDanNoiBo(string url)
        {
            return !string.IsNullOrEmpty(url) && url[0] == '/'
                && (url.Length == 1 || (url[1] != '/' && url[1] != '\\'));
        }

        private void HienThongBao(string noiDung, string kieu)
        {
            lblThongBao.Text = noiDung;
            lblThongBao.CssClass = "d-block alert alert-" + kieu;
            lblThongBao.Visible = true;
        }
    }
}

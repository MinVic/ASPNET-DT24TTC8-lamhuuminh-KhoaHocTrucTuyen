using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen
{
    public partial class DangKy : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void KiemTraTenDangNhap(object source, ServerValidateEventArgs args)
        {
            args.IsValid = !NguoiDungBLL.TonTaiTenDangNhap(args.Value);
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            NguoiDung nd = new NguoiDung
            {
                HoTen = txtHoTen.Text,
                TenDangNhap = txtTenDangNhap.Text,
                Email = txtEmail.Text,
                SoDienThoai = txtSoDienThoai.Text
            };

            string loi = NguoiDungBLL.DangKy(nd, txtMatKhau.Text);
            if (loi != null)
            {
                lblLoi.Text = loi;
                lblLoi.Visible = true;
                return;
            }

            Response.Redirect("~/DangNhap.aspx?dangky=1");
        }
    }
}

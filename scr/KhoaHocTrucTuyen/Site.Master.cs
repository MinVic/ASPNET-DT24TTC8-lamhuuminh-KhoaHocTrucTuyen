using System;
using System.Web.UI;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen
{
    /// <summary>Bố cục chung cho khách và học viên.</summary>
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            // Gắn ViewState với người đang đăng nhập để chống giả mạo yêu cầu (CSRF).
            Page.ViewStateUserKey = Context.User.Identity.Name;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.IsAuthenticated)
            {
                phKhach.Visible = false;
                phThanhVien.Visible = true;
                phHocVien.Visible = Context.User.IsInRole(VaiTro.HocVien);
                phAdmin.Visible = Context.User.IsInRole(VaiTro.Admin);
                litHoTen.Text = PhienDangNhap.HoTen;
            }
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            PhienDangNhap.DangXuat();
            Response.Redirect("~/Default.aspx");
        }
    }
}

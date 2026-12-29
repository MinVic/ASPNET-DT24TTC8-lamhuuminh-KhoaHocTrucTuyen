using System;
using System.Web.UI;
using KhoaHocTrucTuyen.Common;

namespace KhoaHocTrucTuyen.Admin
{
    /// <summary>Bố cục chung cho khu vực quản trị.</summary>
    public partial class AdminMaster : MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            PhienDangNhap.ChanTaiKhoanBiKhoa();

            // Gắn ViewState với người đang đăng nhập để chống giả mạo yêu cầu (CSRF).
            Page.ViewStateUserKey = Context.User.Identity.Name;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            litHoTen.Text = PhienDangNhap.HoTen;
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            PhienDangNhap.DangXuat();
            Response.Redirect("~/Default.aspx");
        }
    }
}

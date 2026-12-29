using System;
using System.Data;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;

namespace KhoaHocTrucTuyen
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataTable dt = KhoaHocBLL.TimKiem("", null, null);
                litSoKhoaHoc.Text = dt.Rows.Count == 0
                    ? "Hiện chưa có khóa học nào."
                    : "Có " + dt.Rows.Count + " khóa học dành cho bạn.";
                dsKhoaHoc.HienThi(dt);
            }
        }

        protected void btnTim_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/TimKiem.aspx?tuKhoa=" + Server.UrlEncode(txtTuKhoa.Text.Trim()));
        }
    }
}

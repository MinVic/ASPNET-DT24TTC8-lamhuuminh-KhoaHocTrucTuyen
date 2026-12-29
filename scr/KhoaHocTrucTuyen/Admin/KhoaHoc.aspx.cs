using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;

namespace KhoaHocTrucTuyen.Admin
{
    public partial class QuanLyKhoaHoc : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThi();
                if (Request.QueryString["daLuu"] == "1")
                {
                    TrangHelper.ThongBao(lblThongBao, null, "Đã lưu khóa học.");
                }
            }
        }

        protected void btnTim_Click(object sender, EventArgs e)
        {
            gvKhoaHoc.PageIndex = 0;
            HienThi();
        }

        protected void gvKhoaHoc_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvKhoaHoc.PageIndex = e.NewPageIndex;
            HienThi();
        }

        protected void gvKhoaHoc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DoiTrangThai")
            {
                KhoaHocBLL.DoiTrangThai(int.Parse((string)e.CommandArgument));
                TrangHelper.ThongBao(lblThongBao, null, "Đã cập nhật trạng thái khóa học.");
                HienThi();
            }
            else if (e.CommandName == "Xoa")
            {
                string loi = KhoaHocBLL.Xoa(int.Parse((string)e.CommandArgument));
                TrangHelper.ThongBao(lblThongBao, loi, "Đã xóa khóa học.");
                HienThi();
            }
        }

        private void HienThi()
        {
            gvKhoaHoc.DataSource = KhoaHocBLL.LayTatCa(txtTuKhoa.Text);
            gvKhoaHoc.DataBind();
        }
    }
}

using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.Admin
{
    public partial class QuanLyDangKy : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlTrangThai.DataSource = TrangThaiDangKy.TatCa;
                ddlTrangThai.DataBind();
                HienThi();
            }
        }

        protected void btnTim_Click(object sender, EventArgs e)
        {
            gvDangKy.PageIndex = 0;
            HienThi();
        }

        protected void gvDangKy_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDangKy.PageIndex = e.NewPageIndex;
            HienThi();
        }

        protected void gvDangKy_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddl = (DropDownList)e.Row.FindControl("ddlTrangThaiMoi");
                foreach (string trangThai in TrangThaiDangKy.TatCa)
                {
                    ddl.Items.Add(trangThai);
                }
                ddl.SelectedValue = (string)((DataRowView)e.Row.DataItem)["TrangThai"];
            }
        }

        protected void gvDangKy_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DoiTrangThai")
            {
                int dong = int.Parse((string)e.CommandArgument);
                DropDownList ddl = (DropDownList)gvDangKy.Rows[dong].FindControl("ddlTrangThaiMoi");
                string loi = DangKyBLL.DoiTrangThai((int)gvDangKy.DataKeys[dong].Value, ddl.SelectedValue);
                TrangHelper.ThongBao(lblThongBao, loi, "Đã cập nhật lượt đăng ký.");
                HienThi();
            }
        }

        private void HienThi()
        {
            string trangThai = ddlTrangThai.SelectedValue == "" ? null : ddlTrangThai.SelectedValue;
            gvDangKy.DataSource = DangKyBLL.LayDanhSach(txtTuKhoa.Text, trangThai);
            gvDangKy.DataBind();
        }
    }
}

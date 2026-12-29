using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen
{
    public partial class TimKiem : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            ddlDanhMuc.DataSource = DanhMucBLL.LayDanhSach(true);
            ddlDanhMuc.DataBind();
            ddlTrinhDo.DataSource = KhoaHoc.CacTrinhDo;
            ddlTrinhDo.DataBind();

            // Điều kiện nằm trên địa chỉ trang nên có thể lưu hoặc gửi kết quả cho người khác.
            txtTuKhoa.Text = Request.QueryString["tuKhoa"];
            Chon(ddlDanhMuc, Request.QueryString["danhMuc"]);
            Chon(ddlTrinhDo, Request.QueryString["trinhDo"]);

            int? maDM = ddlDanhMuc.SelectedValue == "" ? (int?)null : int.Parse(ddlDanhMuc.SelectedValue);
            string trinhDo = ddlTrinhDo.SelectedValue == "" ? null : ddlTrinhDo.SelectedValue;
            DataTable dt = KhoaHocBLL.TimKiem(txtTuKhoa.Text, maDM, trinhDo);

            litKetQua.Text = dt.Rows.Count == 0
                ? "Không tìm thấy khóa học phù hợp. Bạn thử từ khóa ngắn hơn hoặc bỏ bớt điều kiện lọc."
                : "Tìm thấy " + dt.Rows.Count + " khóa học.";
            dsKhoaHoc.HienThi(dt);
        }

        protected void btnTim_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/TimKiem.aspx?tuKhoa=" + Server.UrlEncode(txtTuKhoa.Text.Trim())
                + "&danhMuc=" + ddlDanhMuc.SelectedValue
                + "&trinhDo=" + Server.UrlEncode(ddlTrinhDo.SelectedValue));
        }

        // Bỏ qua giá trị không có trong danh sách, ví dụ do người dùng sửa địa chỉ.
        private static void Chon(DropDownList ddl, string giaTri)
        {
            if (giaTri != null && ddl.Items.FindByValue(giaTri) != null)
            {
                ddl.SelectedValue = giaTri;
            }
        }
    }
}

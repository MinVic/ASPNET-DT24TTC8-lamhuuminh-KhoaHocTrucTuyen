using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.Admin
{
    public partial class QuanLyNguoiDung : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThi();
            }
        }

        protected void btnTim_Click(object sender, EventArgs e)
        {
            gvNguoiDung.PageIndex = 0;
            HienThi();
        }

        protected void gvNguoiDung_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvNguoiDung.PageIndex = e.NewPageIndex;
            HienThi();
        }

        protected void gvNguoiDung_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DoiTrangThai")
            {
                string loi = NguoiDungBLL.DoiTrangThai(int.Parse((string)e.CommandArgument), PhienDangNhap.MaND);
                TrangHelper.ThongBao(lblThongBao, loi, "Đã cập nhật trạng thái tài khoản.");
                HienThi();
            }
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string loi = NguoiDungBLL.ThemGiangVien(new NguoiDung
            {
                TenDangNhap = txtTenDangNhap.Text,
                HoTen = txtHoTen.Text,
                Email = txtEmail.Text,
                SoDienThoai = txtSoDienThoai.Text
            });
            if (loi == null)
            {
                txtTenDangNhap.Text = txtHoTen.Text = txtEmail.Text = txtSoDienThoai.Text = "";
                HienThi();
            }
            TrangHelper.ThongBao(lblThongBao, loi, "Đã thêm giảng viên.");
        }

        protected string TenVaiTro(object vaiTro)
        {
            switch ((string)vaiTro)
            {
                case VaiTro.Admin: return "Quản trị viên";
                case VaiTro.GiangVien: return "Giảng viên";
                default: return "Học viên";
            }
        }

        private void HienThi()
        {
            string vaiTro = ddlVaiTro.SelectedValue == "" ? null : ddlVaiTro.SelectedValue;
            gvNguoiDung.DataSource = NguoiDungBLL.LayDanhSach(txtTuKhoa.Text, vaiTro);
            gvNguoiDung.DataBind();
        }
    }
}

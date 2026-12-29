using System;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.HocVien
{
    public partial class HoSo : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                NguoiDung nd = NguoiDungBLL.LayTheoTenDangNhap(User.Identity.Name);
                txtHoTen.Text = nd.HoTen;
                txtEmail.Text = nd.Email;
                txtSoDienThoai.Text = nd.SoDienThoai;
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            NguoiDung nd = new NguoiDung
            {
                MaND = PhienDangNhap.MaND,
                HoTen = txtHoTen.Text,
                Email = txtEmail.Text,
                SoDienThoai = txtSoDienThoai.Text
            };
            string loi = NguoiDungBLL.SuaHoSo(nd);
            if (loi == null)
            {
                PhienDangNhap.HoTen = nd.HoTen;
            }
            TrangHelper.ThongBao(lblThongBao, loi, "Đã lưu thông tin.");
        }

        protected void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string loi = NguoiDungBLL.DoiMatKhau(User.Identity.Name, txtMatKhauCu.Text, txtMatKhauMoi.Text);
                TrangHelper.ThongBao(lblThongBao, loi, "Đã đổi mật khẩu.");
            }
        }
    }
}

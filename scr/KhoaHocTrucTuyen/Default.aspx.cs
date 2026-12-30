using System;
using System.Data;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen
{
    public partial class _Default : Page
    {
        private const int SoNhanXet = 3;

        protected int PhanTram { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            DataTable dt = KhoaHocBLL.TimKiem("", null, null);
            litSoKhoaHoc.Text = dt.Rows.Count == 0
                ? "Hiện chưa có khóa học nào."
                : "Có " + dt.Rows.Count + " khóa học dành cho bạn.";
            dsKhoaHoc.HienThi(dt);
            rptDanhMuc.DataSource = DanhMucBLL.LayDanhSach(true);
            rptDanhMuc.DataBind();

            DataRow tongQuan = ThongKeBLL.LayTongQuan();
            litDemKhoaHoc.Text = dt.Rows.Count.ToString("N0");
            litDemHocVien.Text = ((int)tongQuan["SoHocVien"]).ToString("N0");
            litDemDangKy.Text = ((int)tongQuan["SoLuotDangKy"]).ToString("N0");

            DataTable nhanXet = DanhGiaBLL.LayMoiNhat(SoNhanXet);
            pnlNhanXet.Visible = nhanXet.Rows.Count > 0;
            rptNhanXet.DataSource = nhanXet;
            rptNhanXet.DataBind();

            if (User.IsInRole(VaiTro.HocVien))
            {
                HienThiHocTiep();
            }
        }

        protected void btnTim_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/TimKiem.aspx?tuKhoa=" + Server.UrlEncode(txtTuKhoa.Text.Trim()));
        }

        // Khóa đang học có tiến độ cao nhất; bằng nhau thì lấy khóa đăng ký gần nhất.
        private void HienThiHocTiep()
        {
            DataRow chon = null;
            foreach (DataRow kh in DangKyBLL.LayTheoHocVien(PhienDangNhap.MaND).Rows)
            {
                int soBai = (int)kh["SoBai"];
                int soQua = (int)kh["SoBaiQua"];
                if ((string)kh["TrangThai"] != TrangThaiDangKy.DangHoc || soQua >= soBai)
                {
                    continue;
                }
                if (chon == null || soQua * 100 / soBai > PhanTram)
                {
                    chon = kh;
                    PhanTram = soQua * 100 / soBai;
                }
            }
            if (chon == null)
            {
                return;
            }

            pnlHocTiep.Visible = true;
            litHocTiep.Text = (string)chon["TenKH"];
            litTienDo.Text = "Đã qua " + chon["SoBaiQua"] + " trên " + chon["SoBai"] + " bài";
            lnkHocTiep.NavigateUrl = "~/HocVien/BaiHoc.aspx?khoaHoc=" + chon["MaKH"];
        }
    }
}

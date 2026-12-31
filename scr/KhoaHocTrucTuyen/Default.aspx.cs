using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen
{
    public partial class _Default : Page
    {
        private const int SoNhanXet = 3;

        private int soBaiQua;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            DataTable dt = KhoaHocBLL.TimKiem("", null, null);
            litSoKhoaHoc.Text = dt.Rows.Count == 0
                ? "Hiện chưa có khóa học nào."
                : "Có " + dt.Rows.Count + " khóa học, " + ThongKeBLL.LayTongQuan()["SoHocVien"]
                    + " học viên đang học cùng bạn.";
            dsKhoaHoc.HienThi(dt);
            rptDanhMuc.DataSource = DanhMucBLL.LayDanhSach(true);
            rptDanhMuc.DataBind();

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
            int phanTram = 0;
            foreach (DataRow kh in DangKyBLL.LayTheoHocVien(PhienDangNhap.MaND).Rows)
            {
                int soBai = (int)kh["SoBai"];
                int soQua = (int)kh["SoBaiQua"];
                if ((string)kh["TrangThai"] != TrangThaiDangKy.DangHoc || soQua >= soBai)
                {
                    continue;
                }
                if (chon == null || soQua * 100 / soBai > phanTram)
                {
                    chon = kh;
                    phanTram = soQua * 100 / soBai;
                }
            }
            if (chon == null)
            {
                return;
            }

            pnlHocTiep.Visible = true;
            litHocTiep.Text = (string)chon["TenKH"];
            int tongBai = (int)chon["SoBai"];
            soBaiQua = (int)chon["SoBaiQua"];
            rptChang.DataSource = Enumerable.Range(1, tongBai);
            rptChang.DataBind();
            litTienDo.Text = "Còn " + (tongBai - soBaiQua) + " bài nữa là nhận giấy chứng nhận.";
            lnkHocTiep.NavigateUrl = "~/HocVien/BaiHoc.aspx?khoaHoc=" + chon["MaKH"];
        }

        // Bài đã qua, bài đang tới hoặc bài còn khóa.
        protected string LopChang(int thuTu)
        {
            return thuTu <= soBaiQua ? "da-qua" : thuTu == soBaiQua + 1 ? "dang-toi" : "";
        }
    }
}

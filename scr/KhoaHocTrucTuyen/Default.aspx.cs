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
            rptDao.DataSource = dt.Rows.Cast<DataRow>().Where(kh => DiemDung(kh["AnhBia"]) > 0)
                .GroupBy(kh => DiemDung(kh["AnhBia"])).OrderBy(nhom => nhom.Key)
                .Select(nhom => dt.DefaultView[dt.Rows.IndexOf(nhom.First())]).ToList();
            rptDao.DataBind();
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

        // Mỗi ảnh bìa mẫu là một hòn đảo trên đường bay. Khóa học dùng ảnh khác chỉ hiện trong danh sách.
        protected int DiemDung(object anhBia)
        {
            return Array.IndexOf(new[] { "aspnet.jpg", "sqlserver.jpg", "ai-office.jpg", "uiux.jpg" },
                System.IO.Path.GetFileName(Convert.ToString(anhBia))) + 1;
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
            litTienDo.Text = "Còn " + (tongBai - soBaiQua) + " chặng nữa là tới kho báu.";
            lnkHocTiep.NavigateUrl = "~/HocVien/BaiHoc.aspx?khoaHoc=" + chon["MaKH"];
        }

        // Chặng đã qua, chặng đang tới hoặc chặng còn xa.
        protected string LopChang(int thuTu)
        {
            return thuTu <= soBaiQua ? "da-qua" : thuTu == soBaiQua + 1 ? "dang-toi" : "";
        }
    }
}

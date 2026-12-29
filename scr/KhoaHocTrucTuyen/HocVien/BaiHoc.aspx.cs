using System;
using System.Data;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;

namespace KhoaHocTrucTuyen.HocVien
{
    public partial class XemBaiHoc : Page
    {
        private int maKH;

        protected int MaBHDangXem { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            maKH = TrangHelper.SoTrenDiaChi("khoaHoc") ?? 0;
            if (!DangKyBLL.DaDangKy(PhienDangNhap.MaND, maKH))
            {
                pnlBaiHoc.Visible = false;
                pnlChuaDangKy.Visible = true;
                return;
            }

            litTenKH.Text = (string)KhoaHocBLL.LayTheoMa(maKH)["TenKH"];
            DataTable baiHoc = BaiHocBLL.LayTheoKhoaHoc(maKH);
            if (baiHoc.Rows.Count == 0)
            {
                litTieuDe.Text = "Khóa học chưa có bài học";
                lnkVideo.Visible = false;
                return;
            }

            // Chỉ tìm trong các bài của khóa đã đăng ký; không chỉ rõ bài nào thì mở bài đầu.
            DataRow[] tim = baiHoc.Select("MaBH = " + (TrangHelper.SoTrenDiaChi("bai") ?? 0));
            DataRow bai = tim.Length > 0 ? tim[0] : baiHoc.Rows[0];
            MaBHDangXem = (int)bai["MaBH"];

            Title = (string)bai["TieuDe"];
            litTieuDe.Text = (string)bai["TieuDe"];
            litThoiLuong.Text = bai["ThoiLuongPhut"] + " phút";
            litNoiDung.Text = bai["NoiDung"].ToString();
            lnkVideo.NavigateUrl = bai["LinkVideo"].ToString();
            lnkVideo.Visible = lnkVideo.NavigateUrl != "";

            rptBaiHoc.DataSource = baiHoc;
            rptBaiHoc.DataBind();
        }

        protected string DuongDan(object maBH)
        {
            return ResolveUrl("~/HocVien/BaiHoc.aspx?khoaHoc=" + maKH + "&bai=" + maBH);
        }
    }
}

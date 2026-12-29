using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.Admin
{
    public partial class QuanLyBaiHoc : Page
    {
        private int maKH;

        // Mã bài học đang sửa; 0 là đang thêm mới.
        private int MaDangSua
        {
            get { return (int)(ViewState["MaDangSua"] ?? 0); }
            set { ViewState["MaDangSua"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            maKH = TrangHelper.SoTrenDiaChi("khoaHoc") ?? 0;
            if (!IsPostBack)
            {
                DataRow kh = KhoaHocBLL.LayTheoMa(maKH);
                if (kh == null)
                {
                    Response.Redirect("~/Admin/KhoaHoc.aspx");
                }
                litTenKH.Text = (string)kh["TenKH"];
                HienThi();
                XoaBieuMau();
            }
        }

        protected void gvBaiHoc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int maBH = int.Parse((string)e.CommandArgument);
            if (e.CommandName == "ChonSua")
            {
                DataRow[] tim = BaiHocBLL.LayTheoKhoaHoc(maKH).Select("MaBH = " + maBH);
                if (tim.Length > 0)
                {
                    DienBieuMau(tim[0]);
                }
            }
            else if (e.CommandName == "Xoa")
            {
                BaiHocBLL.Xoa(maBH);
                TrangHelper.ThongBao(lblThongBao, null, "Đã xóa bài học.");
                HienThi();
                XoaBieuMau();
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string loi = BaiHocBLL.Luu(new BaiHoc
            {
                MaBH = MaDangSua,
                MaKH = maKH,
                TieuDe = txtTieuDe.Text,
                ThuTu = int.Parse(txtThuTu.Text),
                ThoiLuongPhut = int.Parse(txtThoiLuong.Text),
                LinkVideo = txtLinkVideo.Text,
                NoiDung = txtNoiDung.Text.Trim(),
                MienPhiXemThu = chkXemThu.Checked
            });
            if (loi == null)
            {
                HienThi();
                XoaBieuMau();
            }
            TrangHelper.ThongBao(lblThongBao, loi, "Đã lưu bài học.");
        }

        protected void btnBoQua_Click(object sender, EventArgs e)
        {
            XoaBieuMau();
        }

        private void HienThi()
        {
            gvBaiHoc.DataSource = BaiHocBLL.LayTheoKhoaHoc(maKH);
            gvBaiHoc.DataBind();
        }

        private void DienBieuMau(DataRow bai)
        {
            MaDangSua = (int)bai["MaBH"];
            txtTieuDe.Text = bai["TieuDe"].ToString();
            txtThuTu.Text = bai["ThuTu"].ToString();
            txtThoiLuong.Text = bai["ThoiLuongPhut"].ToString();
            txtLinkVideo.Text = bai["LinkVideo"].ToString();
            txtNoiDung.Text = bai["NoiDung"].ToString();
            chkXemThu.Checked = (bool)bai["MienPhiXemThu"];
            DatTenBieuMau();
        }

        // Đưa biểu mẫu về trạng thái thêm mới, gợi ý số thứ tự kế tiếp.
        private void XoaBieuMau()
        {
            DataTable dt = BaiHocBLL.LayTheoKhoaHoc(maKH);
            int cuoi = dt.Rows.Count == 0 ? 0 : (int)dt.Rows[dt.Rows.Count - 1]["ThuTu"];

            MaDangSua = 0;
            txtTieuDe.Text = txtLinkVideo.Text = txtNoiDung.Text = "";
            txtThuTu.Text = (cuoi + 1).ToString();
            txtThoiLuong.Text = "10";
            chkXemThu.Checked = false;
            DatTenBieuMau();
        }

        private void DatTenBieuMau()
        {
            litBieuMau.Text = MaDangSua == 0 ? "Thêm bài học" : "Sửa bài học";
            btnLuu.Text = MaDangSua == 0 ? "Thêm" : "Lưu";
            btnBoQua.Visible = MaDangSua != 0;
        }
    }
}

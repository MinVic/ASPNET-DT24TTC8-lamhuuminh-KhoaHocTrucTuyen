using System;
using System.Data;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen
{
    public partial class ChiTiet : Page
    {
        private int maKH;

        private bool LaHocVien
        {
            get { return User.IsInRole(VaiTro.HocVien); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            maKH = TrangHelper.SoTrenDiaChi("id") ?? 0;
            if (!IsPostBack)
            {
                HienThi();
            }
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            if (!LaHocVien)
            {
                Response.Redirect("~/DangNhap.aspx?ReturnUrl=" + Server.UrlEncode(ResolveUrl("~/ChiTiet.aspx?id=" + maKH)));
            }

            string loi = DangKyBLL.DangKy(PhienDangNhap.MaND, maKH);
            HienThi();
            TrangHelper.ThongBao(lblThongBao, loi, "Đăng ký thành công. Bạn có thể vào học ngay.");
        }

        protected void btnDanhGia_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid || !LaHocVien)
            {
                return;
            }

            string loi = DanhGiaBLL.Luu(PhienDangNhap.MaND, maKH, int.Parse(ddlSoSao.SelectedValue), txtNhanXet.Text);
            HienThi();
            TrangHelper.ThongBao(lblThongBao, loi, "Cảm ơn bạn đã đánh giá khóa học.");
        }

        private void HienThi()
        {
            DataRow kh = KhoaHocBLL.LayTheoMa(maKH);
            if (!KhoaHocBLL.DangMo(kh))
            {
                pnlKhoaHoc.Visible = false;
                pnlKhongCo.Visible = true;
                TrangHelper.DanhDauKhongTimThay();
                return;
            }

            Title = (string)kh["TenKH"];
            litTenKH.Text = (string)kh["TenKH"];
            litDanhMuc.Text = kh["TenDM"] + ", " + kh["TrinhDo"].ToString().ToLower();
            litTomTat.Text = string.Format("{0:0.#} giờ, {1} học viên, {2}",
                kh["ThoiLuongGio"], kh["SoHocVien"], DinhDang.Diem(kh["DiemTrungBinh"]));
            litMoTa.Text = kh["MoTaChiTiet"].ToString();
            litGiangVien.Text = (string)kh["GiangVien"];
            litHocPhi.Text = DinhDang.HocPhi(kh["HocPhi"]);
            imgAnhBia.ImageUrl = DinhDang.AnhBia(kh["AnhBia"]);

            DataTable baiHoc = BaiHocBLL.LayTheoKhoaHoc(maKH);
            rptBaiHoc.DataSource = baiHoc;
            rptBaiHoc.DataBind();
            lblChuaCoBai.Visible = baiHoc.Rows.Count == 0;

            DataTable danhGia = DanhGiaBLL.LayTheoKhoaHoc(maKH);
            rptDanhGia.DataSource = danhGia;
            rptDanhGia.DataBind();
            lblChuaDanhGia.Visible = danhGia.Rows.Count == 0;

            bool daDangKy = LaHocVien && DangKyBLL.DaDangKy(PhienDangNhap.MaND, maKH);
            btnDangKy.Visible = !daDangKy;
            lnkVaoHoc.Visible = daDangKy;
            lnkVaoHoc.NavigateUrl = "~/HocVien/BaiHoc.aspx?khoaHoc=" + maKH;
            pnlDanhGia.Visible = daDangKy;
            if (daDangKy)
            {
                DienDanhGiaCu(danhGia);
            }
        }

        private void DienDanhGiaCu(DataTable danhGia)
        {
            DataRow[] cuaToi = danhGia.Select("MaND = " + PhienDangNhap.MaND);
            if (cuaToi.Length > 0)
            {
                ddlSoSao.SelectedValue = cuaToi[0]["SoSao"].ToString();
                txtNhanXet.Text = cuaToi[0]["NhanXet"].ToString();
                btnDanhGia.Text = "Cập nhật đánh giá";
            }
        }
    }
}

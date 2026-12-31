using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen
{
    /// <summary>Bố cục chung cho khách và học viên.</summary>
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            PhienDangNhap.ChanTaiKhoanBiKhoa();

            // Gắn ViewState với người đang đăng nhập để chống giả mạo yêu cầu (CSRF).
            Page.ViewStateUserKey = Context.User.Identity.Name;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            bool laHocVien = Context.User.IsInRole(VaiTro.HocVien);
            bool laAdmin = Context.User.IsInRole(VaiTro.Admin);
            if (Request.IsAuthenticated)
            {
                phKhach.Visible = phMucKhach.Visible = false;
                phThanhVien.Visible = btnDangXuat.Visible = true;
                phHocVien.Visible = phMucHocVien.Visible = lnkCuaToi.Visible = laHocVien;
                lnkQuanTri.Visible = laAdmin;
                lnkTaiKhoan.HRef = laHocVien ? "~/HocVien/HoSo.aspx" : "~/Admin/Default.aspx";
            }
            DanhDauThucDon();

            if (!IsPostBack)
            {
                rptMon.DataSource = DanhMucBLL.LayDanhSach(true);
                rptMon.DataBind();
            }
        }

        // Đánh dấu mục thực đơn của trang đang mở.
        private void DanhDauThucDon()
        {
            HtmlAnchor muc;
            switch (Request.AppRelativeCurrentExecutionFilePath.ToLowerInvariant())
            {
                case "~/default.aspx": muc = lnkTrangChu; break;
                case "~/timkiem.aspx":
                case "~/chitiet.aspx": muc = lnkTimKiem; break;
                case "~/hocvien/default.aspx":
                case "~/hocvien/baihoc.aspx":
                case "~/hocvien/chungnhan.aspx": muc = lnkCuaToi; break;
                default: muc = lnkTaiKhoan; break;
            }
            muc.Attributes["class"] = "chon";
            muc.Attributes["aria-current"] = "page";
        }

        // Bảng "Của tôi": tối đa ba khóa đang học, lấy sau khi trang xử lý nút bấm để số bài luôn đúng.
        private void HienThiDangHoc()
        {
            rptDangHoc.DataSource = DangKyBLL.LayTheoHocVien(PhienDangNhap.MaND).Rows.Cast<DataRow>()
                .Where(kh => (string)kh["TrangThai"] == TrangThaiDangKy.DangHoc)
                .Take(3)
                .Select(kh => new { MaKH = kh["MaKH"], TenKH = kh["TenKH"], SoBai = kh["SoBai"], SoBaiQua = kh["SoBaiQua"] })
                .ToList();
            rptDangHoc.DataBind();
            phKhongHoc.Visible = rptDangHoc.Items.Count == 0;
        }

        // Đọc họ tên sau khi trang xử lý nút bấm, để hiện đúng tên vừa sửa ở trang hồ sơ.
        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (Request.IsAuthenticated)
            {
                litHoTen.Text = PhienDangNhap.HoTen;
                if (phHocVien.Visible)
                {
                    HienThiDangHoc();
                }
            }
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            PhienDangNhap.DangXuat();
            Response.Redirect("~/Default.aspx");
        }
    }
}

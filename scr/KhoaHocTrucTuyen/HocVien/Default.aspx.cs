using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.HocVien
{
    public partial class KhoaHocCuaToi : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThi();
            }
        }

        protected void gvKhoaHoc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Huy")
            {
                string loi = DangKyBLL.Huy(PhienDangNhap.MaND, int.Parse((string)e.CommandArgument));
                TrangHelper.ThongBao(lblThongBao, loi, "Đã hủy khóa học.");
                HienThi();
            }
        }

        protected bool LaDangHoc(object trangThai)
        {
            return (string)trangThai == TrangThaiDangKy.DangHoc;
        }

        protected bool LaDaHuy(object trangThai)
        {
            return (string)trangThai == TrangThaiDangKy.DaHuy;
        }

        protected int PhanTram(object soBaiQua, object soBai)
        {
            return (int)soBai == 0 ? 0 : (int)soBaiQua * 100 / (int)soBai;
        }

        private void HienThi()
        {
            gvKhoaHoc.DataSource = DangKyBLL.LayTheoHocVien(PhienDangNhap.MaND);
            gvKhoaHoc.DataBind();
        }
    }
}

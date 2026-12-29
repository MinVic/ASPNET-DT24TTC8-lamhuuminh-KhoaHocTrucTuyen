using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.Admin
{
    public partial class QuanLyDanhMuc : Page
    {
        // Mã danh mục đang sửa; 0 là đang thêm mới.
        private int MaDangSua
        {
            get { return (int)(ViewState["MaDangSua"] ?? 0); }
            set { ViewState["MaDangSua"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThi();
            }
        }

        protected void gvDanhMuc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int maDM = int.Parse((string)e.CommandArgument);
            if (e.CommandName == "ChonSua")
            {
                DataRow dm = DanhMucBLL.LayTheoMa(maDM);
                if (dm != null)
                {
                    DienBieuMau(maDM, dm["TenDM"].ToString(), dm["MoTa"].ToString(), (bool)dm["TrangThai"]);
                }
            }
            else if (e.CommandName == "Xoa")
            {
                TrangHelper.ThongBao(lblThongBao, DanhMucBLL.Xoa(maDM), "Đã xóa danh mục.");
                DienBieuMau(0, "", "", true);
                HienThi();
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string loi = DanhMucBLL.Luu(new DanhMuc
            {
                MaDM = MaDangSua,
                TenDM = txtTenDM.Text,
                MoTa = txtMoTa.Text.Trim(),
                TrangThai = chkTrangThai.Checked
            });
            if (loi == null)
            {
                DienBieuMau(0, "", "", true);
                HienThi();
            }
            TrangHelper.ThongBao(lblThongBao, loi, "Đã lưu danh mục.");
        }

        protected void btnBoQua_Click(object sender, EventArgs e)
        {
            DienBieuMau(0, "", "", true);
        }

        private void HienThi()
        {
            gvDanhMuc.DataSource = DanhMucBLL.LayDanhSach(false);
            gvDanhMuc.DataBind();
        }

        private void DienBieuMau(int maDM, string tenDM, string moTa, bool trangThai)
        {
            MaDangSua = maDM;
            txtTenDM.Text = tenDM;
            txtMoTa.Text = moTa;
            chkTrangThai.Checked = trangThai;
            litBieuMau.Text = maDM == 0 ? "Thêm danh mục" : "Sửa danh mục";
            btnLuu.Text = maDM == 0 ? "Thêm" : "Lưu";
            btnBoQua.Visible = maDM != 0;
        }
    }
}

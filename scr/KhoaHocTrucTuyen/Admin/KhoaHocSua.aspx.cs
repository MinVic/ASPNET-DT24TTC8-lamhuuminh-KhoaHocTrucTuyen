using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.Admin
{
    public partial class SuaKhoaHoc : Page
    {
        private const int DungLuongAnhToiDa = 2 * 1024 * 1024;

        private int maKH;   // 0 là thêm mới

        private string AnhBiaCu
        {
            get { return (string)ViewState["AnhBiaCu"]; }
            set { ViewState["AnhBiaCu"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            maKH = TrangHelper.SoTrenDiaChi("id") ?? 0;
            if (IsPostBack)
            {
                return;
            }

            ddlDanhMuc.DataSource = DanhMucBLL.LayDanhSach(false);
            ddlDanhMuc.DataBind();
            ddlGiangVien.DataSource = NguoiDungBLL.LayGiangVien();
            ddlGiangVien.DataBind();
            ddlTrinhDo.DataSource = KhoaHoc.CacTrinhDo;
            ddlTrinhDo.DataBind();

            if (maKH != 0)
            {
                DienBieuMau();
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            if (ddlDanhMuc.SelectedValue == "" || ddlGiangVien.SelectedValue == "")
            {
                TrangHelper.ThongBao(lblThongBao, "Cần có ít nhất một danh mục và một giảng viên trước khi thêm khóa học.", null);
                return;
            }

            string anhBia = AnhBiaCu;
            if (fuAnhBia.HasFile)
            {
                string loiAnh = LuuAnh(out anhBia);
                if (loiAnh != null)
                {
                    TrangHelper.ThongBao(lblThongBao, loiAnh, null);
                    return;
                }
            }

            string loi = KhoaHocBLL.Luu(new KhoaHoc
            {
                MaKH = maKH,
                TenKH = txtTenKH.Text,
                MoTaNgan = txtMoTaNgan.Text.Trim(),
                MoTaChiTiet = txtMoTaChiTiet.Text.Trim(),
                AnhBia = anhBia,
                TrinhDo = ddlTrinhDo.SelectedValue,
                HocPhi = decimal.Parse(txtHocPhi.Text),
                ThoiLuongGio = decimal.Parse(txtThoiLuong.Text.Replace(',', '.'), CultureInfo.InvariantCulture),
                MaDM = int.Parse(ddlDanhMuc.SelectedValue),
                MaGiangVien = int.Parse(ddlGiangVien.SelectedValue),
                TrangThai = chkTrangThai.Checked
            });
            if (loi != null)
            {
                TrangHelper.ThongBao(lblThongBao, loi, null);
                return;
            }
            Response.Redirect("~/Admin/KhoaHoc.aspx?daLuu=1");
        }

        private void DienBieuMau()
        {
            DataRow kh = KhoaHocBLL.LayTheoMa(maKH);
            if (kh == null)
            {
                Response.Redirect("~/Admin/KhoaHoc.aspx");
            }

            litTieuDe.Text = "Sửa khóa học";
            txtTenKH.Text = (string)kh["TenKH"];
            txtMoTaNgan.Text = kh["MoTaNgan"].ToString();
            txtMoTaChiTiet.Text = kh["MoTaChiTiet"].ToString();
            ddlDanhMuc.SelectedValue = kh["MaDM"].ToString();
            ddlGiangVien.SelectedValue = kh["MaGiangVien"].ToString();
            ddlTrinhDo.SelectedValue = (string)kh["TrinhDo"];
            txtHocPhi.Text = ((decimal)kh["HocPhi"]).ToString("0");
            txtThoiLuong.Text = ((decimal)kh["ThoiLuongGio"]).ToString("0.#");
            chkTrangThai.Checked = (bool)kh["TrangThai"];
            AnhBiaCu = kh["AnhBia"] as string;
        }

        // Lưu ảnh với tên ngẫu nhiên để không ghi đè tệp có sẵn. Trả về null nếu thành công.
        private string LuuAnh(out string duongDan)
        {
            duongDan = null;
            string duoi = Path.GetExtension(fuAnhBia.FileName).ToLowerInvariant();
            if (duoi != ".jpg" && duoi != ".jpeg" && duoi != ".png")
            {
                return "Ảnh bìa phải là tệp JPG hoặc PNG.";
            }
            if (fuAnhBia.PostedFile.ContentLength > DungLuongAnhToiDa)
            {
                return "Ảnh bìa không được quá 2 MB.";
            }

            duongDan = "images/" + Guid.NewGuid().ToString("N") + duoi;
            fuAnhBia.SaveAs(Server.MapPath("~/" + duongDan));
            return null;
        }
    }
}

using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.Admin
{
    public partial class QuanLyCauHoi : Page
    {
        private int maBH;

        // Mã câu hỏi đang sửa; 0 là đang thêm mới.
        private int MaDangSua
        {
            get { return (int)(ViewState["MaDangSua"] ?? 0); }
            set { ViewState["MaDangSua"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            maBH = TrangHelper.SoTrenDiaChi("bai") ?? 0;
            if (!IsPostBack)
            {
                DataRow bai = BaiHocBLL.LayTheoMa(maBH);
                if (bai == null)
                {
                    Response.Redirect("~/Admin/KhoaHoc.aspx");
                }
                litTieuDe.Text = (string)bai["TieuDe"];
                lnkQuayLai.NavigateUrl = "~/Admin/BaiHoc.aspx?khoaHoc=" + bai["MaKH"];
                HienThi();
            }
        }

        protected void gvCauHoi_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int maCH = int.Parse((string)e.CommandArgument);
            if (e.CommandName == "ChonSua")
            {
                DataRow[] tim = CauHoiBLL.LayTheoBaiHoc(maBH).Select("MaCH = " + maCH);
                if (tim.Length > 0)
                {
                    DienBieuMau(maCH, tim[0]["NoiDung"], tim[0]["DapAnA"], tim[0]["DapAnB"], tim[0]["DapAnC"], tim[0]["DapAnDung"]);
                }
            }
            else if (e.CommandName == "Xoa")
            {
                CauHoiBLL.Xoa(maCH, maBH);
                TrangHelper.ThongBao(lblThongBao, null, "Đã xóa câu hỏi.");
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

            string loi = CauHoiBLL.Luu(new CauHoi
            {
                MaCH = MaDangSua,
                MaBH = maBH,
                NoiDung = txtNoiDung.Text,
                DapAnA = txtDapAnA.Text,
                DapAnB = txtDapAnB.Text,
                DapAnC = txtDapAnC.Text,
                DapAnDung = ddlDapAnDung.SelectedValue
            });
            if (loi == null)
            {
                HienThi();
                XoaBieuMau();
            }
            TrangHelper.ThongBao(lblThongBao, loi, "Đã lưu câu hỏi.");
        }

        protected void btnBoQua_Click(object sender, EventArgs e)
        {
            XoaBieuMau();
        }

        private void HienThi()
        {
            gvCauHoi.DataSource = CauHoiBLL.LayTheoBaiHoc(maBH);
            gvCauHoi.DataBind();
        }

        private void XoaBieuMau()
        {
            DienBieuMau(0, "", "", "", "", "A");
        }

        private void DienBieuMau(int maCH, object noiDung, object a, object b, object c, object dung)
        {
            MaDangSua = maCH;
            txtNoiDung.Text = (string)noiDung;
            txtDapAnA.Text = (string)a;
            txtDapAnB.Text = (string)b;
            txtDapAnC.Text = (string)c;
            ddlDapAnDung.SelectedValue = (string)dung;
            litBieuMau.Text = maCH == 0 ? "Thêm câu hỏi" : "Sửa câu hỏi";
            btnLuu.Text = maCH == 0 ? "Thêm" : "Lưu";
            btnBoQua.Visible = maCH != 0;
        }
    }
}

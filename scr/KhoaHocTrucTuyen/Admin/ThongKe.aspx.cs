using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;

namespace KhoaHocTrucTuyen.Admin
{
    public partial class ThongKe : Page
    {
        private const int SoNamHienThi = 5;
        private const int SoKhoaHocNoiBat = 5;
        private const double RongToiDa = 75;   // chừa chỗ cho con số cuối thanh

        // Dữ liệu vẽ đường cộng dồn, tọa độ từ 0 đến 100.
        protected string DuongVe { get; private set; }
        protected int DinhTruc { get; private set; }
        protected int SoNgay { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                for (int i = 0; i < SoNamHienThi; i++)
                {
                    ddlNam.Items.Add((DateTime.Now.Year - i).ToString());
                }
                foreach (DataRow t in ThongKeBLL.CacThang().Rows)
                {
                    ddlThang.Items.Add(new ListItem(t["Thang"] + "/" + t["Nam"], t["Nam"] + "-" + t["Thang"]));
                }
                ddlKhoaHoc.DataSource = KhoaHocBLL.LayTatCa("");
                ddlKhoaHoc.DataBind();
                ChonNamVaKhoaHoc();

                DataRow tongQuan = ThongKeBLL.LayTongQuan();
                litDoanhThu.Text = ((decimal)tongQuan["DoanhThuDuKien"]).ToString("N0") + " đ";
                litSoLuot.Text = ((int)tongQuan["SoLuotDangKy"]).ToString("N0");
                litSoHocVien.Text = ((int)tongQuan["SoHocVien"]).ToString("N0");
                litSoKhoaHoc.Text = ((int)tongQuan["SoKhoaHoc"]).ToString("N0");

                DataTable danhMuc = ThongKeBLL.TheoDanhMuc();
                gvDanhMuc.DataSource = danhMuc;
                gvDanhMuc.DataBind();
                danhMuc.DefaultView.Sort = "TongDoanhThu DESC, TenDM";
                VeThanh(rptDoanhThu, danhMuc.DefaultView.ToTable(), "TenDM", "TongDoanhThu", " đ");

                gvNoiBat.DataSource = ThongKeBLL.KhoaHocNoiBat(SoKhoaHocNoiBat);
                gvNoiBat.DataBind();
                HienThiTheoThang();
                HienThiQuaBai();
            }

            // Đường vẽ không lưu trong ViewState nên tính lại mỗi lần tải trang.
            VeDuongCongDon();
        }

        protected void ddlNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiTheoThang();
        }

        // Page_Load đã vẽ lại theo tháng vừa chọn.
        protected void ddlThang_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void ddlKhoaHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiQuaBai();
        }

        // Mở trang với năm gần nhất có dữ liệu và khóa học có nhiều lượt đăng ký nhất.
        private void ChonNamVaKhoaHoc()
        {
            if (ddlThang.Items.Count > 0)
            {
                string nam = ddlThang.Items[0].Value.Split('-')[0];
                if (ddlNam.Items.FindByValue(nam) != null)
                {
                    ddlNam.SelectedValue = nam;
                }
            }
            DataTable noiBat = ThongKeBLL.KhoaHocNoiBat(1);
            ListItem khoa = noiBat.Rows.Count == 0 ? null : ddlKhoaHoc.Items.FindByText((string)noiBat.Rows[0]["TenKH"]);
            if (khoa != null)
            {
                ddlKhoaHoc.SelectedValue = khoa.Value;
            }
        }

        private void HienThiTheoThang()
        {
            gvThang.DataSource = ThongKeBLL.TheoThang(int.Parse(ddlNam.SelectedValue));
            gvThang.DataBind();
        }

        private void HienThiQuaBai()
        {
            if (ddlKhoaHoc.SelectedValue != "")
            {
                VeThanh(rptQuaBai, ThongKeBLL.QuaTungBai(int.Parse(ddlKhoaHoc.SelectedValue)), "TieuDe", "SoHocVien", " học viên");
            }
        }

        private static void VeThanh(Repeater rpt, DataTable dt, string cotTen, string cotSo, string donVi)
        {
            decimal lonNhat = 0;
            foreach (DataRow r in dt.Rows)
            {
                lonNhat = Math.Max(lonNhat, Convert.ToDecimal(r[cotSo]));
            }

            List<object> thanh = new List<object>();
            foreach (DataRow r in dt.Rows)
            {
                decimal so = Convert.ToDecimal(r[cotSo]);
                thanh.Add(new
                {
                    Ten = r[cotTen],
                    Rong = SoCss(lonNhat == 0 ? 0 : (double)(so / lonNhat) * RongToiDa),
                    Nhan = so.ToString("N0") + donVi
                });
            }
            rpt.DataSource = thanh;
            rpt.DataBind();
        }

        private void VeDuongCongDon()
        {
            pnlDuong.Visible = ddlThang.Items.Count > 0;
            lblChuaCo.Visible = !pnlDuong.Visible;
            if (!pnlDuong.Visible)
            {
                return;
            }

            string[] chon = ddlThang.SelectedValue.Split('-');
            int nam = int.Parse(chon[0]), thang = int.Parse(chon[1]);
            DataTable theoNgay = ThongKeBLL.TheoNgay(nam, thang);
            SoNgay = DateTime.DaysInMonth(nam, thang);

            int tong = 0;
            foreach (DataRow r in theoNgay.Rows)
            {
                tong += (int)r["SoLuot"];
            }
            DinhTruc = Math.Max(2, tong + tong % 2);   // số chẵn để vạch giữa là số nguyên

            StringBuilder duong = new StringBuilder("M0 100");
            List<object> diem = new List<object>();
            int congDon = 0;
            foreach (DataRow r in theoNgay.Rows)
            {
                congDon += (int)r["SoLuot"];
                string x = SoCss(((int)r["Ngay"] - 1) * 100.0 / (SoNgay - 1));
                string y = SoCss(100 - congDon * 100.0 / DinhTruc);
                duong.Append("H" + x + "V" + y);
                diem.Add(new { X = x, Y = y, GhiChu = "Ngày " + r["Ngay"] + "/" + thang + ": thêm " + r["SoLuot"] + ", cộng dồn " + congDon });
            }

            // Tháng hiện tại chỉ vẽ đến hôm nay.
            bool thangNay = nam == DateTime.Now.Year && thang == DateTime.Now.Month;
            duong.Append("H" + SoCss(((thangNay ? DateTime.Now.Day : SoNgay) - 1) * 100.0 / (SoNgay - 1)));
            DuongVe = duong.ToString();
            rptDiem.DataSource = diem;
            rptDiem.DataBind();
        }

        // CSS và SVG dùng dấu chấm thập phân, không theo định dạng tiếng Việt.
        private static string SoCss(double so)
        {
            return so.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}

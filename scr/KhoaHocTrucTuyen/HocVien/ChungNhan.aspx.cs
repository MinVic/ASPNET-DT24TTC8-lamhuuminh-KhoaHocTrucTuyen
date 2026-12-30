using System;
using System.Data;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;

namespace KhoaHocTrucTuyen.HocVien
{
    public partial class ChungNhan : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int maKH = TrangHelper.SoTrenDiaChi("khoaHoc") ?? 0;
            DataRow giay = TienDoBLL.LayChungNhan(PhienDangNhap.MaND, maKH);
            if (giay == null)
            {
                pnlGiay.Visible = false;
                pnlChuaXong.Visible = true;
                return;
            }

            litHocVien.Text = (string)giay["HocVien"];
            litTenKH.Text = (string)giay["TenKH"];
            litGiangVien.Text = (string)giay["GiangVien"];
            litNgay.Text = ((DateTime)giay["NgayHoanThanh"]).ToString("dd/MM/yyyy");
            litMa.Text = string.Format("KH{0:00}-{1:0000}", maKH, giay["MaDK"]);
        }
    }
}

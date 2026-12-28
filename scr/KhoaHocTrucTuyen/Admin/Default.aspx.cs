using System;
using System.Data;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;

namespace KhoaHocTrucTuyen.Admin
{
    public partial class TongQuan : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataRow r = ThongKeBLL.LayTongQuan();
                litSoKhoaHoc.Text = r["SoKhoaHoc"].ToString();
                litSoHocVien.Text = r["SoHocVien"].ToString();
                litSoLuotDangKy.Text = r["SoLuotDangKy"].ToString();
                litDoanhThu.Text = ((decimal)r["DoanhThuDuKien"]).ToString("N0") + " đ";

                gvDangKy.DataSource = DangKyBLL.LayMoiNhat(10);
                gvDangKy.DataBind();
            }
        }
    }
}

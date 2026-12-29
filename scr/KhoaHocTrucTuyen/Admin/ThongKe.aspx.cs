using System;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;

namespace KhoaHocTrucTuyen.Admin
{
    public partial class ThongKe : Page
    {
        private const int SoNamHienThi = 5;
        private const int SoKhoaHocNoiBat = 5;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                for (int i = 0; i < SoNamHienThi; i++)
                {
                    ddlNam.Items.Add((DateTime.Now.Year - i).ToString());
                }

                gvDanhMuc.DataSource = ThongKeBLL.TheoDanhMuc();
                gvDanhMuc.DataBind();
                gvNoiBat.DataSource = ThongKeBLL.KhoaHocNoiBat(SoKhoaHocNoiBat);
                gvNoiBat.DataBind();
                HienThiTheoThang();
            }
        }

        protected void ddlNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiTheoThang();
        }

        private void HienThiTheoThang()
        {
            gvThang.DataSource = ThongKeBLL.TheoThang(int.Parse(ddlNam.SelectedValue));
            gvThang.DataBind();
        }
    }
}

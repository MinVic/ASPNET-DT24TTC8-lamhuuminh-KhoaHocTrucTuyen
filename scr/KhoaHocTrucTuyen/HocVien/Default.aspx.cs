using System;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;

namespace KhoaHocTrucTuyen.HocVien
{
    public partial class KhoaHocCuaToi : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gvKhoaHoc.DataSource = DangKyBLL.LayTheoHocVien(PhienDangNhap.MaND);
                gvKhoaHoc.DataBind();
            }
        }
    }
}

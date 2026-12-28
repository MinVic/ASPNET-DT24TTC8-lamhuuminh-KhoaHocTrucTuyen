using System;
using System.Data;
using System.Web.UI;
using KhoaHocTrucTuyen.BLL;

namespace KhoaHocTrucTuyen
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataTable dt = KhoaHocBLL.LayDangMo();
                litSoKhoaHoc.Text = dt.Rows.Count == 0
                    ? "Hiện chưa có khóa học nào."
                    : "Có " + dt.Rows.Count + " khóa học dành cho bạn.";
                rptKhoaHoc.DataSource = dt;
                rptKhoaHoc.DataBind();
            }
        }

        protected string DuongDanAnh(object anhBia)
        {
            string tep = anhBia as string;
            return ResolveUrl("~/" + (string.IsNullOrEmpty(tep) ? "images/mac-dinh.jpg" : tep));
        }

        protected string HocPhi(object hocPhi)
        {
            decimal soTien = (decimal)hocPhi;
            return soTien == 0 ? "Miễn phí" : soTien.ToString("N0") + " đ";
        }

        protected string DanhGia(object diem)
        {
            return diem == DBNull.Value ? "Chưa có đánh giá" : ((decimal)diem).ToString("0.0") + "/5 sao";
        }
    }
}

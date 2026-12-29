using System.Web;
using System.Web.UI.WebControls;

namespace KhoaHocTrucTuyen.Common
{
    /// <summary>Các thao tác dùng chung ở nhiều trang.</summary>
    public static class TrangHelper
    {
        /// <summary>Đọc số nguyên từ địa chỉ trang; null nếu thiếu hoặc không phải số.</summary>
        public static int? SoTrenDiaChi(string ten)
        {
            int so;
            return int.TryParse(HttpContext.Current.Request.QueryString[ten], out so) ? so : (int?)null;
        }

        /// <summary>Hiện thông báo lỗi nếu loi khác null, ngược lại hiện câu thành công.</summary>
        public static void ThongBao(Label lbl, string loi, string thanhCong)
        {
            lbl.Text = HttpUtility.HtmlEncode(loi ?? thanhCong);
            lbl.CssClass = "d-block alert alert-" + (loi == null ? "success" : "danger");
            lbl.Visible = true;
        }

        /// <summary>Trả mã 404 nhưng vẫn hiện nội dung của trang.</summary>
        public static void DanhDauKhongTimThay()
        {
            HttpContext.Current.Response.StatusCode = 404;
            HttpContext.Current.Response.TrySkipIisCustomErrors = true;
        }
    }
}

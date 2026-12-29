using System.Data;
using System.Web.UI;

namespace KhoaHocTrucTuyen.Controls
{
    /// <summary>Danh sách khóa học dạng thẻ, dùng ở trang chủ và trang tìm kiếm.</summary>
    public partial class DanhSachKhoaHoc : UserControl
    {
        public void HienThi(DataTable khoaHoc)
        {
            rptKhoaHoc.DataSource = khoaHoc;
            rptKhoaHoc.DataBind();
        }
    }
}

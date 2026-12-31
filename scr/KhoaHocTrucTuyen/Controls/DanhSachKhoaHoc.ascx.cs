using System.Data;
using System.Web.UI;

namespace KhoaHocTrucTuyen.Controls
{
    /// <summary>Danh sách khóa học dạng thẻ, dùng ở trang chủ và trang tìm kiếm.</summary>
    public partial class DanhSachKhoaHoc : UserControl
    {
        /// <summary>Xếp thành một dãy kéo ngang được thay vì dạng lưới.</summary>
        public bool DangTruot { get; set; }

        public void HienThi(DataTable khoaHoc)
        {
            rptKhoaHoc.DataSource = khoaHoc;
            rptKhoaHoc.DataBind();
        }
    }
}

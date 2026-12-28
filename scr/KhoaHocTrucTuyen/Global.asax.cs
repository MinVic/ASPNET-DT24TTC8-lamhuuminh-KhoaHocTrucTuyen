using System;
using System.Web;
using KhoaHocTrucTuyen.Common;

namespace KhoaHocTrucTuyen
{
    public class Global : HttpApplication
    {
        // Chạy ngay sau khi ASP.NET đọc vé xác thực và trước bước phân quyền.
        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            PhienDangNhap.GanVaiTro();
        }
    }
}

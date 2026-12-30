using System.Web;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;

namespace KhoaHocTrucTuyen.HocVien
{
    /// <summary>
    /// Nhận vị trí đang xem của video từ Scripts/hoc-tap.js, trả về số giây máy chủ công nhận.
    /// HocVien/Web.config đã chặn người không phải học viên.
    /// </summary>
    public class GhiTienDo : IHttpHandler
    {
        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            HttpRequest yeuCau = context.Request;
            int maKH, maBH, viTri;

            // Trang web khác không gửi kèm được tiêu đề riêng này, nên không giả mạo được yêu cầu (CSRF).
            if (yeuCau.HttpMethod != "POST" || yeuCau.Headers["X-Hoc-Tap"] != "1"
                || !int.TryParse(yeuCau.Form["khoaHoc"], out maKH)
                || !int.TryParse(yeuCau.Form["bai"], out maBH)
                || !int.TryParse(yeuCau.Form["viTri"], out viTri))
            {
                context.Response.StatusCode = 400;
                return;
            }

            int daXem = PhienDangNhap.ConHieuLuc() ? TienDoBLL.GhiGiayDaXem(PhienDangNhap.MaND, maKH, maBH, viTri) : -1;
            if (daXem < 0)
            {
                context.Response.StatusCode = 403;
                return;
            }
            context.Response.ContentType = "text/plain";
            context.Response.Write(daXem);
        }
    }
}

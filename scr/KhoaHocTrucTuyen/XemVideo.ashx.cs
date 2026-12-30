using System;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen
{
    /// <summary>
    /// Gửi video của một bài học. Khách chỉ xem được bài xem thử; học viên chỉ xem được
    /// bài đã mở của khóa đã đăng ký; quản trị viên xem được mọi bài.
    /// </summary>
    public class XemVideo : IHttpHandler
    {
        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            DataRow bai = BaiHocBLL.LayTheoMa(TrangHelper.SoTrenDiaChi("bai") ?? 0);
            if (bai == null || !DuocXem(context, bai))
            {
                context.Response.StatusCode = bai == null ? 404 : 403;
                return;
            }
            string duongDan = ThuMucVideo.DuongDan(bai["LinkVideo"] as string);
            if (duongDan == null)
            {
                context.Response.StatusCode = 404;
                return;
            }
            GuiTep(context, duongDan);
        }

        private static bool DuocXem(HttpContext context, DataRow bai)
        {
            if ((bool)bai["MienPhiXemThu"] && KhoaHocBLL.DangMo(KhoaHocBLL.LayTheoMa((int)bai["MaKH"])))
            {
                return true;
            }
            if (!context.Request.IsAuthenticated || !PhienDangNhap.ConHieuLuc())
            {
                return false;
            }
            return context.User.IsInRole(VaiTro.Admin)
                || (context.User.IsInRole(VaiTro.HocVien)
                    && TienDoBLL.LayBaiDuocMo(PhienDangNhap.MaND, (int)bai["MaKH"], (int)bai["MaBH"]) != null);
        }

        // Trình duyệt xin từng đoạn (Range) để tua được video mà không tải cả tệp.
        private static void GuiTep(HttpContext context, string duongDan)
        {
            HttpResponse tra = context.Response;
            long tong = new FileInfo(duongDan).Length;
            long dau = 0, cuoi = tong - 1;

            Match doan = Regex.Match(context.Request.Headers["Range"] ?? "", @"^bytes=(\d{0,18})-(\d{0,18})$");
            if (doan.Success && doan.Value != "bytes=-")
            {
                string tu = doan.Groups[1].Value, den = doan.Groups[2].Value;
                if (tu == "")
                {
                    dau = Math.Max(0, tong - long.Parse(den));   // chỉ xin phần cuối tệp
                }
                else
                {
                    dau = long.Parse(tu);
                    cuoi = den == "" ? cuoi : Math.Min(cuoi, long.Parse(den));
                }
                if (dau > cuoi)
                {
                    tra.StatusCode = 416;
                    tra.AddHeader("Content-Range", "bytes */" + tong);
                    return;
                }
                tra.StatusCode = 206;
                tra.AddHeader("Content-Range", "bytes " + dau + "-" + cuoi + "/" + tong);
            }

            tra.ContentType = "video/mp4";
            tra.Cache.SetCacheability(HttpCacheability.Private);
            tra.AddHeader("Accept-Ranges", "bytes");
            tra.AddHeader("Content-Length", (cuoi - dau + 1).ToString());
            if (context.Request.HttpMethod != "HEAD")
            {
                tra.TransmitFile(duongDan, dau, cuoi - dau + 1);
            }
        }
    }
}

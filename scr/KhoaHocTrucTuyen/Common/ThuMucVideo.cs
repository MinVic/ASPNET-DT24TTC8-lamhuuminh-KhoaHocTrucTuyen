using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Hosting;

namespace KhoaHocTrucTuyen.Common
{
    /// <summary>
    /// Tệp video bài học. Thư mục App_Data không tải trực tiếp được từ trình duyệt,
    /// nên người xem phải đi qua XemVideo.ashx, nơi kiểm tra quyền.
    /// </summary>
    public static class ThuMucVideo
    {
        private static readonly Regex TenHopLe = new Regex(@"^[a-z0-9-]+\.mp4$");

        /// <summary>Đường dẫn trên đĩa, hoặc null nếu tên không hợp lệ hay không có tệp.</summary>
        public static string DuongDan(string tenTep)
        {
            if (tenTep == null || !TenHopLe.IsMatch(tenTep))
            {
                return null;
            }
            string duongDan = Path.Combine(HostingEnvironment.MapPath("~/App_Data/videos"), tenTep);
            return File.Exists(duongDan) ? duongDan : null;
        }

        /// <summary>Lưu tệp tải lên với tên ngẫu nhiên. Trả về null nếu thành công, ngược lại là lý do.</summary>
        public static string Luu(HttpPostedFile tep, out string tenTep, out int soGiay)
        {
            tenTep = null;
            int? doDai = DocSoGiay(tep.InputStream);
            soGiay = doDai ?? 0;
            if (Path.GetExtension(tep.FileName).ToLowerInvariant() != ".mp4" || doDai == null)
            {
                return "Video phải là tệp MP4.";
            }

            string thuMuc = HostingEnvironment.MapPath("~/App_Data/videos");
            Directory.CreateDirectory(thuMuc);
            tenTep = Guid.NewGuid().ToString("N") + ".mp4";
            tep.InputStream.Position = 0;
            using (FileStream ghi = File.Create(Path.Combine(thuMuc, tenTep)))
            {
                tep.InputStream.CopyTo(ghi);
            }
            return null;
        }

        /// <summary>Độ dài của video, đọc từ khối moov/mvhd trong tệp MP4; null nếu không phải MP4.</summary>
        public static int? DocSoGiay(Stream tep)
        {
            tep.Position = 0;
            long cuoi = tep.Length;
            while (tep.Position + 8 <= cuoi)
            {
                long dau = tep.Position;
                long doDai = DocSo(tep, 4);
                string loai = Encoding.ASCII.GetString(DocByte(tep, 4));
                if (doDai == 1 && dau + 16 <= cuoi)
                {
                    doDai = DocSo(tep, 8);
                }
                if (loai == "moov")
                {
                    continue;   // đi vào bên trong khối để tìm mvhd
                }
                if (loai == "mvhd")
                {
                    if (tep.Position + 32 > cuoi)
                    {
                        return null;
                    }
                    bool so64Bit = DocSo(tep, 4) >> 24 == 1;
                    DocByte(tep, so64Bit ? 16 : 8);   // ngày tạo và ngày sửa
                    long donVi = DocSo(tep, 4);
                    long tong = DocSo(tep, so64Bit ? 8 : 4);
                    long soGiay = donVi == 0 ? 0 : tong / donVi;
                    return soGiay > 0 && soGiay < int.MaxValue ? (int)soGiay : (int?)null;
                }
                if (doDai < 8 || doDai > cuoi - dau)
                {
                    return null;
                }
                tep.Position = dau + doDai;
            }
            return null;
        }

        private static byte[] DocByte(Stream tep, int soByte)
        {
            byte[] kq = new byte[soByte];
            int daDoc = 0, lan;
            while (daDoc < soByte && (lan = tep.Read(kq, daDoc, soByte - daDoc)) > 0)
            {
                daDoc += lan;
            }
            return kq;
        }

        private static long DocSo(Stream tep, int soByte)
        {
            long kq = 0;
            foreach (byte b in DocByte(tep, soByte))
            {
                kq = (kq << 8) | b;
            }
            return kq;
        }
    }
}

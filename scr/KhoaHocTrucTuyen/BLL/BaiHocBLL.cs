using System;
using System.Data;
using KhoaHocTrucTuyen.DAL;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.BLL
{
    public static class BaiHocBLL
    {
        public static DataTable LayTheoKhoaHoc(int maKH)
        {
            return BaiHocDAL.LayTheoKhoaHoc(maKH);
        }

        /// <summary>Một bài học kèm tên khóa học, hoặc null nếu không có.</summary>
        public static DataRow LayTheoMa(int maBH)
        {
            return BaiHocDAL.LayTheoMa(maBH);
        }

        /// <summary>Thêm mới khi MaBH bằng 0, ngược lại là sửa. Trả về null nếu thành công.</summary>
        public static string Luu(BaiHoc bh)
        {
            bh.TieuDe = bh.TieuDe.Trim();
            bh.LinkVideo = bh.LinkVideo.Trim();
            if (bh.TieuDe == "" || bh.TieuDe.Length > 200)
            {
                return "Tiêu đề phải có từ 1 đến 200 ký tự.";
            }
            if (bh.ThuTu < 1 || bh.ThoiLuongPhut < 1)
            {
                return "Thứ tự và thời lượng phải từ 1 trở lên.";
            }
            if (bh.SoGiayVideo == null && bh.LinkVideo != "" && (bh.LinkVideo.Length > 300 || !LaDiaChiWeb(bh.LinkVideo)))
            {
                return "Liên kết video phải là địa chỉ bắt đầu bằng http:// hoặc https://, không quá 300 ký tự.";
            }

            switch (bh.MaBH == 0 ? BaiHocDAL.Them(bh) : BaiHocDAL.Sua(bh))
            {
                case KetQuaGhi.TrungDuLieu:
                    return "Khóa học đã có bài mang số thứ tự " + bh.ThuTu + ".";
                case KetQuaGhi.ViPhamKhoaNgoai:
                    return "Khóa học không còn tồn tại.";
                default:
                    return null;
            }
        }

        public static void Xoa(int maBH)
        {
            BaiHocDAL.Xoa(maBH);
        }

        private static bool LaDiaChiWeb(string diaChi)
        {
            Uri uri;
            return Uri.TryCreate(diaChi, UriKind.Absolute, out uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}

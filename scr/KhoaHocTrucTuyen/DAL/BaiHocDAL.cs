using System.Data;
using System.Data.SqlClient;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.DAL
{
    public static class BaiHocDAL
    {
        public static DataTable LayTheoKhoaHoc(int maKH)
        {
            return DbHelper.LayBang(
                @"SELECT MaBH, MaKH, TieuDe, ThuTu, LinkVideo, SoGiayVideo, NoiDung, ThoiLuongPhut, MienPhiXemThu,
                         (SELECT COUNT(*) FROM dbo.CauHoi ch WHERE ch.MaBH = bh.MaBH) AS SoCauHoi
                  FROM dbo.BaiHoc bh WHERE MaKH = @maKH ORDER BY ThuTu",
                DbHelper.SoThamSo("@maKH", maKH));
        }

        /// <summary>Một bài học kèm tên khóa học, hoặc null nếu không có.</summary>
        public static DataRow LayTheoMa(int maBH)
        {
            DataTable dt = DbHelper.LayBang(
                @"SELECT bh.MaBH, bh.MaKH, bh.TieuDe, bh.LinkVideo, bh.SoGiayVideo, bh.MienPhiXemThu, kh.TenKH
                  FROM dbo.BaiHoc bh JOIN dbo.KhoaHoc kh ON bh.MaKH = kh.MaKH
                  WHERE bh.MaBH = @maBH",
                DbHelper.SoThamSo("@maBH", maBH));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        public static KetQuaGhi Them(BaiHoc bh)
        {
            return DbHelper.GhiDuLieu(
                @"INSERT INTO dbo.BaiHoc (MaKH, TieuDe, ThuTu, LinkVideo, SoGiayVideo, NoiDung, ThoiLuongPhut, MienPhiXemThu)
                  VALUES (@maKH, @tieuDe, @thuTu, @linkVideo, @soGiayVideo, @noiDung, @thoiLuongPhut, @mienPhiXemThu)",
                TaoThamSo(bh));
        }

        public static KetQuaGhi Sua(BaiHoc bh)
        {
            return DbHelper.GhiDuLieu(
                @"UPDATE dbo.BaiHoc
                  SET TieuDe = @tieuDe, ThuTu = @thuTu, LinkVideo = @linkVideo, SoGiayVideo = @soGiayVideo, NoiDung = @noiDung,
                      ThoiLuongPhut = @thoiLuongPhut, MienPhiXemThu = @mienPhiXemThu
                  WHERE MaBH = @maBH AND MaKH = @maKH",
                TaoThamSo(bh));
        }

        public static void Xoa(int maBH)
        {
            DbHelper.ThucThi("DELETE FROM dbo.BaiHoc WHERE MaBH = @maBH", DbHelper.SoThamSo("@maBH", maBH));
        }

        private static SqlParameter[] TaoThamSo(BaiHoc bh)
        {
            return new[]
            {
                DbHelper.SoThamSo("@maBH", bh.MaBH),
                DbHelper.SoThamSo("@maKH", bh.MaKH),
                DbHelper.ChuoiThamSo("@tieuDe", 200, bh.TieuDe),
                DbHelper.SoThamSo("@thuTu", bh.ThuTu),
                DbHelper.ChuoiThamSo("@linkVideo", 300, bh.LinkVideo),
                DbHelper.SoThamSo("@soGiayVideo", bh.SoGiayVideo),
                DbHelper.ChuoiThamSo("@noiDung", -1, bh.NoiDung),   // -1 là NVARCHAR(MAX)
                DbHelper.SoThamSo("@thoiLuongPhut", bh.ThoiLuongPhut),
                DbHelper.ThamSo("@mienPhiXemThu", SqlDbType.Bit, bh.MienPhiXemThu)
            };
        }
    }
}

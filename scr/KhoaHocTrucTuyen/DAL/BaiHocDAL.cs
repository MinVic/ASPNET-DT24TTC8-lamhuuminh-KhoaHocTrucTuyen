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
                @"SELECT MaBH, MaKH, TieuDe, ThuTu, LinkVideo, NoiDung, ThoiLuongPhut, MienPhiXemThu
                  FROM dbo.BaiHoc WHERE MaKH = @maKH ORDER BY ThuTu",
                DbHelper.SoThamSo("@maKH", maKH));
        }

        public static KetQuaGhi Them(BaiHoc bh)
        {
            return DbHelper.GhiDuLieu(
                @"INSERT INTO dbo.BaiHoc (MaKH, TieuDe, ThuTu, LinkVideo, NoiDung, ThoiLuongPhut, MienPhiXemThu)
                  VALUES (@maKH, @tieuDe, @thuTu, @linkVideo, @noiDung, @thoiLuongPhut, @mienPhiXemThu)",
                TaoThamSo(bh));
        }

        public static KetQuaGhi Sua(BaiHoc bh)
        {
            return DbHelper.GhiDuLieu(
                @"UPDATE dbo.BaiHoc
                  SET TieuDe = @tieuDe, ThuTu = @thuTu, LinkVideo = @linkVideo, NoiDung = @noiDung,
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
                DbHelper.ChuoiThamSo("@noiDung", -1, bh.NoiDung),   // -1 là NVARCHAR(MAX)
                DbHelper.SoThamSo("@thoiLuongPhut", bh.ThoiLuongPhut),
                DbHelper.ThamSo("@mienPhiXemThu", SqlDbType.Bit, bh.MienPhiXemThu)
            };
        }
    }
}

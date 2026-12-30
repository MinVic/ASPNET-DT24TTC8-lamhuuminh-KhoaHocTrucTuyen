using System.Data;
using System.Data.SqlClient;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.DAL
{
    public static class CauHoiDAL
    {
        public static DataTable LayTheoBaiHoc(int maBH)
        {
            return DbHelper.LayBang(
                @"SELECT MaCH, MaBH, NoiDung, DapAnA, DapAnB, DapAnC, DapAnDung
                  FROM dbo.CauHoi WHERE MaBH = @maBH ORDER BY MaCH",
                DbHelper.SoThamSo("@maBH", maBH));
        }

        public static KetQuaGhi Them(CauHoi ch)
        {
            return DbHelper.GhiDuLieu(
                @"INSERT INTO dbo.CauHoi (MaBH, NoiDung, DapAnA, DapAnB, DapAnC, DapAnDung)
                  VALUES (@maBH, @noiDung, @dapAnA, @dapAnB, @dapAnC, @dapAnDung)",
                TaoThamSo(ch));
        }

        public static KetQuaGhi Sua(CauHoi ch)
        {
            return DbHelper.GhiDuLieu(
                @"UPDATE dbo.CauHoi
                  SET NoiDung = @noiDung, DapAnA = @dapAnA, DapAnB = @dapAnB, DapAnC = @dapAnC, DapAnDung = @dapAnDung
                  WHERE MaCH = @maCH AND MaBH = @maBH",
                TaoThamSo(ch));
        }

        public static void Xoa(int maCH, int maBH)
        {
            DbHelper.ThucThi("DELETE FROM dbo.CauHoi WHERE MaCH = @maCH AND MaBH = @maBH",
                DbHelper.SoThamSo("@maCH", maCH), DbHelper.SoThamSo("@maBH", maBH));
        }

        private static SqlParameter[] TaoThamSo(CauHoi ch)
        {
            return new[]
            {
                DbHelper.SoThamSo("@maCH", ch.MaCH),
                DbHelper.SoThamSo("@maBH", ch.MaBH),
                DbHelper.ChuoiThamSo("@noiDung", 500, ch.NoiDung),
                DbHelper.ChuoiThamSo("@dapAnA", 300, ch.DapAnA),
                DbHelper.ChuoiThamSo("@dapAnB", 300, ch.DapAnB),
                DbHelper.ChuoiThamSo("@dapAnC", 300, ch.DapAnC),
                DbHelper.ChuoiThamSo("@dapAnDung", 1, ch.DapAnDung)
            };
        }
    }
}

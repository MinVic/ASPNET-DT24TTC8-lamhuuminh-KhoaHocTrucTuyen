using System.Data;
using System.Data.SqlClient;

namespace KhoaHocTrucTuyen.DAL
{
    public static class DanhGiaDAL
    {
        public static DataTable LayTheoKhoaHoc(int maKH)
        {
            return DbHelper.LayBang(
                @"SELECT dg.MaND, nd.HoTen, dg.SoSao, dg.NhanXet, dg.NgayDanhGia
                  FROM dbo.DanhGia dg
                  JOIN dbo.NguoiDung nd ON dg.MaND = nd.MaND
                  WHERE dg.MaKH = @maKH
                  ORDER BY dg.NgayDanhGia DESC",
                DbHelper.SoThamSo("@maKH", maKH));
        }

        /// <summary>Cập nhật đánh giá cũ của học viên. Trả về số dòng thay đổi.</summary>
        public static int Sua(int maND, int maKH, int soSao, string nhanXet)
        {
            return DbHelper.ThucThi(
                @"UPDATE dbo.DanhGia SET SoSao = @soSao, NhanXet = @nhanXet, NgayDanhGia = GETDATE()
                  WHERE MaND = @maND AND MaKH = @maKH",
                TaoThamSo(maND, maKH, soSao, nhanXet));
        }

        public static KetQuaGhi Them(int maND, int maKH, int soSao, string nhanXet)
        {
            return DbHelper.GhiDuLieu(
                @"INSERT INTO dbo.DanhGia (MaND, MaKH, SoSao, NhanXet)
                  VALUES (@maND, @maKH, @soSao, @nhanXet)",
                TaoThamSo(maND, maKH, soSao, nhanXet));
        }

        private static SqlParameter[] TaoThamSo(int maND, int maKH, int soSao, string nhanXet)
        {
            return new[]
            {
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maKH", maKH),
                DbHelper.ThamSo("@soSao", SqlDbType.TinyInt, soSao),
                DbHelper.ChuoiThamSo("@nhanXet", 500, nhanXet)
            };
        }
    }
}

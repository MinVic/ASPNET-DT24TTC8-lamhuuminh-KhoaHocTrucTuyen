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

        /// <summary>Các nhận xét mới nhất của những khóa học đang mở, cho trang chủ.</summary>
        public static DataTable LayMoiNhat(int soDong)
        {
            return DbHelper.LayBang(
                @"SELECT TOP (@soDong) nd.HoTen, kh.TenKH, dg.SoSao, dg.NhanXet
                  FROM dbo.DanhGia dg
                  JOIN dbo.NguoiDung nd ON dg.MaND = nd.MaND
                  JOIN dbo.KhoaHoc kh   ON dg.MaKH = kh.MaKH
                  JOIN dbo.DanhMuc dm   ON kh.MaDM = dm.MaDM
                  WHERE dg.NhanXet <> N'' AND kh.TrangThai = 1 AND dm.TrangThai = 1
                  ORDER BY dg.NgayDanhGia DESC, dg.MaDG DESC",
                DbHelper.SoThamSo("@soDong", soDong));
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

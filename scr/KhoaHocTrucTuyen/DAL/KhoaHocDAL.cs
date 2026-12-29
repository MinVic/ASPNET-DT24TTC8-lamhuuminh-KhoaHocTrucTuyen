using System.Data;
using System.Data.SqlClient;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.DAL
{
    public static class KhoaHocDAL
    {
        // Điểm trung bình và số học viên được tính từ dữ liệu gốc, không lưu thành cột.
        private const string CotVaBang =
            @"SELECT kh.MaKH, kh.TenKH, kh.MoTaNgan, kh.MoTaChiTiet, kh.AnhBia, kh.TrinhDo, kh.HocPhi,
                     kh.ThoiLuongGio, kh.MaDM, kh.MaGiangVien, kh.TrangThai,
                     dm.TenDM, dm.TrangThai AS TrangThaiDM, gv.HoTen AS GiangVien,
                     (SELECT AVG(CAST(dg.SoSao AS DECIMAL(4,2)))
                      FROM dbo.DanhGia dg WHERE dg.MaKH = kh.MaKH) AS DiemTrungBinh,
                     (SELECT COUNT(*) FROM dbo.DangKyKhoaHoc dk
                      WHERE dk.MaKH = kh.MaKH AND dk.TrangThai <> N'Đã hủy') AS SoHocVien
              FROM dbo.KhoaHoc kh
              JOIN dbo.DanhMuc dm   ON kh.MaDM = dm.MaDM
              JOIN dbo.NguoiDung gv ON kh.MaGiangVien = gv.MaND ";

        /// <summary>
        /// Tìm tương đối các khóa học đang mở. Điều kiện lọc là null thì được bỏ qua.
        /// </summary>
        public static DataTable TimKiem(string mauTimKiem, int? maDM, string trinhDo)
        {
            return DbHelper.LayBang(CotVaBang +
                @"WHERE kh.TrangThai = 1 AND dm.TrangThai = 1
                    AND (@maDM IS NULL OR kh.MaDM = @maDM)
                    AND (@trinhDo IS NULL OR kh.TrinhDo = @trinhDo)
                    AND (kh.TenKH    LIKE @tuKhoa ESCAPE '\'
                      OR kh.MoTaNgan LIKE @tuKhoa ESCAPE '\'
                      OR gv.HoTen    LIKE @tuKhoa ESCAPE '\')
                  ORDER BY kh.NgayTao DESC, kh.MaKH DESC",
                DbHelper.SoThamSo("@maDM", maDM),
                DbHelper.ChuoiThamSo("@trinhDo", 30, trinhDo),
                DbHelper.ChuoiThamSo("@tuKhoa", 210, mauTimKiem));
        }

        /// <summary>Mọi khóa học, kể cả đang ẩn, cho trang quản trị.</summary>
        public static DataTable LayTatCa(string mauTimKiem)
        {
            return DbHelper.LayBang(CotVaBang +
                @"WHERE kh.TenKH LIKE @tuKhoa ESCAPE '\' OR gv.HoTen LIKE @tuKhoa ESCAPE '\'
                  ORDER BY kh.MaKH DESC",
                DbHelper.ChuoiThamSo("@tuKhoa", 210, mauTimKiem));
        }

        /// <summary>Một khóa học, hoặc null nếu không có.</summary>
        public static DataRow LayTheoMa(int maKH)
        {
            DataTable dt = DbHelper.LayBang(CotVaBang + "WHERE kh.MaKH = @maKH",
                DbHelper.SoThamSo("@maKH", maKH));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        public static KetQuaGhi Them(KhoaHoc kh)
        {
            return DbHelper.GhiDuLieu(
                @"INSERT INTO dbo.KhoaHoc (TenKH, MoTaNgan, MoTaChiTiet, AnhBia, TrinhDo, HocPhi,
                                           ThoiLuongGio, MaDM, MaGiangVien, TrangThai)
                  VALUES (@tenKH, @moTaNgan, @moTaChiTiet, @anhBia, @trinhDo, @hocPhi,
                          @thoiLuongGio, @maDM, @maGiangVien, @trangThai)",
                TaoThamSo(kh));
        }

        public static KetQuaGhi Sua(KhoaHoc kh)
        {
            return DbHelper.GhiDuLieu(
                @"UPDATE dbo.KhoaHoc
                  SET TenKH = @tenKH, MoTaNgan = @moTaNgan, MoTaChiTiet = @moTaChiTiet, AnhBia = @anhBia,
                      TrinhDo = @trinhDo, HocPhi = @hocPhi, ThoiLuongGio = @thoiLuongGio,
                      MaDM = @maDM, MaGiangVien = @maGiangVien, TrangThai = @trangThai
                  WHERE MaKH = @maKH",
                TaoThamSo(kh));
        }

        /// <summary>Xóa khóa học. Khóa ngoại từ chối nếu khóa học đã có lượt đăng ký.</summary>
        public static KetQuaGhi Xoa(int maKH)
        {
            return DbHelper.GhiDuLieu("DELETE FROM dbo.KhoaHoc WHERE MaKH = @maKH",
                DbHelper.SoThamSo("@maKH", maKH));
        }

        /// <summary>Đổi qua lại giữa đang mở và ẩn.</summary>
        public static void DoiTrangThai(int maKH)
        {
            DbHelper.ThucThi("UPDATE dbo.KhoaHoc SET TrangThai = 1 - TrangThai WHERE MaKH = @maKH",
                DbHelper.SoThamSo("@maKH", maKH));
        }

        private static SqlParameter[] TaoThamSo(KhoaHoc kh)
        {
            return new[]
            {
                DbHelper.SoThamSo("@maKH", kh.MaKH),
                DbHelper.ChuoiThamSo("@tenKH", 200, kh.TenKH),
                DbHelper.ChuoiThamSo("@moTaNgan", 500, kh.MoTaNgan),
                DbHelper.ChuoiThamSo("@moTaChiTiet", -1, kh.MoTaChiTiet),   // -1 là NVARCHAR(MAX)
                DbHelper.ChuoiThamSo("@anhBia", 255, kh.AnhBia),
                DbHelper.ChuoiThamSo("@trinhDo", 30, kh.TrinhDo),
                DbHelper.ThamSo("@hocPhi", SqlDbType.Decimal, kh.HocPhi),
                DbHelper.ThamSo("@thoiLuongGio", SqlDbType.Decimal, kh.ThoiLuongGio),
                DbHelper.SoThamSo("@maDM", kh.MaDM),
                DbHelper.SoThamSo("@maGiangVien", kh.MaGiangVien),
                DbHelper.ThamSo("@trangThai", SqlDbType.Bit, kh.TrangThai)
            };
        }
    }
}

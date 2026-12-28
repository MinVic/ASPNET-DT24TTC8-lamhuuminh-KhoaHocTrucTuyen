using System.Data;

namespace KhoaHocTrucTuyen.DAL
{
    public static class DangKyDAL
    {
        /// <summary>Các khóa học một học viên đã đăng ký.</summary>
        public static DataTable LayTheoHocVien(int maND)
        {
            return DbHelper.LayBang(
                @"SELECT kh.TenKH, gv.HoTen AS GiangVien, dk.NgayDangKy, dk.HocPhiLucDK, dk.TrangThai
                  FROM dbo.DangKyKhoaHoc dk
                  JOIN dbo.KhoaHoc kh   ON dk.MaKH = kh.MaKH
                  JOIN dbo.NguoiDung gv ON kh.MaGiangVien = gv.MaND
                  WHERE dk.MaND = @maND
                  ORDER BY dk.NgayDangKy DESC",
                DbHelper.SoThamSo("@maND", maND));
        }

        /// <summary>Các lượt đăng ký mới nhất của toàn hệ thống.</summary>
        public static DataTable LayMoiNhat(int soDong)
        {
            return DbHelper.LayBang(
                @"SELECT TOP (@soDong) hv.HoTen AS HocVien, kh.TenKH, dk.NgayDangKy, dk.HocPhiLucDK, dk.TrangThai
                  FROM dbo.DangKyKhoaHoc dk
                  JOIN dbo.NguoiDung hv ON dk.MaND = hv.MaND
                  JOIN dbo.KhoaHoc kh   ON dk.MaKH = kh.MaKH
                  ORDER BY dk.NgayDangKy DESC",
                DbHelper.SoThamSo("@soDong", soDong));
        }
    }
}

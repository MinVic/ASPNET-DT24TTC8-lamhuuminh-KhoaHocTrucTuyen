using System;
using System.Data;

namespace KhoaHocTrucTuyen.DAL
{
    public static class ThongKeDAL
    {
        /// <summary>Một dòng gồm các số tổng hợp cho trang quản trị.</summary>
        public static DataRow LayTongQuan()
        {
            return DbHelper.LayBang(
                @"SELECT (SELECT COUNT(*) FROM dbo.KhoaHoc) AS SoKhoaHoc,
                         (SELECT COUNT(*) FROM dbo.NguoiDung WHERE VaiTro = N'HocVien') AS SoHocVien,
                         COUNT(*) AS SoLuotDangKy,
                         ISNULL(SUM(HocPhiLucDK), 0) AS DoanhThuDuKien
                  FROM dbo.DangKyKhoaHoc
                  WHERE TrangThai <> N'Đã hủy'").Rows[0];
        }

        /// <summary>Số khóa học, lượt đăng ký và doanh thu dự kiến của từng danh mục.</summary>
        public static DataTable TheoDanhMuc()
        {
            return DbHelper.LayBang(
                @"SELECT dm.TenDM,
                         COUNT(DISTINCT kh.MaKH)        AS SoKhoaHoc,
                         COUNT(dk.MaDK)                 AS TongLuotDangKy,
                         ISNULL(SUM(dk.HocPhiLucDK), 0) AS TongDoanhThu
                  FROM dbo.DanhMuc dm
                  LEFT JOIN dbo.KhoaHoc kh       ON dm.MaDM = kh.MaDM
                  LEFT JOIN dbo.DangKyKhoaHoc dk ON kh.MaKH = dk.MaKH
                                                AND dk.TrangThai <> N'Đã hủy'
                  GROUP BY dm.TenDM
                  ORDER BY TongLuotDangKy DESC, dm.TenDM");
        }

        /// <summary>Lượt đăng ký theo tháng, từ tuNgay đến trước denNgay.</summary>
        public static DataTable TheoThang(DateTime tuNgay, DateTime denNgay)
        {
            return DbHelper.LayBang(
                @"SELECT YEAR(NgayDangKy) AS Nam, MONTH(NgayDangKy) AS Thang,
                         COUNT(*) AS SoLuot, SUM(HocPhiLucDK) AS DoanhThu
                  FROM dbo.DangKyKhoaHoc
                  WHERE TrangThai <> N'Đã hủy'
                    AND NgayDangKy >= @tuNgay AND NgayDangKy < @denNgay
                  GROUP BY YEAR(NgayDangKy), MONTH(NgayDangKy)
                  ORDER BY Nam, Thang",
                DbHelper.ThamSo("@tuNgay", SqlDbType.DateTime, tuNgay),
                DbHelper.ThamSo("@denNgay", SqlDbType.DateTime, denNgay));
        }

        /// <summary>Lượt đăng ký theo từng ngày, từ tuNgay đến trước denNgay.</summary>
        public static DataTable TheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            return DbHelper.LayBang(
                @"SELECT DAY(NgayDangKy) AS Ngay, COUNT(*) AS SoLuot
                  FROM dbo.DangKyKhoaHoc
                  WHERE TrangThai <> N'Đã hủy'
                    AND NgayDangKy >= @tuNgay AND NgayDangKy < @denNgay
                  GROUP BY DAY(NgayDangKy)
                  ORDER BY Ngay",
                DbHelper.ThamSo("@tuNgay", SqlDbType.DateTime, tuNgay),
                DbHelper.ThamSo("@denNgay", SqlDbType.DateTime, denNgay));
        }

        /// <summary>Các tháng có lượt đăng ký, mới nhất trước.</summary>
        public static DataTable CacThang()
        {
            return DbHelper.LayBang(
                @"SELECT DISTINCT YEAR(NgayDangKy) AS Nam, MONTH(NgayDangKy) AS Thang
                  FROM dbo.DangKyKhoaHoc WHERE TrangThai <> N'Đã hủy'
                  ORDER BY Nam DESC, Thang DESC");
        }

        /// <summary>Số học viên đã qua từng bài của một khóa học, không tính lượt đăng ký đã hủy.</summary>
        public static DataTable QuaTungBai(int maKH)
        {
            return DbHelper.LayBang(
                @"SELECT bh.TieuDe,
                         (SELECT COUNT(*) FROM dbo.TienDoBaiHoc td
                          JOIN dbo.DangKyKhoaHoc dk ON dk.MaND = td.MaND AND dk.MaKH = bh.MaKH
                          WHERE td.MaBH = bh.MaBH AND td.NgayQua IS NOT NULL AND dk.TrangThai <> N'Đã hủy') AS SoHocVien
                  FROM dbo.BaiHoc bh WHERE bh.MaKH = @maKH ORDER BY bh.ThuTu",
                DbHelper.SoThamSo("@maKH", maKH));
        }

        /// <summary>Các khóa học có nhiều lượt đăng ký nhất.</summary>
        public static DataTable KhoaHocNoiBat(int soDong)
        {
            return DbHelper.LayBang(
                @"SELECT TOP (@soDong) kh.TenKH, COUNT(dk.MaDK) AS SoLuot,
                         (SELECT AVG(CAST(dg.SoSao AS DECIMAL(4,2)))
                          FROM dbo.DanhGia dg WHERE dg.MaKH = kh.MaKH) AS DiemTrungBinh
                  FROM dbo.KhoaHoc kh
                  JOIN dbo.DangKyKhoaHoc dk ON kh.MaKH = dk.MaKH AND dk.TrangThai <> N'Đã hủy'
                  GROUP BY kh.MaKH, kh.TenKH
                  ORDER BY SoLuot DESC, DiemTrungBinh DESC, kh.TenKH",
                DbHelper.SoThamSo("@soDong", soDong));
        }
    }
}

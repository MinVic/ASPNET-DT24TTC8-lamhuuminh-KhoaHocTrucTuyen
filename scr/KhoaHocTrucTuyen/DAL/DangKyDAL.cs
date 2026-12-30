using System.Data;

namespace KhoaHocTrucTuyen.DAL
{
    public static class DangKyDAL
    {
        /// <summary>Các khóa học một học viên đã đăng ký.</summary>
        public static DataTable LayTheoHocVien(int maND)
        {
            return DbHelper.LayBang(
                @"SELECT dk.MaKH, kh.TenKH, gv.HoTen AS GiangVien, dk.NgayDangKy, dk.HocPhiLucDK, dk.TrangThai,
                         (SELECT COUNT(*) FROM dbo.BaiHoc bh WHERE bh.MaKH = dk.MaKH) AS SoBai,
                         (SELECT COUNT(*) FROM dbo.TienDoBaiHoc td JOIN dbo.BaiHoc bh ON td.MaBH = bh.MaBH
                          WHERE bh.MaKH = dk.MaKH AND td.MaND = dk.MaND AND td.NgayQua IS NOT NULL) AS SoBaiQua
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

        /// <summary>Danh sách lượt đăng ký cho trang quản trị; trangThai null là lấy tất cả.</summary>
        public static DataTable LayDanhSach(string mauTimKiem, string trangThai)
        {
            return DbHelper.LayBang(
                @"SELECT dk.MaDK, hv.HoTen AS HocVien, kh.TenKH, dk.NgayDangKy, dk.HocPhiLucDK, dk.TrangThai
                  FROM dbo.DangKyKhoaHoc dk
                  JOIN dbo.NguoiDung hv ON dk.MaND = hv.MaND
                  JOIN dbo.KhoaHoc kh   ON dk.MaKH = kh.MaKH
                  WHERE (@trangThai IS NULL OR dk.TrangThai = @trangThai)
                    AND (hv.HoTen LIKE @tuKhoa ESCAPE '\' OR kh.TenKH LIKE @tuKhoa ESCAPE '\')
                  ORDER BY dk.NgayDangKy DESC, dk.MaDK DESC",
                DbHelper.ChuoiThamSo("@trangThai", 30, trangThai),
                DbHelper.ChuoiThamSo("@tuKhoa", 210, mauTimKiem));
        }

        /// <summary>Trạng thái lượt đăng ký của học viên với khóa học, null nếu chưa đăng ký.</summary>
        public static string LayTrangThai(int maND, int maKH)
        {
            return DbHelper.LayGiaTri(
                "SELECT TrangThai FROM dbo.DangKyKhoaHoc WHERE MaND = @maND AND MaKH = @maKH",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maKH", maKH)) as string;
        }

        /// <summary>Thêm lượt đăng ký. Học phí lấy từ bảng KhoaHoc, không nhận từ trình duyệt.</summary>
        public static KetQuaGhi Them(int maND, int maKH)
        {
            return DbHelper.GhiDuLieu(
                @"INSERT INTO dbo.DangKyKhoaHoc (MaND, MaKH, HocPhiLucDK)
                  SELECT @maND, MaKH, HocPhi FROM dbo.KhoaHoc WHERE MaKH = @maKH",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maKH", maKH));
        }

        /// <summary>Mở lại lượt đăng ký đã hủy với ngày và học phí hiện tại.</summary>
        public static void DangKyLai(int maND, int maKH)
        {
            DbHelper.ThucThi(
                @"UPDATE dk
                  SET dk.TrangThai = N'Đang học', dk.NgayDangKy = GETDATE(), dk.HocPhiLucDK = kh.HocPhi
                  FROM dbo.DangKyKhoaHoc dk
                  JOIN dbo.KhoaHoc kh ON dk.MaKH = kh.MaKH
                  WHERE dk.MaND = @maND AND dk.MaKH = @maKH AND dk.TrangThai = N'Đã hủy'",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maKH", maKH));
        }

        /// <summary>Hủy lượt đăng ký đang học. Trả về số dòng thay đổi.</summary>
        public static int Huy(int maND, int maKH)
        {
            return DbHelper.ThucThi(
                @"UPDATE dbo.DangKyKhoaHoc SET TrangThai = N'Đã hủy'
                  WHERE MaND = @maND AND MaKH = @maKH AND TrangThai = N'Đang học'",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maKH", maKH));
        }

        /// <summary>Chuyển lượt đang học thành hoàn thành khi học viên đã qua hết các bài.</summary>
        public static void HoanThanh(int maND, int maKH)
        {
            DbHelper.ThucThi(
                @"UPDATE dbo.DangKyKhoaHoc SET TrangThai = N'Hoàn thành'
                  WHERE MaND = @maND AND MaKH = @maKH AND TrangThai = N'Đang học'",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maKH", maKH));
        }

        public static void DoiTrangThai(int maDK, string trangThai)
        {
            DbHelper.ThucThi(
                "UPDATE dbo.DangKyKhoaHoc SET TrangThai = @trangThai WHERE MaDK = @maDK",
                DbHelper.ChuoiThamSo("@trangThai", 30, trangThai),
                DbHelper.SoThamSo("@maDK", maDK));
        }
    }
}

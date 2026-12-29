using System.Data;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.DAL
{
    public static class NguoiDungDAL
    {
        public static NguoiDung LayTheoTenDangNhap(string tenDangNhap)
        {
            DataTable dt = DbHelper.LayBang(
                @"SELECT MaND, TenDangNhap, MatKhauHash, HoTen, Email, SoDienThoai, VaiTro, TrangThai
                  FROM dbo.NguoiDung
                  WHERE TenDangNhap = @tenDangNhap",
                DbHelper.ChuoiThamSo("@tenDangNhap", 50, tenDangNhap));

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow r = dt.Rows[0];
            return new NguoiDung
            {
                MaND = (int)r["MaND"],
                TenDangNhap = (string)r["TenDangNhap"],
                MatKhauHash = (string)r["MatKhauHash"],
                HoTen = (string)r["HoTen"],
                Email = (string)r["Email"],
                SoDienThoai = r["SoDienThoai"] as string,
                VaiTro = (string)r["VaiTro"],
                TrangThai = (bool)r["TrangThai"]
            };
        }

        public static bool TonTaiTenDangNhap(string tenDangNhap)
        {
            return (int)DbHelper.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.NguoiDung WHERE TenDangNhap = @tenDangNhap",
                DbHelper.ChuoiThamSo("@tenDangNhap", 50, tenDangNhap)) > 0;
        }

        public static bool TonTaiEmail(string email)
        {
            return (int)DbHelper.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.NguoiDung WHERE Email = @email",
                DbHelper.ChuoiThamSo("@email", 120, email)) > 0;
        }

        /// <summary>Danh sách người dùng cho trang quản trị; vaiTro null là lấy tất cả.</summary>
        public static DataTable LayDanhSach(string mauTimKiem, string vaiTro)
        {
            return DbHelper.LayBang(
                @"SELECT MaND, TenDangNhap, HoTen, Email, SoDienThoai, VaiTro, TrangThai, NgayTao
                  FROM dbo.NguoiDung
                  WHERE (@vaiTro IS NULL OR VaiTro = @vaiTro)
                    AND (HoTen       LIKE @tuKhoa ESCAPE '\'
                      OR TenDangNhap LIKE @tuKhoa ESCAPE '\'
                      OR Email       LIKE @tuKhoa ESCAPE '\')
                  ORDER BY MaND DESC",
                DbHelper.ChuoiThamSo("@vaiTro", 20, vaiTro),
                DbHelper.ChuoiThamSo("@tuKhoa", 210, mauTimKiem));
        }

        public static DataTable LayGiangVien()
        {
            return DbHelper.LayBang(
                "SELECT MaND, HoTen FROM dbo.NguoiDung WHERE VaiTro = N'GiangVien' ORDER BY HoTen");
        }

        /// <summary>Tài khoản có tồn tại, đúng vai trò và không bị khóa.</summary>
        public static bool DangHoatDong(int maND, string vaiTro)
        {
            return (int)DbHelper.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.NguoiDung WHERE MaND = @maND AND VaiTro = @vaiTro AND TrangThai = 1",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.ChuoiThamSo("@vaiTro", 20, vaiTro)) > 0;
        }

        public static bool LaGiangVien(int maND)
        {
            return (int)DbHelper.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.NguoiDung WHERE MaND = @maND AND VaiTro = N'GiangVien'",
                DbHelper.SoThamSo("@maND", maND)) > 0;
        }

        public static KetQuaGhi Them(NguoiDung nd)
        {
            return DbHelper.GhiDuLieu(
                @"INSERT INTO dbo.NguoiDung (TenDangNhap, MatKhauHash, HoTen, Email, SoDienThoai, VaiTro)
                  VALUES (@tenDangNhap, @matKhauHash, @hoTen, @email, @soDienThoai, @vaiTro)",
                DbHelper.ChuoiThamSo("@tenDangNhap", 50, nd.TenDangNhap),
                DbHelper.ChuoiThamSo("@matKhauHash", 255, nd.MatKhauHash),
                DbHelper.ChuoiThamSo("@hoTen", 100, nd.HoTen),
                DbHelper.ChuoiThamSo("@email", 120, nd.Email),
                DbHelper.ChuoiThamSo("@soDienThoai", 15, nd.SoDienThoai),
                DbHelper.ChuoiThamSo("@vaiTro", 20, nd.VaiTro));
        }

        public static KetQuaGhi SuaHoSo(NguoiDung nd)
        {
            return DbHelper.GhiDuLieu(
                @"UPDATE dbo.NguoiDung
                  SET HoTen = @hoTen, Email = @email, SoDienThoai = @soDienThoai
                  WHERE MaND = @maND",
                DbHelper.ChuoiThamSo("@hoTen", 100, nd.HoTen),
                DbHelper.ChuoiThamSo("@email", 120, nd.Email),
                DbHelper.ChuoiThamSo("@soDienThoai", 15, nd.SoDienThoai),
                DbHelper.SoThamSo("@maND", nd.MaND));
        }

        public static void DoiMatKhau(int maND, string matKhauHash)
        {
            DbHelper.ThucThi(
                "UPDATE dbo.NguoiDung SET MatKhauHash = @matKhauHash WHERE MaND = @maND",
                DbHelper.ChuoiThamSo("@matKhauHash", 255, matKhauHash),
                DbHelper.SoThamSo("@maND", maND));
        }

        /// <summary>Đổi qua lại giữa hoạt động và bị khóa.</summary>
        public static void DoiTrangThai(int maND)
        {
            DbHelper.ThucThi(
                "UPDATE dbo.NguoiDung SET TrangThai = 1 - TrangThai WHERE MaND = @maND",
                DbHelper.SoThamSo("@maND", maND));
        }
    }
}

using System.Data;
using System.Data.SqlClient;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.DAL
{
    public static class NguoiDungDAL
    {
        // Mã lỗi SQL Server khi vi phạm ràng buộc UNIQUE.
        private const int LoiTrungKhoa = 2627;
        private const int LoiTrungChiMuc = 2601;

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

        /// <summary>Thêm người dùng. Trả về false nếu tên đăng nhập hoặc email đã có.</summary>
        public static bool Them(NguoiDung nd)
        {
            try
            {
                DbHelper.ThucThi(
                    @"INSERT INTO dbo.NguoiDung (TenDangNhap, MatKhauHash, HoTen, Email, SoDienThoai, VaiTro)
                      VALUES (@tenDangNhap, @matKhauHash, @hoTen, @email, @soDienThoai, @vaiTro)",
                    DbHelper.ChuoiThamSo("@tenDangNhap", 50, nd.TenDangNhap),
                    DbHelper.ChuoiThamSo("@matKhauHash", 255, nd.MatKhauHash),
                    DbHelper.ChuoiThamSo("@hoTen", 100, nd.HoTen),
                    DbHelper.ChuoiThamSo("@email", 120, nd.Email),
                    DbHelper.ChuoiThamSo("@soDienThoai", 15, nd.SoDienThoai),
                    DbHelper.ChuoiThamSo("@vaiTro", 20, nd.VaiTro));
                return true;
            }
            catch (SqlException ex)
            {
                if (ex.Number == LoiTrungKhoa || ex.Number == LoiTrungChiMuc)
                {
                    return false;
                }
                throw;
            }
        }
    }
}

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
    }
}

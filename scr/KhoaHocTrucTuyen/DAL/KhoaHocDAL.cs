using System.Data;

namespace KhoaHocTrucTuyen.DAL
{
    public static class KhoaHocDAL
    {
        /// <summary>Các khóa học đang mở, kèm danh mục, giảng viên, điểm và số học viên.</summary>
        public static DataTable LayDangMo()
        {
            return DbHelper.LayBang(
                @"SELECT kh.MaKH, kh.TenKH, kh.MoTaNgan, kh.AnhBia, kh.TrinhDo, kh.HocPhi, kh.ThoiLuongGio,
                         dm.TenDM, gv.HoTen AS GiangVien,
                         (SELECT AVG(CAST(dg.SoSao AS DECIMAL(4,2)))
                          FROM dbo.DanhGia dg WHERE dg.MaKH = kh.MaKH) AS DiemTrungBinh,
                         (SELECT COUNT(*) FROM dbo.DangKyKhoaHoc dk
                          WHERE dk.MaKH = kh.MaKH AND dk.TrangThai <> N'Đã hủy') AS SoHocVien
                  FROM dbo.KhoaHoc kh
                  JOIN dbo.DanhMuc dm   ON kh.MaDM = dm.MaDM
                  JOIN dbo.NguoiDung gv ON kh.MaGiangVien = gv.MaND
                  WHERE kh.TrangThai = 1 AND dm.TrangThai = 1
                  ORDER BY kh.NgayTao DESC, kh.MaKH DESC");
        }
    }
}

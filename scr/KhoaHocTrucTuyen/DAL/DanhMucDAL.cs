using System.Data;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.DAL
{
    public static class DanhMucDAL
    {
        /// <summary>Danh mục kèm số khóa học; chiHienThi là true thì bỏ danh mục đang ẩn.</summary>
        public static DataTable LayDanhSach(bool chiHienThi)
        {
            return DbHelper.LayBang(
                @"SELECT dm.MaDM, dm.TenDM, dm.MoTa, dm.TrangThai,
                         (SELECT COUNT(*) FROM dbo.KhoaHoc kh WHERE kh.MaDM = dm.MaDM) AS SoKhoaHoc
                  FROM dbo.DanhMuc dm
                  WHERE @chiHienThi = 0 OR dm.TrangThai = 1
                  ORDER BY dm.TenDM",
                DbHelper.ThamSo("@chiHienThi", SqlDbType.Bit, chiHienThi));
        }

        public static DataRow LayTheoMa(int maDM)
        {
            DataTable dt = DbHelper.LayBang(
                "SELECT MaDM, TenDM, MoTa, TrangThai FROM dbo.DanhMuc WHERE MaDM = @maDM",
                DbHelper.SoThamSo("@maDM", maDM));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        public static KetQuaGhi Them(DanhMuc dm)
        {
            return DbHelper.GhiDuLieu(
                "INSERT INTO dbo.DanhMuc (TenDM, MoTa, TrangThai) VALUES (@tenDM, @moTa, @trangThai)",
                DbHelper.ChuoiThamSo("@tenDM", 100, dm.TenDM),
                DbHelper.ChuoiThamSo("@moTa", 300, dm.MoTa),
                DbHelper.ThamSo("@trangThai", SqlDbType.Bit, dm.TrangThai));
        }

        public static KetQuaGhi Sua(DanhMuc dm)
        {
            return DbHelper.GhiDuLieu(
                "UPDATE dbo.DanhMuc SET TenDM = @tenDM, MoTa = @moTa, TrangThai = @trangThai WHERE MaDM = @maDM",
                DbHelper.ChuoiThamSo("@tenDM", 100, dm.TenDM),
                DbHelper.ChuoiThamSo("@moTa", 300, dm.MoTa),
                DbHelper.ThamSo("@trangThai", SqlDbType.Bit, dm.TrangThai),
                DbHelper.SoThamSo("@maDM", dm.MaDM));
        }

        /// <summary>Xóa danh mục. Khóa ngoại từ chối nếu danh mục còn khóa học.</summary>
        public static KetQuaGhi Xoa(int maDM)
        {
            return DbHelper.GhiDuLieu("DELETE FROM dbo.DanhMuc WHERE MaDM = @maDM",
                DbHelper.SoThamSo("@maDM", maDM));
        }
    }
}

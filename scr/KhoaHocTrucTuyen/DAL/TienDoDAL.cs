using System.Data;

namespace KhoaHocTrucTuyen.DAL
{
    public static class TienDoDAL
    {
        /// <summary>
        /// Các bài của khóa học kèm tiến độ của một học viên. Bài được mở khi mọi bài
        /// có số thứ tự nhỏ hơn đã qua, hoặc khi chính bài đó đã từng qua.
        /// </summary>
        public static DataTable LayBaiHoc(int maND, int maKH)
        {
            return DbHelper.LayBang(
                @"SELECT bh.MaBH, bh.TieuDe, bh.ThuTu, bh.LinkVideo, bh.SoGiayVideo, bh.NoiDung, bh.ThoiLuongPhut,
                         ISNULL(td.GiayDaXem, 0) AS GiayDaXem, td.DiemCaoNhat, td.NgayQua,
                         CAST(CASE WHEN td.NgayQua IS NOT NULL OR NOT EXISTS
                              (SELECT 1 FROM dbo.BaiHoc truoc
                               LEFT JOIN dbo.TienDoBaiHoc tdt ON tdt.MaBH = truoc.MaBH AND tdt.MaND = @maND
                               WHERE truoc.MaKH = bh.MaKH AND truoc.ThuTu < bh.ThuTu AND tdt.NgayQua IS NULL)
                              THEN 1 ELSE 0 END AS BIT) AS DuocMo
                  FROM dbo.BaiHoc bh
                  LEFT JOIN dbo.TienDoBaiHoc td ON td.MaBH = bh.MaBH AND td.MaND = @maND
                  WHERE bh.MaKH = @maKH
                  ORDER BY bh.ThuTu",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maKH", maKH));
        }

        /// <summary>Ghi nhận thời điểm học viên mở bài, làm mốc tính thời gian xem.</summary>
        public static void MoBai(int maND, int maBH)
        {
            // Mở cùng lúc ở hai thẻ thì dòng thứ hai bị khóa chính từ chối, không cần xử lý thêm.
            DbHelper.GhiDuLieu(
                @"UPDATE dbo.TienDoBaiHoc SET LanCapNhat = GETDATE() WHERE MaND = @maND AND MaBH = @maBH;
                  IF @@ROWCOUNT = 0
                      INSERT INTO dbo.TienDoBaiHoc (MaND, MaBH) VALUES (@maND, @maBH);",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maBH", maBH));
        }

        /// <summary>
        /// Cộng thêm số giây đã xem, nhưng không nhiều hơn thời gian thực đã trôi qua kể từ
        /// lần báo trước (tối đa 15 giây). Nhờ vậy báo khống vị trí cuối video không có tác dụng.
        /// Trả về tổng số giây đã xem.
        /// </summary>
        public static int GhiGiayDaXem(int maND, int maBH, int viTri)
        {
            object kq = DbHelper.LayGiaTri(
                @"UPDATE td
                  SET td.GiayDaXem  = td.GiayDaXem + x.Cong,
                      td.LanCapNhat = DATEADD(SECOND, x.Cong - c.Cho, GETDATE())
                  OUTPUT inserted.GiayDaXem
                  FROM dbo.TienDoBaiHoc td
                  JOIN dbo.BaiHoc bh ON bh.MaBH = td.MaBH
                  CROSS APPLY (SELECT CASE WHEN DATEDIFF(SECOND, td.LanCapNhat, GETDATE()) > 15 THEN 15
                                           ELSE DATEDIFF(SECOND, td.LanCapNhat, GETDATE()) END AS Cho) c
                  CROSS APPLY (SELECT CASE WHEN @viTri > bh.SoGiayVideo THEN bh.SoGiayVideo
                                           ELSE @viTri END - td.GiayDaXem AS Them) t
                  CROSS APPLY (SELECT CASE WHEN t.Them <= 0 THEN 0
                                           WHEN t.Them < c.Cho THEN t.Them ELSE c.Cho END AS Cong) x
                  WHERE td.MaND = @maND AND td.MaBH = @maBH AND bh.SoGiayVideo IS NOT NULL",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maBH", maBH),
                DbHelper.SoThamSo("@viTri", viTri));
            return kq == null ? 0 : (int)kq;
        }

        /// <summary>Lưu điểm cao nhất; qua bài thì ghi ngày qua lần đầu.</summary>
        public static void GhiKetQua(int maND, int maBH, int diem, bool qua)
        {
            DbHelper.ThucThi(
                @"UPDATE dbo.TienDoBaiHoc
                  SET DiemCaoNhat = CASE WHEN DiemCaoNhat >= @diem THEN DiemCaoNhat ELSE @diem END,
                      NgayQua     = CASE WHEN @qua = 1 THEN ISNULL(NgayQua, GETDATE()) ELSE NgayQua END
                  WHERE MaND = @maND AND MaBH = @maBH",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maBH", maBH),
                DbHelper.SoThamSo("@diem", diem),
                DbHelper.ThamSo("@qua", SqlDbType.Bit, qua));
        }

        /// <summary>Thông tin in trên giấy chứng nhận; null nếu còn bài chưa qua hoặc chưa đăng ký.</summary>
        public static DataRow LayChungNhan(int maND, int maKH)
        {
            DataTable dt = DbHelper.LayBang(
                @"SELECT dk.MaDK, kh.TenKH, hv.HoTen AS HocVien, gv.HoTen AS GiangVien, MAX(td.NgayQua) AS NgayHoanThanh
                  FROM dbo.DangKyKhoaHoc dk
                  JOIN dbo.KhoaHoc kh   ON dk.MaKH = kh.MaKH
                  JOIN dbo.NguoiDung hv ON dk.MaND = hv.MaND
                  JOIN dbo.NguoiDung gv ON kh.MaGiangVien = gv.MaND
                  JOIN dbo.BaiHoc bh    ON bh.MaKH = kh.MaKH
                  LEFT JOIN dbo.TienDoBaiHoc td ON td.MaBH = bh.MaBH AND td.MaND = dk.MaND
                  WHERE dk.MaND = @maND AND dk.MaKH = @maKH AND dk.TrangThai <> N'Đã hủy'
                  GROUP BY dk.MaDK, kh.TenKH, hv.HoTen, gv.HoTen
                  HAVING COUNT(*) = COUNT(td.NgayQua)",
                DbHelper.SoThamSo("@maND", maND),
                DbHelper.SoThamSo("@maKH", maKH));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }
    }
}

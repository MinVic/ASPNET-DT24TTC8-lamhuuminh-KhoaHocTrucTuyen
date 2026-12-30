using System;
using System.Collections.Generic;
using System.Data;
using KhoaHocTrucTuyen.DAL;

namespace KhoaHocTrucTuyen.BLL
{
    /// <summary>Kết quả một lần nộp câu trả lời.</summary>
    public class KetQuaNopBai
    {
        public string Loi { get; set; }     // null nếu được chấm
        public int SoCauDung { get; set; }
        public int SoCau { get; set; }
        public bool Qua { get; set; }
    }

    /// <summary>
    /// Quy tắc học đúng tiến trình: qua bài trước mới mở bài sau, xem hết video mới
    /// được trả lời câu hỏi. Mọi quy tắc kiểm tra tại máy chủ, trình duyệt chỉ hiển thị.
    /// </summary>
    public static class TienDoBLL
    {
        // Trình duyệt báo tròn giây nên cho phép thiếu hai giây cuối video.
        private const int GiayDuocThieu = 2;

        public static DataTable LayBaiHoc(int maND, int maKH)
        {
            return TienDoDAL.LayBaiHoc(maND, maKH);
        }

        public static void MoBai(int maND, int maBH)
        {
            TienDoDAL.MoBai(maND, maBH);
        }

        /// <summary>Đã xem hết video. Bài không có video trong hệ thống thì không cần kiểm tra.</summary>
        public static bool DaXemHet(DataRow bai)
        {
            return bai["NgayQua"] != DBNull.Value || bai["SoGiayVideo"] == DBNull.Value
                || (int)bai["GiayDaXem"] >= (int)bai["SoGiayVideo"] - GiayDuocThieu;
        }

        /// <summary>Bài học viên được phép mở, hoặc null nếu chưa đăng ký hay bài đang khóa.</summary>
        public static DataRow LayBaiDuocMo(int maND, int maKH, int maBH)
        {
            if (!DangKyBLL.DaDangKy(maND, maKH))
            {
                return null;
            }
            DataRow[] tim = LayBaiHoc(maND, maKH).Select("DuocMo = 1 AND MaBH = " + maBH);
            return tim.Length == 0 ? null : tim[0];
        }

        /// <summary>Ghi nhận vị trí đang xem. Trả về số giây máy chủ công nhận, -1 nếu không được phép.</summary>
        public static int GhiGiayDaXem(int maND, int maKH, int maBH, int viTri)
        {
            return LayBaiDuocMo(maND, maKH, maBH) == null ? -1 : TienDoDAL.GhiGiayDaXem(maND, maBH, viTri);
        }

        /// <summary>Số câu cần đúng để qua bài: ít nhất hai phần ba, làm tròn lên.</summary>
        public static int SoCauCanDung(int soCau)
        {
            return (soCau * 2 + 2) / 3;
        }

        /// <summary>Chấm câu trả lời. Bài không có câu hỏi thì chỉ cần xem hết video.</summary>
        public static KetQuaNopBai NopBai(int maND, int maKH, int maBH, IDictionary<int, string> traLoi)
        {
            DataRow bai = LayBaiDuocMo(maND, maKH, maBH);
            if (bai == null)
            {
                return new KetQuaNopBai { Loi = "Bài học này đang khóa." };
            }
            if (!DaXemHet(bai))
            {
                return new KetQuaNopBai { Loi = "Bạn cần xem hết video trước khi trả lời." };
            }

            DataTable cauHoi = CauHoiDAL.LayTheoBaiHoc(maBH);
            KetQuaNopBai kq = new KetQuaNopBai { SoCau = cauHoi.Rows.Count };
            foreach (DataRow ch in cauHoi.Rows)
            {
                string dapAn;
                if (!traLoi.TryGetValue((int)ch["MaCH"], out dapAn) || string.IsNullOrEmpty(dapAn))
                {
                    kq.Loi = "Bạn trả lời đủ " + kq.SoCau + " câu nhé.";
                    return kq;
                }
                if (dapAn == (string)ch["DapAnDung"])
                {
                    kq.SoCauDung++;
                }
            }

            kq.Qua = kq.SoCauDung >= SoCauCanDung(kq.SoCau);
            TienDoDAL.GhiKetQua(maND, maBH, kq.SoCau == 0 ? 100 : kq.SoCauDung * 100 / kq.SoCau, kq.Qua);
            if (kq.Qua && LayChungNhan(maND, maKH) != null)
            {
                DangKyDAL.HoanThanh(maND, maKH);
            }
            return kq;
        }

        /// <summary>Thông tin giấy chứng nhận, null nếu chưa học xong khóa.</summary>
        public static DataRow LayChungNhan(int maND, int maKH)
        {
            return TienDoDAL.LayChungNhan(maND, maKH);
        }
    }
}

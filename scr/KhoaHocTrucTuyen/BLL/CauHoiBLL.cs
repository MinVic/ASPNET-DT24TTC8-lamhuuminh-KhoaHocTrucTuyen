using System;
using System.Data;
using KhoaHocTrucTuyen.DAL;
using KhoaHocTrucTuyen.Models;

namespace KhoaHocTrucTuyen.BLL
{
    public static class CauHoiBLL
    {
        public static readonly string[] CacDapAn = { "A", "B", "C" };

        public static DataTable LayTheoBaiHoc(int maBH)
        {
            return CauHoiDAL.LayTheoBaiHoc(maBH);
        }

        /// <summary>Thêm mới khi MaCH bằng 0, ngược lại là sửa. Trả về null nếu thành công.</summary>
        public static string Luu(CauHoi ch)
        {
            ch.NoiDung = ch.NoiDung.Trim();
            ch.DapAnA = ch.DapAnA.Trim();
            ch.DapAnB = ch.DapAnB.Trim();
            ch.DapAnC = ch.DapAnC.Trim();
            if (ch.NoiDung == "" || ch.NoiDung.Length > 500)
            {
                return "Câu hỏi phải có từ 1 đến 500 ký tự.";
            }
            foreach (string dapAn in new[] { ch.DapAnA, ch.DapAnB, ch.DapAnC })
            {
                if (dapAn == "" || dapAn.Length > 300)
                {
                    return "Mỗi đáp án phải có từ 1 đến 300 ký tự.";
                }
            }
            if (Array.IndexOf(CacDapAn, ch.DapAnDung) < 0)
            {
                return "Vui lòng chọn đáp án đúng.";
            }

            KetQuaGhi kq = ch.MaCH == 0 ? CauHoiDAL.Them(ch) : CauHoiDAL.Sua(ch);
            return kq == KetQuaGhi.ThanhCong ? null : "Bài học không còn tồn tại.";
        }

        public static void Xoa(int maCH, int maBH)
        {
            CauHoiDAL.Xoa(maCH, maBH);
        }
    }
}

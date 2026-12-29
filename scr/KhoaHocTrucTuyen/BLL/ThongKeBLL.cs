using System;
using System.Data;
using KhoaHocTrucTuyen.DAL;

namespace KhoaHocTrucTuyen.BLL
{
    public static class ThongKeBLL
    {
        public static DataRow LayTongQuan()
        {
            return ThongKeDAL.LayTongQuan();
        }

        public static DataTable TheoDanhMuc()
        {
            return ThongKeDAL.TheoDanhMuc();
        }

        /// <summary>Lượt đăng ký của từng tháng trong một năm.</summary>
        public static DataTable TheoThang(int nam)
        {
            DateTime dauNam = new DateTime(nam, 1, 1);
            return ThongKeDAL.TheoThang(dauNam, dauNam.AddYears(1));
        }

        public static DataTable KhoaHocNoiBat(int soDong)
        {
            return ThongKeDAL.KhoaHocNoiBat(soDong);
        }
    }
}

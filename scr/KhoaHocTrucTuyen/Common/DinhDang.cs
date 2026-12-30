using System;
using System.Web;

namespace KhoaHocTrucTuyen.Common
{
    /// <summary>Đổi giá trị trong cơ sở dữ liệu thành chữ hiển thị trên trang.</summary>
    public static class DinhDang
    {
        public static string HocPhi(object hocPhi)
        {
            decimal soTien = (decimal)hocPhi;
            return soTien == 0 ? "Miễn phí" : soTien.ToString("N0") + " đ";
        }

        public static string Diem(object diem)
        {
            return diem == DBNull.Value ? "Chưa có đánh giá" : ((decimal)diem).ToString("0.0") + "/5 sao";
        }

        /// <summary>Đổi số giây thành phút:giây, ví dụ 48 thành 0:48.</summary>
        public static string PhutGiay(int soGiay)
        {
            return soGiay / 60 + ":" + (soGiay % 60).ToString("00");
        }

        public static string AnhBia(object anhBia)
        {
            string tep = anhBia as string;
            return VirtualPathUtility.ToAbsolute("~/" + (string.IsNullOrEmpty(tep) ? "images/mac-dinh.jpg" : tep));
        }
    }
}

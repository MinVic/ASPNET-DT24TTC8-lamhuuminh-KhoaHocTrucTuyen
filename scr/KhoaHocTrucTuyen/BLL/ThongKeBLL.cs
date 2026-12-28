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
    }
}

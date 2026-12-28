using System.Data;
using KhoaHocTrucTuyen.DAL;

namespace KhoaHocTrucTuyen.BLL
{
    public static class KhoaHocBLL
    {
        public static DataTable LayDangMo()
        {
            return KhoaHocDAL.LayDangMo();
        }
    }
}

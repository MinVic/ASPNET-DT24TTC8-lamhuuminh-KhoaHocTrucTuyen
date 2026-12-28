using System.Data;
using KhoaHocTrucTuyen.DAL;

namespace KhoaHocTrucTuyen.BLL
{
    public static class DangKyBLL
    {
        public static DataTable LayTheoHocVien(int maND)
        {
            return DangKyDAL.LayTheoHocVien(maND);
        }

        public static DataTable LayMoiNhat(int soDong)
        {
            return DangKyDAL.LayMoiNhat(soDong);
        }
    }
}

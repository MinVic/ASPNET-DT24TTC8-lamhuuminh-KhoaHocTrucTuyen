using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace KhoaHocTrucTuyen.DAL
{
    /// <summary>Kết quả của lệnh ghi dữ liệu có thể vi phạm ràng buộc.</summary>
    public enum KetQuaGhi
    {
        ThanhCong,
        TrungDuLieu,
        ViPhamKhoaNgoai
    }

    /// <summary>
    /// Nơi duy nhất mở kết nối đến SQL Server. Giá trị do người dùng nhập
    /// phải truyền qua SqlParameter, không nối vào chuỗi SQL.
    /// </summary>
    public static class DbHelper
    {
        // Mã lỗi của SQL Server.
        private const int LoiTrungKhoa = 2627;
        private const int LoiTrungChiMuc = 2601;
        private const int LoiKhoaNgoai = 547;

        private static SqlConnection TaoKetNoi()
        {
            return new SqlConnection(
                ConfigurationManager.ConnectionStrings["KhoaHocTrucTuyenDB"].ConnectionString);
        }

        /// <summary>Tạo tham số NVARCHAR; giá trị null được ghi thành NULL.</summary>
        public static SqlParameter ChuoiThamSo(string ten, int doDai, string giaTri)
        {
            SqlParameter p = new SqlParameter(ten, SqlDbType.NVarChar, doDai);
            p.Value = (object)giaTri ?? System.DBNull.Value;
            return p;
        }

        /// <summary>Tạo tham số INT; giá trị null được ghi thành NULL.</summary>
        public static SqlParameter SoThamSo(string ten, int? giaTri)
        {
            return ThamSo(ten, SqlDbType.Int, giaTri);
        }

        /// <summary>Tạo tham số với kiểu dữ liệu cho trước.</summary>
        public static SqlParameter ThamSo(string ten, SqlDbType kieu, object giaTri)
        {
            SqlParameter p = new SqlParameter(ten, kieu);
            p.Value = giaTri ?? System.DBNull.Value;
            return p;
        }

        /// <summary>Chạy câu SELECT và trả về toàn bộ kết quả.</summary>
        public static DataTable LayBang(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection cn = TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(thamSo);
                DataTable dt = new DataTable();
                da.Fill(dt);   // tự mở và đóng kết nối
                return dt;
            }
        }

        /// <summary>Lấy ô đầu tiên của kết quả, ví dụ COUNT(*).</summary>
        public static object LayGiaTri(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection cn = TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(thamSo);
                cn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Chạy INSERT, UPDATE, DELETE và trả về số dòng bị ảnh hưởng.</summary>
        public static int ThucThi(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection cn = TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(thamSo);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Chạy lệnh ghi và đổi lỗi vi phạm ràng buộc UNIQUE, khóa ngoại
        /// thành kết quả để lớp nghiệp vụ báo cho người dùng.
        /// </summary>
        public static KetQuaGhi GhiDuLieu(string sql, params SqlParameter[] thamSo)
        {
            try
            {
                ThucThi(sql, thamSo);
                return KetQuaGhi.ThanhCong;
            }
            catch (SqlException ex)
            {
                if (ex.Number == LoiTrungKhoa || ex.Number == LoiTrungChiMuc)
                {
                    return KetQuaGhi.TrungDuLieu;
                }
                if (ex.Number == LoiKhoaNgoai && ex.Message.Contains("FK_"))
                {
                    return KetQuaGhi.ViPhamKhoaNgoai;
                }
                throw;
            }
        }
    }
}

namespace KhoaHocTrucTuyen.Models
{
    /// <summary>Một dòng của bảng KhoaHoc.</summary>
    public class KhoaHoc
    {
        /// <summary>Các trình độ, trùng với ràng buộc CK_KhoaHoc_TrinhDo.</summary>
        public static readonly string[] CacTrinhDo = { "Cơ bản", "Trung cấp", "Nâng cao" };

        public int MaKH { get; set; }
        public string TenKH { get; set; }
        public string MoTaNgan { get; set; }
        public string MoTaChiTiet { get; set; }
        public string AnhBia { get; set; }
        public string TrinhDo { get; set; }
        public decimal HocPhi { get; set; }
        public decimal ThoiLuongGio { get; set; }
        public int MaDM { get; set; }
        public int MaGiangVien { get; set; }
        public bool TrangThai { get; set; }
    }
}

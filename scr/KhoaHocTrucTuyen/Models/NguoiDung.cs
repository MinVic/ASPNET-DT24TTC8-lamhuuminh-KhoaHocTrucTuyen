namespace KhoaHocTrucTuyen.Models
{
    /// <summary>Một dòng của bảng NguoiDung.</summary>
    public class NguoiDung
    {
        public int MaND { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhauHash { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
    }

    /// <summary>Tên vai trò, trùng với ràng buộc CK_NguoiDung_VaiTro.</summary>
    public static class VaiTro
    {
        public const string Admin = "Admin";
        public const string GiangVien = "GiangVien";
        public const string HocVien = "HocVien";
    }
}

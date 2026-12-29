namespace KhoaHocTrucTuyen.Models
{
    /// <summary>Trạng thái lượt đăng ký, trùng với ràng buộc CK_DK_TrangThai.</summary>
    public static class TrangThaiDangKy
    {
        public const string DangHoc = "Đang học";
        public const string HoanThanh = "Hoàn thành";
        public const string DaHuy = "Đã hủy";

        public static readonly string[] TatCa = { DangHoc, HoanThanh, DaHuy };
    }
}

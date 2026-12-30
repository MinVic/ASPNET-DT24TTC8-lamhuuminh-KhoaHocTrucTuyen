namespace KhoaHocTrucTuyen.Models
{
    /// <summary>Một dòng của bảng BaiHoc.</summary>
    public class BaiHoc
    {
        public int MaBH { get; set; }
        public int MaKH { get; set; }
        public string TieuDe { get; set; }
        public int ThuTu { get; set; }
        public string LinkVideo { get; set; }
        public int? SoGiayVideo { get; set; }   // null nếu video ở trang khác
        public string NoiDung { get; set; }
        public int ThoiLuongPhut { get; set; }
        public bool MienPhiXemThu { get; set; }
    }
}

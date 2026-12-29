namespace KhoaHocTrucTuyen.BLL
{
    /// <summary>Chuẩn bị từ khóa cho tìm kiếm tương đối bằng toán tử LIKE.</summary>
    public static class TuKhoa
    {
        private const int DoDaiToiDa = 100;

        /// <summary>
        /// Trả về mẫu %từ khóa%. Các ký tự đại diện \, %, _, [ trong từ khóa được thêm
        /// dấu \ phía trước để tìm như ký tự thường (câu SQL dùng ESCAPE '\').
        /// </summary>
        public static string TaoMauLike(string tuKhoa)
        {
            string s = (tuKhoa ?? "").Trim();
            if (s.Length > DoDaiToiDa)
            {
                s = s.Substring(0, DoDaiToiDa);
            }
            return "%" + s.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_").Replace("[", @"\[") + "%";
        }
    }
}

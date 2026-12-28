using System;
using System.Security.Cryptography;

namespace KhoaHocTrucTuyen.BLL
{
    /// <summary>
    /// Băm mật khẩu bằng PBKDF2 (HMAC-SHA-256) với muối ngẫu nhiên cho từng mật khẩu.
    /// Chuỗi lưu trong cột MatKhauHash: PBKDF2-SHA256$số vòng$muối$kết quả băm (Base64).
    /// </summary>
    public static class MatKhau
    {
        private const string TenThuatToan = "PBKDF2-SHA256";
        private const int SoVong = 600000;
        private const int DoDaiMuoi = 16;
        private const int DoDaiBam = 32;

        public static string Bam(string matKhau)
        {
            byte[] muoi = new byte[DoDaiMuoi];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(muoi);
            }

            return string.Join("$", TenThuatToan, SoVong.ToString(),
                Convert.ToBase64String(muoi),
                Convert.ToBase64String(TinhBam(matKhau, muoi, SoVong)));
        }

        public static bool KiemTra(string matKhau, string chuoiLuu)
        {
            string[] phan = chuoiLuu.Split('$');
            if (phan.Length != 4 || phan[0] != TenThuatToan)
            {
                return false;   // không phải chuỗi băm hợp lệ, ví dụ mật khẩu dạng thô
            }

            byte[] mongDoi = Convert.FromBase64String(phan[3]);
            byte[] thucTe = TinhBam(matKhau, Convert.FromBase64String(phan[2]), int.Parse(phan[1]));
            return BangNhau(mongDoi, thucTe);
        }

        private static byte[] TinhBam(string matKhau, byte[] muoi, int soVong)
        {
            using (Rfc2898DeriveBytes kdf =
                new Rfc2898DeriveBytes(matKhau, muoi, soVong, HashAlgorithmName.SHA256))
            {
                return kdf.GetBytes(DoDaiBam);
            }
        }

        // Luôn so sánh hết mảng để thời gian trả lời không tiết lộ vị trí sai khác.
        private static bool BangNhau(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            int khac = 0;
            for (int i = 0; i < a.Length; i++)
            {
                khac |= a[i] ^ b[i];
            }
            return khac == 0;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhoaHocTrucTuyen.BLL;
using KhoaHocTrucTuyen.Common;

namespace KhoaHocTrucTuyen.HocVien
{
    public partial class XemBaiHoc : Page
    {
        protected int MaKH { get; private set; }
        protected int MaBHDangXem { get; private set; }
        protected int GiayDaXem { get; private set; }
        protected int SoGiayVideo { get; private set; }
        protected bool DaXemHetVideo { get; private set; }
        protected bool VuaQuaBai { get; private set; }
        protected bool DaXongKhoa { get; private set; }

        protected string HinhVe
        {
            get { return ResolveUrl("~/images/dao/"); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Thư viện nhận diện khuôn mặt chỉ được tải tệp từ chính web này, không gửi gì ra ngoài.
            Response.AppendHeader("Content-Security-Policy", "connect-src 'self'");

            MaKH = TrangHelper.SoTrenDiaChi("khoaHoc") ?? 0;
            if (!DangKyBLL.DaDangKy(PhienDangNhap.MaND, MaKH))
            {
                pnlTienDo.Visible = pnlBaiHoc.Visible = false;
                pnlChuaDangKy.Visible = true;
                return;
            }

            DataTable baiHoc = TienDoBLL.LayBaiHoc(PhienDangNhap.MaND, MaKH);
            DataRow bai = ChonBai(baiHoc);
            MaBHDangXem = bai == null ? 0 : (int)bai["MaBH"];
            if (!IsPostBack)
            {
                if (bai != null)
                {
                    TienDoBLL.MoBai(PhienDangNhap.MaND, MaBHDangXem);
                }
                HienThi(baiHoc, bai);
            }
        }

        protected void btnNop_Click(object sender, EventArgs e)
        {
            Dictionary<int, string> traLoi = new Dictionary<int, string>();
            foreach (RepeaterItem dong in rptCauHoi.Items)
            {
                traLoi[int.Parse(((HiddenField)dong.FindControl("hfMaCH")).Value)]
                    = ((RadioButtonList)dong.FindControl("rblDapAn")).SelectedValue;
            }

            KetQuaNopBai kq = TienDoBLL.NopBai(PhienDangNhap.MaND, MaKH, MaBHDangXem, traLoi);
            string loi = kq.Loi;
            if (loi == null && !kq.Qua)
            {
                loi = "Bạn đúng " + kq.SoCauDung + " trên " + kq.SoCau + " câu, cần đúng "
                    + TienDoBLL.SoCauCanDung(kq.SoCau) + " câu. Bạn xem lại bài rồi thử lại nhé.";
            }

            VuaQuaBai = kq.Qua;

            // Trả lời thiếu câu thì giữ nguyên các đáp án đã chọn.
            bool giuDapAn = kq.Loi != null;
            DataTable baiHoc = TienDoBLL.LayBaiHoc(PhienDangNhap.MaND, MaKH);
            HienThi(baiHoc, baiHoc.Select("MaBH = " + MaBHDangXem)[0], giuDapAn);
            TrangHelper.ThongBao(lblThongBao, loi, kq.SoCau == 0
                ? "Bạn đã qua bài này."
                : "Bạn đúng " + kq.SoCauDung + " trên " + kq.SoCau + " câu và đã qua bài này.");
        }

        protected void rptCauHoi_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            DataRowView ch = (DataRowView)e.Item.DataItem;
            RadioButtonList rbl = (RadioButtonList)e.Item.FindControl("rblDapAn");
            foreach (string dapAn in CauHoiBLL.CacDapAn)
            {
                // RadioButtonList không tự mã hóa HTML.
                rbl.Items.Add(new ListItem(Server.HtmlEncode((string)ch["DapAn" + dapAn]), dapAn));
            }
        }

        // Bài trên địa chỉ trang nếu đang mở; ngược lại là bài đầu tiên chưa qua.
        private DataRow ChonBai(DataTable baiHoc)
        {
            int? maBH = TrangHelper.SoTrenDiaChi("bai");
            DataRow dauTien = null;
            foreach (DataRow bai in baiHoc.Rows)
            {
                if (!(bool)bai["DuocMo"])
                {
                    continue;
                }
                if ((int)bai["MaBH"] == maBH)
                {
                    return bai;
                }
                if (dauTien == null && bai["NgayQua"] == DBNull.Value)
                {
                    dauTien = bai;
                }
            }
            return dauTien ?? (baiHoc.Rows.Count == 0 ? null : baiHoc.Rows[0]);
        }

        private void HienThi(DataTable baiHoc, DataRow bai, bool giuDapAn = false)
        {
            litTenKH.Text = (string)KhoaHocBLL.LayTheoMa(MaKH)["TenKH"];
            int soQua = baiHoc.Select("NgayQua IS NOT NULL").Length;
            DaXongKhoa = baiHoc.Rows.Count > 0 && soQua == baiHoc.Rows.Count;
            litTienDo.Text = "Đã qua " + soQua + " trên " + baiHoc.Rows.Count + " bài";
            rptBaiHoc.DataSource = baiHoc;
            rptBaiHoc.DataBind();
            lnkChungNhan.Visible = DaXongKhoa;
            lnkChungNhan.NavigateUrl = "~/HocVien/ChungNhan.aspx?khoaHoc=" + MaKH;

            if (bai == null)
            {
                litTieuDe.Text = "Khóa học chưa có bài học";
                lnkVideo.Visible = pnlCauHoi.Visible = false;
                return;
            }

            int? maBHYeuCau = TrangHelper.SoTrenDiaChi("bai");
            if (maBHYeuCau != null && maBHYeuCau != (int)bai["MaBH"])
            {
                TrangHelper.ThongBao(lblThongBao, "Bài bạn chọn đang khóa. Hãy qua bài trước đó.", null);
            }

            Title = (string)bai["TieuDe"];
            litTieuDe.Text = (string)bai["TieuDe"];
            litThoiLuong.Text = bai["ThoiLuongPhut"] + " phút";
            litNoiDung.Text = bai["NoiDung"].ToString();

            // Video lưu trong hệ thống thì phát tại chỗ, video ở trang khác thì mở bằng liên kết.
            bool trongHeThong = bai["SoGiayVideo"] != DBNull.Value;
            pnlVideo.Visible = pnlTapTrung.Visible = phMaVideo.Visible = trongHeThong;
            SoGiayVideo = trongHeThong ? (int)bai["SoGiayVideo"] : 0;
            GiayDaXem = (int)bai["GiayDaXem"];
            DaXemHetVideo = TienDoBLL.DaXemHet(bai);
            lnkVideo.NavigateUrl = bai["LinkVideo"].ToString();
            lnkVideo.Visible = !trongHeThong && lnkVideo.NavigateUrl != "";

            HienThiCauHoi(bai, giuDapAn);

            int viTriSau = baiHoc.Rows.IndexOf(bai) + 1;
            lnkBaiSau.Visible = bai["NgayQua"] != DBNull.Value && viTriSau < baiHoc.Rows.Count;
            if (lnkBaiSau.Visible)
            {
                lnkBaiSau.NavigateUrl = "~/HocVien/BaiHoc.aspx?khoaHoc=" + MaKH + "&bai=" + baiHoc.Rows[viTriSau]["MaBH"];
            }
        }

        // Chỉ gửi câu hỏi về trình duyệt khi đã xem hết video; đáp án đúng không bao giờ được gửi.
        private void HienThiCauHoi(DataRow bai, bool giuDapAn)
        {
            bool daQua = bai["NgayQua"] != DBNull.Value;
            DataTable cauHoi = CauHoiBLL.LayTheoBaiHoc((int)bai["MaBH"]);
            btnNop.Visible = !daQua && DaXemHetVideo;
            litTenCauHoi.Text = cauHoi.Rows.Count == 0 ? "Hoàn thành bài học" : "Rương câu hỏi";
            btnNop.Text = cauHoi.Rows.Count == 0 ? "Đánh dấu đã học" : "Nộp câu trả lời";

            if (daQua)
            {
                litTenCauHoi.Text = "Cắm cờ bài này rồi!";
                litHuongDan.Text = "Bạn đã qua bài này ngày " + ((DateTime)bai["NgayQua"]).ToString("dd/MM/yyyy") + ".";
            }
            else if (!DaXemHetVideo)
            {
                litHuongDan.Text = cauHoi.Rows.Count == 0
                    ? "Xem hết video để đánh dấu đã học."
                    : "Xem hết video thì " + cauHoi.Rows.Count + " câu hỏi sẽ mở ra.";
            }
            else
            {
                litHuongDan.Text = cauHoi.Rows.Count == 0
                    ? "Bấm nút dưới đây khi bạn học xong."
                    : "Đúng từ " + TienDoBLL.SoCauCanDung(cauHoi.Rows.Count) + " trên " + cauHoi.Rows.Count + " câu là qua bài.";
            }

            if (!giuDapAn || !btnNop.Visible)
            {
                rptCauHoi.DataSource = btnNop.Visible ? cauHoi : null;
                rptCauHoi.DataBind();
            }
        }

        protected string LopBai(object dong)
        {
            DataRowView bai = (DataRowView)dong;
            return (bai["NgayQua"] != DBNull.Value ? "da-qua" : (bool)bai["DuocMo"] ? "dang-mo" : "bi-khoa")
                + ((int)bai["MaBH"] == MaBHDangXem ? " dang-xem" : "");
        }

        protected string TenTrangThai(object dong)
        {
            DataRowView bai = (DataRowView)dong;
            return bai["NgayQua"] != DBNull.Value ? "đã cắm cờ" : (bool)bai["DuocMo"] ? "đang học" : "đang khóa";
        }

        // Bốn hình đảo lần lượt thay nhau theo thứ tự bài.
        protected string HinhDao(int viTri)
        {
            return HinhVe + new[] { "web", "ui", "sql", "ai" }[viTri % 4] + ".webp";
        }

        // Bài bị khóa không có liên kết. Máy chủ vẫn kiểm tra lại nếu người dùng tự gõ địa chỉ.
        protected string ThuocTinhLienKet(object dong)
        {
            DataRowView bai = (DataRowView)dong;
            if (!(bool)bai["DuocMo"])
            {
                return "aria-disabled=\"true\"";
            }
            return "href=\"" + ResolveUrl("~/HocVien/BaiHoc.aspx?khoaHoc=" + MaKH + "&amp;bai=" + bai["MaBH"]) + "\""
                + ((int)bai["MaBH"] == MaBHDangXem ? " aria-current=\"page\"" : "");
        }
    }
}

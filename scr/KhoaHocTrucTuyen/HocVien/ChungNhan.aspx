<%@ Page Title="Giấy chứng nhận" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChungNhan.aspx.cs" Inherits="KhoaHocTrucTuyen.HocVien.ChungNhan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <asp:Panel ID="pnlChuaXong" runat="server" Visible="false">
        <h1 class="h3">Bạn chưa học xong khóa này</h1>
        <p>Giấy chứng nhận được cấp khi bạn đã qua hết các bài. <a runat="server" href="~/HocVien/Default.aspx">Về khóa học của tôi</a></p>
    </asp:Panel>

    <asp:Panel ID="pnlGiay" runat="server">
        <div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4 khong-in">
            <h1 class="h3 mb-0">Giấy chứng nhận của bạn</h1>
            <button type="button" class="btn btn-nhan" onclick="window.print()">In hoặc lưu PDF</button>
        </div>
        <div class="chung-nhan">
            <div class="huy-hieu">
                <svg viewBox="0 0 120 150" aria-hidden="true"><path class="day-lua" d="m38 84-14 58 22-10 14 16 14-16 22 10-14-58Z" /><circle class="vien-dau" cx="60" cy="54" r="50" /><circle class="mat-dau" cx="60" cy="54" r="40" /><path class="dau-tich" d="m42 55 13 13 25-27" /></svg>
            </div>
            <div class="noi-dung">
                <strong>Khóa Học Trực Tuyến</strong>
                <h2>Giấy chứng nhận hoàn thành</h2>
                <span>Chứng nhận học viên</span>
                <strong class="ten"><asp:Literal ID="litHocVien" runat="server" Mode="Encode" /></strong>
                <span>đã học xong khóa</span>
                <strong class="khoa"><asp:Literal ID="litTenKH" runat="server" Mode="Encode" /></strong>
                <dl>
                    <div><dt>Ngày hoàn thành</dt><dd><asp:Literal ID="litNgay" runat="server" /></dd></div>
                    <div><dt>Giảng viên</dt><dd><asp:Literal ID="litGiangVien" runat="server" Mode="Encode" /></dd></div>
                    <div><dt>Mã giấy</dt><dd><asp:Literal ID="litMa" runat="server" /></dd></div>
                </dl>
            </div>
        </div>
        <p class="text-secondary small mt-3">Giấy do website của đồ án cấp, không phải văn bằng của Trường Đại học Trà Vinh.</p>
    </asp:Panel>
</asp:Content>

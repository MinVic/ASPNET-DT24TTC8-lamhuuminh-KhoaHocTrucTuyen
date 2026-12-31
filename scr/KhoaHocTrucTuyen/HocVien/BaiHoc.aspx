<%@ Page Title="Bài học" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BaiHoc.aspx.cs" Inherits="KhoaHocTrucTuyen.HocVien.XemBaiHoc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="DauTrang" runat="server">
    <asp:Panel ID="pnlTienDo" runat="server" CssClass="trang-vo dai-bai">
        <div class="container">
            <div class="dau-muc">
                <h1 class="h2"><asp:Literal ID="litTenKH" runat="server" Mode="Encode" /></h1>
                <strong><asp:Literal ID="litTienDo" runat="server" /></strong>
            </div>
            <%-- Các bài xếp thành dãy, kéo ngang được. Bài chưa mở thì có ổ khóa. --%>
            <ol id="dayBai" class="day-bai<%= VuaQuaBai ? " vua-qua" : "" %>" aria-label="Các bài trong khóa">
                <asp:Repeater ID="rptBaiHoc" runat="server">
                    <ItemTemplate>
                        <li>
                            <a class="bai <%# LopBai(Container.DataItem) %>" draggable="false" <%# ThuocTinhLienKet(Container.DataItem) %>>
                                <span class="so-bai"><%# Container.ItemIndex + 1 %></span>
                                <strong><%#: Eval("TieuDe") %></strong>
                                <small><%#: Eval("ThoiLuongPhut") %> phút, <%#: TenTrangThai(Container.DataItem) %></small>
                            </a>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
                <li>
                    <div class="bai <%= DaXongKhoa ? "da-qua" : "bi-dong" %>">
                        <span class="so-bai so-cuoi"></span>
                        <strong>Giấy chứng nhận</strong>
                        <asp:HyperLink ID="lnkChungNhan" runat="server" Visible="false" CssClass="btn btn-nhan btn-sm" Text="Nhận giấy" />
                        <% if (!DaXongKhoa) { %><small>Có khi qua hết các bài</small><% } %>
                    </div>
                </li>
            </ol>
        </div>
    </asp:Panel>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <asp:Panel ID="pnlChuaDangKy" runat="server" Visible="false">
        <h1 class="h3">Bạn chưa đăng ký khóa học này</h1>
        <p>Hãy đăng ký để xem bài học. <a runat="server" href="~/HocVien/Default.aspx">Về khóa học của tôi</a></p>
    </asp:Panel>

    <asp:Panel ID="pnlBaiHoc" runat="server" CssClass="row g-4 g-xl-5">
        <div class="col-lg-7 col-xl-8">
            <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="status" />
            <asp:Panel ID="pnlVideo" runat="server" Visible="false" ClientIDMode="Static">
                <video id="video" class="khung-video" controls playsinline preload="metadata"
                    controlslist="nodownload noplaybackrate" disablepictureinpicture
                    src="<%= ResolveUrl("~/XemVideo.ashx?bai=" + MaBHDangXem) %>"
                    data-ghi="<%= ResolveUrl("~/HocVien/GhiTienDo.ashx") %>" data-khoa-hoc="<%= MaKH %>"
                    data-bai="<%= MaBHDangXem %>" data-da-xem="<%= GiayDaXem %>" data-dai="<%= SoGiayVideo %>"
                    data-da-qua="<%= DaXemHetVideo ? "1" : "0" %>"></video>
                <p id="chuVideo" class="mt-2 mb-0" role="status"></p>
            </asp:Panel>
            <h2 class="h3 mt-3 mb-1"><asp:Literal ID="litTieuDe" runat="server" Mode="Encode" /></h2>
            <p class="text-secondary"><asp:Literal ID="litThoiLuong" runat="server" /></p>
            <p><asp:HyperLink ID="lnkVideo" runat="server" Target="_blank" rel="noopener" CssClass="btn btn-primary" Text="Mở video bài học" /></p>
            <p class="giu-xuong-dong"><asp:Literal ID="litNoiDung" runat="server" Mode="Encode" /></p>

            <asp:Panel ID="pnlTapTrung" runat="server" Visible="false" CssClass="khung-tap-trung mt-4">
                <h2 class="h4">Nhắc tập trung</h2>
                <p id="chuTapTrung" class="mb-2" role="status">Chuyển sang thẻ khác thì video tự dừng và màn hình tối xuống.</p>
                <video id="webcam" class="khung-webcam" muted playsinline hidden aria-label="Hình từ webcam của bạn"></video>
                <button type="button" id="nutWebcam" class="btn btn-primary"
                    data-thu-vien="<%= ResolveUrl("~/Scripts/mediapipe/") %>">Bật nhắc bằng webcam</button>
                <p class="text-secondary mt-2 mb-0">Quay đi lâu thì có lời nhắc, rời máy khoảng 20 giây thì video mới dừng. Webcam chỉ bật khi bạn đồng ý. Hình được xử lý ngay trên máy này, không lưu và không gửi đi.</p>
            </asp:Panel>
        </div>

        <div class="col-lg-5 col-xl-4">
            <asp:Panel ID="pnlCauHoi" runat="server" CssClass="khung-the ruong-cau-hoi p-4">
                <h2 id="cauHoi" class="h4"><asp:Literal ID="litTenCauHoi" runat="server" Text="Câu hỏi củng cố" /></h2>
                <p class="text-secondary mb-0"><asp:Literal ID="litHuongDan" runat="server" /></p>
                <asp:Repeater ID="rptCauHoi" runat="server" OnItemDataBound="rptCauHoi_ItemDataBound">
                    <ItemTemplate>
                        <fieldset class="mt-4">
                            <legend><%# Container.ItemIndex + 1 %>. <%#: Eval("NoiDung") %></legend>
                            <asp:HiddenField ID="hfMaCH" runat="server" Value='<%# Eval("MaCH") %>' />
                            <asp:RadioButtonList ID="rblDapAn" runat="server" RepeatLayout="UnorderedList" CssClass="dap-an" />
                        </fieldset>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Button ID="btnNop" runat="server" Text="Nộp câu trả lời" CssClass="btn btn-nhan mt-3" OnClick="btnNop_Click" />
                <asp:HyperLink ID="lnkBaiSau" runat="server" Visible="false" CssClass="btn btn-nhan mt-3" Text="Học bài tiếp theo" />
            </asp:Panel>
        </div>
    </asp:Panel>

    <% if (VuaQuaBai) { %>
    <%-- Pop-up chúc mừng, tự mở khi vừa qua bài (Scripts/truot.js). Nút bên trong lấy từ nút học tiếp trên trang. --%>
    <template id="mauQuaBai">
        <div class="qua-bai">
            <svg viewBox="0 0 80 80" aria-hidden="true"><circle cx="40" cy="40" r="36" /><path d="m24 41 11 11 22-23" /></svg>
            <h2><%= DaXongKhoa ? "Bạn đã học xong khóa này" : "Bạn đã qua bài này" %></h2>
            <p><%= DaXongKhoa ? "Giấy chứng nhận của bạn đã sẵn sàng." : "Bài tiếp theo đã mở." %></p>
        </div>
    </template>
    <% } %>
    <div id="loiNhac" class="loi-nhac" role="status" hidden></div>
    <div id="manToi" class="man-toi" role="alertdialog" aria-labelledby="tieuDeToi" hidden>
        <strong id="tieuDeToi">Video đang chờ bạn</strong>
        <span id="lyDoToi"></span>
        <button type="button" id="nutHocTiep" class="btn btn-nhan">Học tiếp</button>
    </div>
    <asp:PlaceHolder ID="phMaVideo" runat="server" Visible="false">
        <script src="<%= ResolveUrl("~/Scripts/hoc-tap.js") %>?v=3" defer></script>
        <script src="<%= ResolveUrl("~/Scripts/nhin-man-hinh.js") %>?v=2" defer></script>
    </asp:PlaceHolder>
</asp:Content>

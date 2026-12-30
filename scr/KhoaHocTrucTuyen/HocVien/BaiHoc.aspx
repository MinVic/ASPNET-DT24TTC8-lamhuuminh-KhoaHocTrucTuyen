<%@ Page Title="Bài học" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BaiHoc.aspx.cs" Inherits="KhoaHocTrucTuyen.HocVien.XemBaiHoc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="DauTrang" runat="server">
    <asp:Panel ID="pnlTienDo" runat="server" CssClass="dai-nhat py-4">
        <div class="container d-flex flex-wrap align-items-center gap-3 gap-lg-5">
            <h1 class="h4 mb-0 cot-rong"><asp:Literal ID="litTenKH" runat="server" Mode="Encode" /></h1>
            <div class="cot-hep">
                <div class="d-flex justify-content-between fw-semibold">
                    <span><asp:Literal ID="litTienDo" runat="server" /></span>
                    <span><%= PhanTram %>%</span>
                </div>
                <div class="thanh-tien-do"><div style="width: <%= PhanTram %>%"></div></div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <asp:Panel ID="pnlChuaDangKy" runat="server" Visible="false">
        <h1 class="h3">Bạn chưa đăng ký khóa học này</h1>
        <p>Hãy đăng ký để xem bài học. <a runat="server" href="~/HocVien/Default.aspx">Về khóa học của tôi</a></p>
    </asp:Panel>

    <asp:Panel ID="pnlBaiHoc" runat="server" CssClass="row g-4">
        <div class="col-lg-8">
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

            <asp:Panel ID="pnlCauHoi" runat="server" CssClass="khung-the p-4 mt-4">
                <h2 id="cauHoi" class="h4"><asp:Literal ID="litTenCauHoi" runat="server" Text="Câu hỏi củng cố" /></h2>
                <p class="text-secondary mb-0"><asp:Literal ID="litHuongDan" runat="server" /></p>
                <asp:Repeater ID="rptCauHoi" runat="server" OnItemDataBound="rptCauHoi_ItemDataBound">
                    <ItemTemplate>
                        <fieldset class="mt-4">
                            <legend class="fs-6 fw-semibold"><%# Container.ItemIndex + 1 %>. <%#: Eval("NoiDung") %></legend>
                            <asp:HiddenField ID="hfMaCH" runat="server" Value='<%# Eval("MaCH") %>' />
                            <asp:RadioButtonList ID="rblDapAn" runat="server" RepeatLayout="UnorderedList" CssClass="dap-an" />
                        </fieldset>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Button ID="btnNop" runat="server" Text="Nộp câu trả lời" CssClass="btn btn-nhan mt-3" OnClick="btnNop_Click" />
                <asp:HyperLink ID="lnkBaiSau" runat="server" Visible="false" CssClass="btn btn-nhan mt-3" Text="Học bài tiếp theo" />
            </asp:Panel>
        </div>

        <div class="col-lg-4">
            <h2 class="h5">Các bài trong khóa</h2>
            <ol class="ds-bai list-unstyled">
                <asp:Repeater ID="rptBaiHoc" runat="server">
                    <ItemTemplate>
                        <li>
                            <a class="bai <%# LopBai(Container.DataItem) %>" <%# ThuocTinhLienKet(Container.DataItem) %>>
                                <span class="dau" aria-hidden="true"></span>
                                <span><strong><%#: Eval("TieuDe") %></strong>
                                    <small><%#: Eval("ThoiLuongPhut") %> phút · <%#: TenTrangThai(Container.DataItem) %></small></span>
                            </a>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ol>
            <asp:HyperLink ID="lnkChungNhan" runat="server" Visible="false" CssClass="btn btn-nhan w-100 mb-3" Text="Học xong rồi, nhận giấy chứng nhận" />

            <asp:Panel ID="pnlTapTrung" runat="server" Visible="false" CssClass="khung-dam p-3">
                <h2 class="h5">Nhắc tập trung</h2>
                <p id="chuTapTrung" class="mb-2" role="status">Chuyển sang thẻ khác thì video tự dừng và màn hình tối xuống.</p>
                <video id="webcam" class="khung-webcam" muted playsinline hidden aria-label="Hình từ webcam của bạn"></video>
                <button type="button" id="nutWebcam" class="btn btn-nhan"
                    data-thu-vien="<%= ResolveUrl("~/Scripts/mediapipe/") %>">Bật nhắc bằng webcam</button>
                <p class="small mt-2 mb-0">Quay đi lâu thì có lời nhắc, rời máy khoảng 20 giây thì video mới dừng. Webcam chỉ bật khi bạn đồng ý. Hình được xử lý ngay trên máy này, không lưu và không gửi đi.</p>
            </asp:Panel>
        </div>
    </asp:Panel>

    <div id="loiNhac" class="loi-nhac" role="status" hidden></div>
    <div id="manToi" class="man-toi" role="alertdialog" aria-labelledby="tieuDeToi" hidden>
        <strong id="tieuDeToi">Video đang chờ bạn</strong>
        <span id="lyDoToi"></span>
        <button type="button" id="nutHocTiep" class="btn btn-nhan">Học tiếp</button>
    </div>
    <asp:PlaceHolder ID="phMaVideo" runat="server" Visible="false">
        <script src="<%= ResolveUrl("~/Scripts/hoc-tap.js") %>?v=2" defer></script>
        <script src="<%= ResolveUrl("~/Scripts/nhin-man-hinh.js") %>?v=2" defer></script>
    </asp:PlaceHolder>
</asp:Content>

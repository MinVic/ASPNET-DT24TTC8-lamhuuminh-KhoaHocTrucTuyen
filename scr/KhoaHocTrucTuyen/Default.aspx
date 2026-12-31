<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KhoaHocTrucTuyen._Default" %>
<%@ Register Src="~/Controls/DanhSachKhoaHoc.ascx" TagPrefix="uc" TagName="DanhSachKhoaHoc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="DauTrang" runat="server">
    <section class="trang-vo">
        <div class="container">
            <div class="mo-trang">
                <h1>Hôm nay bạn học gì?</h1>
                <p>Xem video, trả lời vài câu hỏi rồi mở bài tiếp theo.</p>
                <asp:Panel ID="pnlTimKiem" runat="server" DefaultButton="btnTim" CssClass="o-tim">
                    <asp:Label runat="server" AssociatedControlID="txtTuKhoa" CssClass="visually-hidden">Tìm theo tên khóa học, nội dung hoặc giảng viên</asp:Label>
                    <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="form-control" MaxLength="100" placeholder="Tìm khóa học, giảng viên" />
                    <asp:Button ID="btnTim" runat="server" Text="Tìm kiếm" CssClass="btn btn-primary" OnClick="btnTim_Click" />
                </asp:Panel>
            </div>
            <asp:Panel ID="pnlHocTiep" runat="server" Visible="false" CssClass="hoc-tiep">
                <h2 class="h5">Học tiếp: <asp:Literal ID="litHocTiep" runat="server" Mode="Encode" /></h2>
                <div class="cac-chang" aria-hidden="true">
                    <asp:Repeater ID="rptChang" runat="server">
                        <ItemTemplate><i class="<%# LopChang((int)Container.DataItem) %>"></i></ItemTemplate>
                    </asp:Repeater>
                </div>
                <p><asp:Literal ID="litTienDo" runat="server" /></p>
                <asp:HyperLink ID="lnkHocTiep" runat="server" CssClass="btn btn-nhan" Text="Vào bài đang học" />
            </asp:Panel>
        </div>
    </section>

    <section id="khoaHoc" class="muc-trang">
        <div class="container">
            <div class="dau-muc">
                <h2>Chọn môn, rồi kéo để xem</h2>
                <p class="mb-0"><asp:Literal ID="litSoKhoaHoc" runat="server" /></p>
            </div>
            <div class="hang-mon">
                <nav id="locMon" class="the-truot" aria-label="Lọc theo môn">
                    <i class="con-truot" aria-hidden="true"></i>
                    <a class="chon" href="<%= ResolveUrl("~/TimKiem.aspx") %>" data-mon="">Tất cả</a>
                    <asp:Repeater ID="rptDanhMuc" runat="server">
                        <ItemTemplate><a href="<%#: ResolveUrl("~/TimKiem.aspx?danhMuc=" + Eval("MaDM")) %>" data-mon="<%# Eval("MaDM") %>"><%#: Eval("TenDM") %></a></ItemTemplate>
                    </asp:Repeater>
                </nav>
                <div class="nut-lat">
                    <button type="button" class="nut-tron" data-lat="-1" aria-label="Xem các khóa trước"><svg class="bieu-tuong" viewBox="0 0 24 24" aria-hidden="true"><path d="m14 6-6 6 6 6" /></svg></button>
                    <button type="button" class="nut-tron" data-lat="1" aria-label="Xem các khóa sau"><svg class="bieu-tuong" viewBox="0 0 24 24" aria-hidden="true"><path d="m10 6 6 6-6 6" /></svg></button>
                </div>
            </div>
        </div>
        <uc:DanhSachKhoaHoc ID="dsKhoaHoc" runat="server" DangTruot="true" />
    </section>

    <section class="muc-trang">
        <div class="container">
            <h2>Mỗi bài học ba bước</h2>
            <ol class="ba-buoc">
                <li><strong>Xem hết video</strong>Tua nhanh thì chưa được tính.</li>
                <li><strong>Trả lời câu hỏi</strong>Đúng từ hai phần ba số câu là qua bài.</li>
                <li><strong>Mở bài tiếp theo</strong>Học xong khóa thì nhận giấy chứng nhận.</li>
            </ol>
        </div>
    </section>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="CuoiTrang" runat="server">
    <asp:Panel ID="pnlNhanXet" runat="server" CssClass="muc-trang">
        <div class="container">
            <h2>Học viên nói gì</h2>
            <div class="row row-cols-1 row-cols-md-3 g-4">
                <asp:Repeater ID="rptNhanXet" runat="server">
                    <ItemTemplate>
                        <figure class="nhan-xet col mb-0">
                            <blockquote>“<%#: Eval("NhanXet") %>”</blockquote>
                            <figcaption><strong><%#: Eval("HoTen") %></strong>, <%#: Eval("SoSao") %>/5 sao<br /><%#: Eval("TenKH") %></figcaption>
                        </figure>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

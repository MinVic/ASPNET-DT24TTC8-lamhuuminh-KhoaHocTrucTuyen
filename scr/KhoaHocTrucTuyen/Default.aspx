<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KhoaHocTrucTuyen._Default" %>
<%@ Register Src="~/Controls/DanhSachKhoaHoc.ascx" TagPrefix="uc" TagName="DanhSachKhoaHoc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="DauTrang" runat="server">
    <section class="dau-trang-chu">
        <div class="container py-4 py-lg-5">
            <div class="row align-items-center g-4">
                <div class="col-lg-6">
                    <h1>Hôm nay bạn muốn học gì?</h1>
                    <p class="fs-5">Lập trình, cơ sở dữ liệu, AI và thiết kế. Học đúng thứ tự, có câu hỏi củng cố sau mỗi bài.</p>
                    <asp:Panel ID="pnlTimKiem" runat="server" DefaultButton="btnTim">
                        <asp:Label runat="server" AssociatedControlID="txtTuKhoa" CssClass="form-label">Tìm theo tên khóa học, nội dung hoặc giảng viên</asp:Label>
                        <div class="input-group input-group-lg">
                            <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="form-control" MaxLength="100" placeholder="Ví dụ: SQL, thiết kế, Trần Thị Bình" />
                            <asp:Button ID="btnTim" runat="server" Text="Tìm kiếm" CssClass="btn btn-nhan" OnClick="btnTim_Click" />
                        </div>
                    </asp:Panel>
                    <dl class="so-lieu">
                        <div><dt>khóa học</dt><dd><asp:Literal ID="litDemKhoaHoc" runat="server" /></dd></div>
                        <div><dt>học viên</dt><dd><asp:Literal ID="litDemHocVien" runat="server" /></dd></div>
                        <div><dt>lượt đăng ký</dt><dd><asp:Literal ID="litDemDangKy" runat="server" /></dd></div>
                    </dl>
                </div>
                <div class="col-lg-6">
                    <svg viewBox="0 0 600 440" width="100%" role="img" aria-label="Bìa bốn khóa học xếp chồng lên nhau" class="hinh-khoa-hoc">
                    <circle cx="310" cy="220" r="205" fill="#2c4f9e" />
                    <g class="noi2">
                    <g transform="rotate(-10 150 130)"><rect x="42" y="50" width="220" height="164" rx="14" fill="#fff" /><path d="M42 64a14 14 0 0 1 14-14h192a14 14 0 0 1 14 14v96H42Z" fill="#3f6f5c" /><path d="M118 74h68v62h-68zM141 74v62M141 98h45M163 98v38" fill="none" stroke="#fff" stroke-width="4" stroke-linejoin="round" /><rect x="58" y="176" width="130" height="9" rx="4" fill="#101a33" /><rect x="58" y="193" width="84" height="7" rx="3" fill="#b9c4da" /></g>
                    <g transform="rotate(9 450 120)"><rect x="345" y="36" width="220" height="164" rx="14" fill="#fff" /><path d="M345 50a14 14 0 0 1 14-14h192a14 14 0 0 1 14 14v96H345Z" fill="#59509b" /><circle cx="455" cy="91" r="15" fill="none" stroke="#fff" stroke-width="4" /><path d="M455 58v9M455 115v9M422 91h9M479 91h9M432 68l6 6M472 108l6 6M478 68l-6 6M438 108l-6 6" stroke="#fff" stroke-width="4" stroke-linecap="round" /><rect x="361" y="162" width="120" height="9" rx="4" fill="#101a33" /><rect x="361" y="179" width="92" height="7" rx="3" fill="#b9c4da" /></g>
                    <g transform="rotate(7 470 320)"><rect x="372" y="246" width="210" height="158" rx="14" fill="#fff" /><path d="M372 260a14 14 0 0 1 14-14h182a14 14 0 0 1 14 14v92H372Z" fill="#2a6580" /><path d="M450 274c0-13 54-13 54 0v50c0 13-54 13-54 0ZM450 274c0 13 54 13 54 0M450 291c0 13 54 13 54 0M450 308c0 13 54 13 54 0" fill="none" stroke="#fff" stroke-width="4" /><rect x="388" y="367" width="116" height="9" rx="4" fill="#101a33" /><rect x="388" y="384" width="76" height="7" rx="3" fill="#b9c4da" /></g>
                    </g>
                    <g class="noi">
                    <rect x="106" y="172" width="312" height="232" rx="18" fill="#0b1633" opacity=".35" />
                    <rect x="96" y="158" width="312" height="232" rx="18" fill="#fff" />
                    <path d="M96 176a18 18 0 0 1 18-18h276a18 18 0 0 1 18 18v138H96Z" fill="#14265a" />
                    <path d="M200 190h104v86H200zM200 208h104M238 226l-16 15 16 15M266 226l16 15-16 15" fill="none" stroke="#8fb0f5" stroke-width="5" stroke-linejoin="round" stroke-linecap="round" />
                    <circle cx="252" cy="236" r="33" fill="#f47230" /><path d="M243 220l26 16-26 16Z" fill="#fff" />
                    <rect x="96" y="308" width="312" height="6" fill="#c3cfe6" /><rect x="96" y="308" width="186" height="6" fill="#f47230" />
                    <rect x="118" y="334" width="190" height="12" rx="6" fill="#101a33" /><rect x="118" y="358" width="120" height="9" rx="4" fill="#b9c4da" />
                    </g>
                    </svg>
                </div>
            </div>
        </div>
    </section>
    <asp:Panel ID="pnlHocTiep" runat="server" Visible="false" CssClass="dai-nhat py-4">
        <div class="container d-flex flex-wrap align-items-center gap-3 gap-lg-5">
            <strong class="cot-rong fs-5">Học tiếp: <asp:Literal ID="litHocTiep" runat="server" Mode="Encode" /></strong>
            <div class="cot-hep">
                <asp:Literal ID="litTienDo" runat="server" />
                <div class="thanh-tien-do"><div style="width: <%= PhanTram %>%"></div></div>
            </div>
            <asp:HyperLink ID="lnkHocTiep" runat="server" CssClass="btn btn-nhan" Text="Vào học tiếp" />
        </div>
    </asp:Panel>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mt-3 mb-4">
        <div>
            <h2 class="mb-1">Khóa học đang mở</h2>
            <p class="text-secondary mb-0"><asp:Literal ID="litSoKhoaHoc" runat="server" /></p>
        </div>
        <nav class="d-flex flex-wrap gap-2" aria-label="Danh mục khóa học">
            <asp:Repeater ID="rptDanhMuc" runat="server">
                <ItemTemplate><a class="nhan-dm" href="<%#: ResolveUrl("~/TimKiem.aspx?danhMuc=" + Eval("MaDM")) %>"><%#: Eval("TenDM") %></a></ItemTemplate>
            </asp:Repeater>
        </nav>
    </div>
    <uc:DanhSachKhoaHoc ID="dsKhoaHoc" runat="server" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="CuoiTrang" runat="server">
    <asp:Panel ID="pnlNhanXet" runat="server" CssClass="dau-trang-chu mt-4">
        <div class="container py-5">
            <h2 class="mb-4">Học viên nói gì</h2>
            <div class="row row-cols-1 row-cols-md-3 g-4">
                <asp:Repeater ID="rptNhanXet" runat="server">
                    <ItemTemplate>
                        <figure class="col mb-0">
                            <blockquote class="fs-5">“<%#: Eval("NhanXet") %>”</blockquote>
                            <figcaption><%#: Eval("HoTen") %> · <%#: Eval("SoSao") %>/5 sao<br /><%#: Eval("TenKH") %></figcaption>
                        </figure>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

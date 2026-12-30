<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KhoaHocTrucTuyen._Default" %>
<%@ Register Src="~/Controls/DanhSachKhoaHoc.ascx" TagPrefix="uc" TagName="DanhSachKhoaHoc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="DauTrang" runat="server">
    <%-- Cuộn trang thì máy quay bay qua từng đảo. Điểm dừng 0 là mở đầu, 1 đến 4 là các đảo, 5 là lời mời. --%>
    <section id="bay" class="bay" data-khung="<%= ResolveUrl("~/images/bay/") %>" data-canh="<%= ResolveUrl("~/images/canh/") %>">
        <div class="bay-canh">
            <div class="bay-nen" aria-hidden="true"></div>
            <canvas aria-hidden="true"></canvas>

            <div class="bay-mo-dau" data-diem="0">
                <div class="container">
                    <h1><span>Mỗi khóa học</span> <span>là một hòn đảo</span></h1>
                    <div class="bay-day">
                        <asp:Panel ID="pnlTimKiem" runat="server" DefaultButton="btnTim" CssClass="bay-tim">
                            <asp:Label runat="server" AssociatedControlID="txtTuKhoa">Tìm theo tên khóa học, nội dung hoặc giảng viên</asp:Label>
                            <div class="o-tim">
                                <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="form-control" MaxLength="100" placeholder="Ví dụ: SQL, thiết kế" />
                                <asp:Button ID="btnTim" runat="server" Text="Tìm kiếm" CssClass="btn btn-nhan" OnClick="btnTim_Click" />
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlHocTiep" runat="server" Visible="false" CssClass="hoc-tiep">
                            <div class="cot-rong">
                                <h2>Học tiếp: <asp:Literal ID="litHocTiep" runat="server" Mode="Encode" /></h2>
                                <div class="cac-chang">
                                    <asp:Repeater ID="rptChang" runat="server">
                                        <ItemTemplate><i class="<%# LopChang((int)Container.DataItem) %>" aria-hidden="true"></i></ItemTemplate>
                                    </asp:Repeater>
                                    <span><asp:Literal ID="litTienDo" runat="server" /></span>
                                </div>
                            </div>
                            <asp:HyperLink ID="lnkHocTiep" runat="server" CssClass="btn btn-nhan" Text="Đi tiếp" />
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <asp:Repeater ID="rptDao" runat="server">
                <ItemTemplate>
                    <div class="bay-the" data-diem="<%# DiemDung(Eval("AnhBia")) %>">
                        <div class="container">
                            <article>
                                <p><%#: Eval("TenDM") %>, <%#: Eval("TrinhDo").ToString().ToLower() %></p>
                                <h2><%#: Eval("TenKH") %></h2>
                                <p><%#: Eval("MoTaNgan") %></p>
                                <p>Giảng viên <%#: Eval("GiangVien") %>, <%#: Eval("ThoiLuongGio", "{0:0.#}") %> giờ học</p>
                                <a class="btn btn-nhan" href="<%#: ResolveUrl("~/ChiTiet.aspx?id=" + Eval("MaKH")) %>">Lên đảo này</a>
                            </article>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <div class="bay-ket" data-diem="5">
                <div class="container">
                    <h2>Bạn ghé đảo nào trước?</h2>
                    <a class="btn btn-nhan btn-lg" href="#khoaHoc">Xem tất cả khóa học</a>
                </div>
            </div>

            <div class="bay-tuyen" aria-hidden="true"><i></i></div>
            <a class="bay-bo-qua" href="#khoaHoc">Cuộn để đi qua từng đảo, hoặc xem ngay danh sách</a>
        </div>
    </section>

    <div id="moDau" class="mo-dau" hidden>
        <p aria-label="Introducing"><%-- mỗi chữ hiện ra lần lượt --%>
            <span>I</span><span>n</span><span>t</span><span>r</span><span>o</span><span>d</span><span>u</span><span>c</span><span>i</span><span>n</span><span>g</span></p>
        <button type="button" id="nutBoQua" class="btn">Bỏ qua</button>
    </div>
    <script src="<%= ResolveUrl("~/Scripts/bay.js") %>?v=1"></script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <div id="khoaHoc" class="dau-muc">
        <h2>Tất cả khóa học</h2>
        <div>
            <p><asp:Literal ID="litSoKhoaHoc" runat="server" /></p>
            <nav class="d-flex flex-wrap gap-2" aria-label="Danh mục khóa học">
                <asp:Repeater ID="rptDanhMuc" runat="server">
                    <ItemTemplate><a class="nhan-dm" href="<%#: ResolveUrl("~/TimKiem.aspx?danhMuc=" + Eval("MaDM")) %>"><%#: Eval("TenDM") %></a></ItemTemplate>
                </asp:Repeater>
            </nav>
        </div>
    </div>
    <uc:DanhSachKhoaHoc ID="dsKhoaHoc" runat="server" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="CuoiTrang" runat="server">
    <asp:Panel ID="pnlNhanXet" runat="server" CssClass="nhan-xet">
        <div class="container">
            <h2>Học viên nói gì</h2>
            <div class="row row-cols-1 row-cols-md-3 g-4 g-xl-5">
                <asp:Repeater ID="rptNhanXet" runat="server">
                    <ItemTemplate>
                        <figure class="col mb-0">
                            <blockquote>“<%#: Eval("NhanXet") %>”</blockquote>
                            <figcaption><strong><%#: Eval("HoTen") %></strong>, <%#: Eval("SoSao") %>/5 sao<br /><%#: Eval("TenKH") %></figcaption>
                        </figure>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

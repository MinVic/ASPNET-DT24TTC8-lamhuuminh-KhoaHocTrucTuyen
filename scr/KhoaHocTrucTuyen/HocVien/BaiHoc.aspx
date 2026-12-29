<%@ Page Title="Bài học" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BaiHoc.aspx.cs" Inherits="KhoaHocTrucTuyen.HocVien.XemBaiHoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <asp:Panel ID="pnlChuaDangKy" runat="server" Visible="false">
        <h1 class="h3">Bạn chưa đăng ký khóa học này</h1>
        <p>Hãy đăng ký để xem bài học. <a runat="server" href="~/HocVien/Default.aspx">Về khóa học của tôi</a></p>
    </asp:Panel>

    <asp:Panel ID="pnlBaiHoc" runat="server" CssClass="row g-4">
        <div class="col-lg-4">
            <h2 class="h5"><asp:Literal ID="litTenKH" runat="server" Mode="Encode" /></h2>
            <div class="list-group">
                <asp:Repeater ID="rptBaiHoc" runat="server">
                    <ItemTemplate>
                        <a class="list-group-item list-group-item-action <%# (int)Eval("MaBH") == MaBHDangXem ? "active" : "" %>"
                            href="<%#: DuongDan(Eval("MaBH")) %>"><%#: Eval("TieuDe") %></a>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
        <div class="col-lg-8">
            <h1 class="h3"><asp:Literal ID="litTieuDe" runat="server" Mode="Encode" /></h1>
            <p class="text-secondary"><asp:Literal ID="litThoiLuong" runat="server" /></p>
            <p><asp:HyperLink ID="lnkVideo" runat="server" Target="_blank" rel="noopener" CssClass="btn btn-primary" Text="Mở video bài học" /></p>
            <p class="giu-xuong-dong"><asp:Literal ID="litNoiDung" runat="server" Mode="Encode" /></p>
        </div>
    </asp:Panel>
</asp:Content>

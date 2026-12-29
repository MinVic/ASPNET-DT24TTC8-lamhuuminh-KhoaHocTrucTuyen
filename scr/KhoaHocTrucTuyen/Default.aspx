<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KhoaHocTrucTuyen._Default" %>
<%@ Register Src="~/Controls/DanhSachKhoaHoc.ascx" TagPrefix="uc" TagName="DanhSachKhoaHoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <asp:Panel ID="pnlTimKiem" runat="server" CssClass="mb-4" DefaultButton="btnTim">
        <asp:Label runat="server" AssociatedControlID="txtTuKhoa" CssClass="form-label">Bạn muốn học gì?</asp:Label>
        <div class="input-group">
            <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="form-control" MaxLength="100" placeholder="Tên khóa học, nội dung hoặc giảng viên" />
            <asp:Button ID="btnTim" runat="server" Text="Tìm kiếm" CssClass="btn btn-primary" OnClick="btnTim_Click" />
        </div>
    </asp:Panel>

    <h1 class="h3 mb-1">Khóa học đang mở</h1>
    <p class="text-secondary mb-4"><asp:Literal ID="litSoKhoaHoc" runat="server" /></p>
    <uc:DanhSachKhoaHoc ID="dsKhoaHoc" runat="server" />
</asp:Content>

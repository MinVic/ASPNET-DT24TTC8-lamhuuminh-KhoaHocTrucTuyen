<%@ Page Title="Tìm kiếm khóa học" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TimKiem.aspx.cs" Inherits="KhoaHocTrucTuyen.TimKiem" %>
<%@ Register Src="~/Controls/DanhSachKhoaHoc.ascx" TagPrefix="uc" TagName="DanhSachKhoaHoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-3">Tìm kiếm khóa học</h1>
    <asp:Panel ID="pnlTimKiem" runat="server" CssClass="row g-3 align-items-end mb-4" DefaultButton="btnTim">
        <div class="col-md-5">
            <asp:Label runat="server" AssociatedControlID="txtTuKhoa" CssClass="form-label">Từ khóa</asp:Label>
            <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="form-control" MaxLength="100" placeholder="Tên khóa học, nội dung hoặc giảng viên" />
        </div>
        <div class="col-sm-6 col-md-3">
            <asp:Label runat="server" AssociatedControlID="ddlDanhMuc" CssClass="form-label">Danh mục</asp:Label>
            <asp:DropDownList ID="ddlDanhMuc" runat="server" CssClass="form-select" DataValueField="MaDM" DataTextField="TenDM" AppendDataBoundItems="true">
                <asp:ListItem Value="" Text="Tất cả" />
            </asp:DropDownList>
        </div>
        <div class="col-sm-6 col-md-2">
            <asp:Label runat="server" AssociatedControlID="ddlTrinhDo" CssClass="form-label">Trình độ</asp:Label>
            <asp:DropDownList ID="ddlTrinhDo" runat="server" CssClass="form-select" AppendDataBoundItems="true">
                <asp:ListItem Value="" Text="Tất cả" />
            </asp:DropDownList>
        </div>
        <div class="col-md-2">
            <asp:Button ID="btnTim" runat="server" Text="Tìm kiếm" CssClass="btn btn-primary w-100" OnClick="btnTim_Click" />
        </div>
    </asp:Panel>

    <p class="text-secondary"><asp:Literal ID="litKetQua" runat="server" /></p>
    <uc:DanhSachKhoaHoc ID="dsKhoaHoc" runat="server" />
</asp:Content>

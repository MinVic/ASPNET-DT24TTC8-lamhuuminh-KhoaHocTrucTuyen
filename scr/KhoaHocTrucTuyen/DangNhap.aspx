<%@ Page Title="Đăng nhập" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="KhoaHocTrucTuyen.DangNhap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <asp:Panel ID="pnlDangNhap" runat="server" CssClass="khung-bieu-mau mx-auto" DefaultButton="btnDangNhap">
        <h1 class="h3 mb-3">Đăng nhập</h1>
        <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="alert" />

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtTenDangNhap" CssClass="form-label">Tên đăng nhập</asp:Label>
            <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" MaxLength="50" autocomplete="username" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTenDangNhap" CssClass="loi-nhap" Display="Dynamic"
                ErrorMessage="Vui lòng nhập tên đăng nhập." />
        </div>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtMatKhau" CssClass="form-label">Mật khẩu</asp:Label>
            <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" ValidateRequestMode="Disabled" CssClass="form-control" MaxLength="100" autocomplete="current-password" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMatKhau" CssClass="loi-nhap" Display="Dynamic"
                ErrorMessage="Vui lòng nhập mật khẩu." />
        </div>
        <asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập" CssClass="btn btn-primary w-100" OnClick="btnDangNhap_Click" />
        <p class="mt-3 mb-0">Chưa có tài khoản? <a runat="server" href="~/DangKy.aspx">Đăng ký</a></p>
    </asp:Panel>
</asp:Content>

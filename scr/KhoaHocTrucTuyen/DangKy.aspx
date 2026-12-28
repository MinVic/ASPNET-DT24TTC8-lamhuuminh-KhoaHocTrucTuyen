<%@ Page Title="Đăng ký" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="KhoaHocTrucTuyen.DangKy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <asp:Panel ID="pnlDangKy" runat="server" CssClass="khung-bieu-mau mx-auto" DefaultButton="btnDangKy">
        <h1 class="h3 mb-3">Đăng ký tài khoản học viên</h1>
        <asp:ValidationSummary runat="server" CssClass="alert alert-danger" HeaderText="Vui lòng kiểm tra lại:" />
        <asp:Label ID="lblLoi" runat="server" CssClass="d-block alert alert-danger" Visible="false" EnableViewState="false" role="alert" />

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtHoTen" CssClass="form-label">Họ và tên</asp:Label>
            <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" MaxLength="100" autocomplete="name" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtHoTen" CssClass="loi-nhap" Display="Dynamic"
                ErrorMessage="Vui lòng nhập họ và tên." />
        </div>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtTenDangNhap" CssClass="form-label">Tên đăng nhập</asp:Label>
            <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" MaxLength="50" autocomplete="username" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTenDangNhap" CssClass="loi-nhap" Display="Dynamic"
                ErrorMessage="Vui lòng nhập tên đăng nhập." />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtTenDangNhap" CssClass="loi-nhap" Display="Dynamic"
                ValidationExpression="[A-Za-z0-9_]{4,50}" ErrorMessage="Tên đăng nhập gồm 4 đến 50 chữ cái không dấu, chữ số hoặc dấu gạch dưới." />
            <asp:CustomValidator runat="server" ControlToValidate="txtTenDangNhap" CssClass="loi-nhap" Display="Dynamic"
                OnServerValidate="KiemTraTenDangNhap" ErrorMessage="Tên đăng nhập này đã có người dùng." />
        </div>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email</asp:Label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="120" autocomplete="email" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="loi-nhap" Display="Dynamic"
                ErrorMessage="Vui lòng nhập email." />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" CssClass="loi-nhap" Display="Dynamic"
                ValidationExpression="[^@\s]+@[^@\s]+\.[^@\s]+" ErrorMessage="Email không đúng định dạng." />
        </div>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtSoDienThoai" CssClass="form-label">Số điện thoại (không bắt buộc)</asp:Label>
            <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" TextMode="Phone" MaxLength="10" autocomplete="tel" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtSoDienThoai" CssClass="loi-nhap" Display="Dynamic"
                ValidationExpression="0[0-9]{9}" ErrorMessage="Số điện thoại gồm 10 chữ số, bắt đầu bằng 0." />
        </div>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtMatKhau" CssClass="form-label">Mật khẩu</asp:Label>
            <asp:TextBox ID="txtMatKhau" runat="server" CssClass="form-control" TextMode="Password" ValidateRequestMode="Disabled" MaxLength="100" autocomplete="new-password" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMatKhau" CssClass="loi-nhap" Display="Dynamic"
                ErrorMessage="Vui lòng nhập mật khẩu." />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtMatKhau" CssClass="loi-nhap" Display="Dynamic"
                ValidationExpression=".{8,100}" ErrorMessage="Mật khẩu phải có từ 8 đến 100 ký tự." />
        </div>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtNhapLai" CssClass="form-label">Nhập lại mật khẩu</asp:Label>
            <asp:TextBox ID="txtNhapLai" runat="server" CssClass="form-control" TextMode="Password" ValidateRequestMode="Disabled" MaxLength="100" autocomplete="new-password" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNhapLai" CssClass="loi-nhap" Display="Dynamic"
                ErrorMessage="Vui lòng nhập lại mật khẩu." />
            <asp:CompareValidator runat="server" ControlToValidate="txtNhapLai" ControlToCompare="txtMatKhau" CssClass="loi-nhap" Display="Dynamic"
                ErrorMessage="Hai mật khẩu không giống nhau." />
        </div>
        <asp:Button ID="btnDangKy" runat="server" Text="Đăng ký" CssClass="btn btn-primary w-100" OnClick="btnDangKy_Click" />
        <p class="mt-3 mb-0">Đã có tài khoản? <a runat="server" href="~/DangNhap.aspx">Đăng nhập</a></p>
    </asp:Panel>
</asp:Content>

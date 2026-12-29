<%@ Page Title="Hồ sơ cá nhân" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HoSo.aspx.cs" Inherits="KhoaHocTrucTuyen.HocVien.HoSo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-4">Hồ sơ cá nhân</h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="status" />
    <div class="row g-5">
        <asp:Panel ID="pnlThongTin" runat="server" CssClass="col-md-6" DefaultButton="btnLuu">
            <h2 class="h5">Thông tin</h2>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtHoTen" CssClass="form-label">Họ và tên</asp:Label>
                <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" MaxLength="100" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtHoTen" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="ThongTin" ErrorMessage="Vui lòng nhập họ và tên." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email</asp:Label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="120" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="ThongTin" ErrorMessage="Vui lòng nhập email." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="ThongTin" ValidationExpression="[^@\s]+@[^@\s]+\.[^@\s]+" ErrorMessage="Email không đúng định dạng." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtSoDienThoai" CssClass="form-label">Số điện thoại (không bắt buộc)</asp:Label>
                <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" TextMode="Phone" MaxLength="10" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtSoDienThoai" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="ThongTin" ValidationExpression="0[0-9]{9}" ErrorMessage="Số điện thoại gồm 10 chữ số, bắt đầu bằng 0." />
            </div>
            <asp:Button ID="btnLuu" runat="server" Text="Lưu thông tin" CssClass="btn btn-primary" ValidationGroup="ThongTin" OnClick="btnLuu_Click" />
        </asp:Panel>
        <asp:Panel ID="pnlMatKhau" runat="server" CssClass="col-md-6" DefaultButton="btnDoiMatKhau">
            <h2 class="h5">Đổi mật khẩu</h2>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtMatKhauCu" CssClass="form-label">Mật khẩu hiện tại</asp:Label>
                <asp:TextBox ID="txtMatKhauCu" runat="server" CssClass="form-control" TextMode="Password" ValidateRequestMode="Disabled" MaxLength="100" autocomplete="current-password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMatKhauCu" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="MatKhau" ErrorMessage="Vui lòng nhập mật khẩu hiện tại." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtMatKhauMoi" CssClass="form-label">Mật khẩu mới</asp:Label>
                <asp:TextBox ID="txtMatKhauMoi" runat="server" CssClass="form-control" TextMode="Password" ValidateRequestMode="Disabled" MaxLength="100" autocomplete="new-password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMatKhauMoi" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="MatKhau" ErrorMessage="Vui lòng nhập mật khẩu mới." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtMatKhauMoi" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="MatKhau" ValidationExpression=".{8,100}" ErrorMessage="Mật khẩu phải có từ 8 đến 100 ký tự." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtNhapLai" CssClass="form-label">Nhập lại mật khẩu mới</asp:Label>
                <asp:TextBox ID="txtNhapLai" runat="server" CssClass="form-control" TextMode="Password" ValidateRequestMode="Disabled" MaxLength="100" autocomplete="new-password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNhapLai" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="MatKhau" ErrorMessage="Vui lòng nhập lại mật khẩu mới." />
                <asp:CompareValidator runat="server" ControlToValidate="txtNhapLai" ControlToCompare="txtMatKhauMoi" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="MatKhau" ErrorMessage="Hai mật khẩu không giống nhau." />
            </div>
            <asp:Button ID="btnDoiMatKhau" runat="server" Text="Đổi mật khẩu" CssClass="btn btn-primary" ValidationGroup="MatKhau" OnClick="btnDoiMatKhau_Click" />
        </asp:Panel>
    </div>
</asp:Content>

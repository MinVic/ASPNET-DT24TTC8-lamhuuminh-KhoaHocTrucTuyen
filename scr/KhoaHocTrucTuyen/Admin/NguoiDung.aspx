<%@ Page Title="Người dùng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="NguoiDung.aspx.cs" Inherits="KhoaHocTrucTuyen.Admin.QuanLyNguoiDung" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-4">Người dùng</h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="status" />
    <asp:Panel ID="pnlTim" runat="server" CssClass="d-flex flex-wrap gap-2 mb-3" DefaultButton="btnTim">
        <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="form-control w-auto flex-grow-1" MaxLength="100" placeholder="Họ tên, tên đăng nhập hoặc email" aria-label="Từ khóa" />
        <asp:DropDownList ID="ddlVaiTro" runat="server" CssClass="form-select w-auto" aria-label="Vai trò">
            <asp:ListItem Value="" Text="Tất cả vai trò" />
            <asp:ListItem Value="HocVien" Text="Học viên" />
            <asp:ListItem Value="GiangVien" Text="Giảng viên" />
            <asp:ListItem Value="Admin" Text="Quản trị viên" />
        </asp:DropDownList>
        <asp:Button ID="btnTim" runat="server" Text="Tìm" CssClass="btn btn-primary" CausesValidation="false" OnClick="btnTim_Click" />
    </asp:Panel>
    <div class="table-responsive">
        <asp:GridView ID="gvNguoiDung" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table align-middle"
            AllowPaging="true" PageSize="10" OnPageIndexChanging="gvNguoiDung_PageIndexChanging" OnRowCommand="gvNguoiDung_RowCommand"
            EmptyDataText="Không có người dùng phù hợp.">
            <PagerStyle CssClass="phan-trang" />
            <Columns>
                <asp:BoundField DataField="HoTen" HeaderText="Họ tên" />
                <asp:BoundField DataField="TenDangNhap" HeaderText="Tên đăng nhập" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="SoDienThoai" HeaderText="Điện thoại" />
                <asp:TemplateField HeaderText="Vai trò"><ItemTemplate><%#: TenVaiTro(Eval("VaiTro")) %></ItemTemplate></asp:TemplateField>
                <asp:TemplateField HeaderText="Trạng thái"><ItemTemplate><%#: (bool)Eval("TrangThai") ? "Hoạt động" : "Bị khóa" %></ItemTemplate></asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" CssClass="btn btn-outline-secondary btn-sm" CausesValidation="false" CommandName="DoiTrangThai"
                            CommandArgument='<%# Eval("MaND") %>' Text='<%# (bool)Eval("TrangThai") ? "Khóa" : "Mở khóa" %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <asp:Panel ID="pnlGiangVien" runat="server" CssClass="khung-bieu-mau mt-4" DefaultButton="btnThem">
        <h2 class="h5">Thêm giảng viên</h2>
        <p class="text-secondary small">Giảng viên chỉ được gắn với khóa học, không đăng nhập vào website.</p>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtTenDangNhap" CssClass="form-label">Tên đăng nhập</asp:Label>
                <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" MaxLength="50" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTenDangNhap" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="GiangVien" ErrorMessage="Vui lòng nhập tên đăng nhập." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtTenDangNhap" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="GiangVien" ValidationExpression="[A-Za-z0-9_]{4,50}" ErrorMessage="Tên đăng nhập gồm 4 đến 50 chữ cái không dấu, chữ số hoặc dấu gạch dưới." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtHoTen" CssClass="form-label">Họ và tên</asp:Label>
                <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" MaxLength="100" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtHoTen" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="GiangVien" ErrorMessage="Vui lòng nhập họ và tên." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email</asp:Label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="120" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="GiangVien" ErrorMessage="Vui lòng nhập email." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="GiangVien" ValidationExpression="[^@\s]+@[^@\s]+\.[^@\s]+" ErrorMessage="Email không đúng định dạng." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtSoDienThoai" CssClass="form-label">Số điện thoại (không bắt buộc)</asp:Label>
                <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" TextMode="Phone" MaxLength="10" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtSoDienThoai" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="GiangVien" ValidationExpression="0[0-9]{9}" ErrorMessage="Số điện thoại gồm 10 chữ số, bắt đầu bằng 0." />
            </div>
            <asp:Button ID="btnThem" runat="server" Text="Thêm giảng viên" CssClass="btn btn-primary" ValidationGroup="GiangVien" OnClick="btnThem_Click" />
    </asp:Panel>
</asp:Content>

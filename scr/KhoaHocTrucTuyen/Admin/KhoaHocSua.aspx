<%@ Page Title="Thông tin khóa học" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="KhoaHocSua.aspx.cs" Inherits="KhoaHocTrucTuyen.Admin.SuaKhoaHoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-4"><asp:Literal ID="litTieuDe" runat="server" Text="Thêm khóa học" /></h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="alert" />
    <asp:Panel ID="pnlKhoaHoc" runat="server" CssClass="khung-rong" DefaultButton="btnLuu">
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtTenKH" CssClass="form-label">Tên khóa học</asp:Label>
                <asp:TextBox ID="txtTenKH" runat="server" CssClass="form-control" MaxLength="200" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTenKH" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="KhoaHoc" ErrorMessage="Vui lòng nhập tên khóa học." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtMoTaNgan" CssClass="form-label">Mô tả ngắn (hiện ở danh sách)</asp:Label>
                <asp:TextBox ID="txtMoTaNgan" runat="server" CssClass="form-control" MaxLength="500" ValidateRequestMode="Disabled" />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtMoTaChiTiet" CssClass="form-label">Mô tả chi tiết</asp:Label>
                <asp:TextBox ID="txtMoTaChiTiet" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" ValidateRequestMode="Disabled" />
            </div>
            <div class="row">
                <div class="col-sm-6 mb-3">
                    <asp:Label runat="server" AssociatedControlID="ddlDanhMuc" CssClass="form-label">Danh mục</asp:Label>
                    <asp:DropDownList ID="ddlDanhMuc" runat="server" CssClass="form-select" DataValueField="MaDM" DataTextField="TenDM" />
                </div>
                <div class="col-sm-6 mb-3">
                    <asp:Label runat="server" AssociatedControlID="ddlGiangVien" CssClass="form-label">Giảng viên</asp:Label>
                    <asp:DropDownList ID="ddlGiangVien" runat="server" CssClass="form-select" DataValueField="MaND" DataTextField="HoTen" />
                </div>
                <div class="col-sm-6 mb-3">
                    <asp:Label runat="server" AssociatedControlID="ddlTrinhDo" CssClass="form-label">Trình độ</asp:Label>
                    <asp:DropDownList ID="ddlTrinhDo" runat="server" CssClass="form-select" />
                </div>
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtHocPhi" CssClass="form-label">Học phí (đồng, 0 là miễn phí)</asp:Label>
                <asp:TextBox ID="txtHocPhi" runat="server" CssClass="form-control" MaxLength="9" inputmode="numeric" Text="0" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtHocPhi" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="KhoaHoc" ErrorMessage="Vui lòng nhập học phí." />
                <asp:RangeValidator runat="server" ControlToValidate="txtHocPhi" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="KhoaHoc" Type="Integer" MinimumValue="0" MaximumValue="999999999" ErrorMessage="Học phí là số nguyên từ 0 trở lên, không có dấu chấm." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtThoiLuong" CssClass="form-label">Thời lượng (giờ, ví dụ 12,5)</asp:Label>
                <asp:TextBox ID="txtThoiLuong" runat="server" CssClass="form-control" MaxLength="6" inputmode="decimal" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtThoiLuong" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="KhoaHoc" ErrorMessage="Vui lòng nhập thời lượng." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtThoiLuong" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="KhoaHoc" ValidationExpression="[0-9]{1,4}([.,][0-9])?" ErrorMessage="Thời lượng là số giờ, có thể có một chữ số thập phân, ví dụ 12,5." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="fuAnhBia" CssClass="form-label">Ảnh bìa (JPG hoặc PNG, tối đa 2 MB; để trống nếu giữ ảnh cũ)</asp:Label>
                <asp:FileUpload ID="fuAnhBia" runat="server" CssClass="form-control" accept=".jpg,.jpeg,.png" />
            </div>
            <div class="form-check mb-3">
                <input type="checkbox" id="chkTrangThai" runat="server" class="form-check-input" checked="checked" />
                <asp:Label runat="server" AssociatedControlID="chkTrangThai" CssClass="form-check-label">Đang mở (hiện ở trang chủ)</asp:Label>
            </div>
            <asp:Button ID="btnLuu" runat="server" Text="Lưu" CssClass="btn btn-primary" ValidationGroup="KhoaHoc" OnClick="btnLuu_Click" />
            <a class="btn btn-outline-secondary" runat="server" href="~/Admin/KhoaHoc.aspx">Quay lại</a>
    </asp:Panel>
</asp:Content>

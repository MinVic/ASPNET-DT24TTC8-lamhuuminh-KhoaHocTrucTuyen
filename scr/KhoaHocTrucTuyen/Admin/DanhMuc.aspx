<%@ Page Title="Danh mục" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="DanhMuc.aspx.cs" Inherits="KhoaHocTrucTuyen.Admin.QuanLyDanhMuc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-4">Danh mục</h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="status" />
    <div class="table-responsive">
        <asp:GridView ID="gvDanhMuc" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table align-middle"
            OnRowCommand="gvDanhMuc_RowCommand" EmptyDataText="Chưa có danh mục nào.">
            <Columns>
                <asp:BoundField DataField="TenDM" HeaderText="Tên danh mục" />
                <asp:BoundField DataField="MoTa" HeaderText="Mô tả" />
                <asp:BoundField DataField="SoKhoaHoc" HeaderText="Số khóa học" />
                <asp:TemplateField HeaderText="Trạng thái"><ItemTemplate><%#: (bool)Eval("TrangThai") ? "Hiển thị" : "Đang ẩn" %></ItemTemplate></asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" CssClass="btn btn-outline-secondary btn-sm" CausesValidation="false" CommandName="ChonSua"
                            CommandArgument='<%# Eval("MaDM") %>' Text="Sửa" />
                        <asp:LinkButton runat="server" CssClass="btn btn-outline-danger btn-sm" CausesValidation="false" CommandName="Xoa"
                            CommandArgument='<%# Eval("MaDM") %>' Text="Xóa" OnClientClick="return hoiLai(this, 'Bạn chắc chắn muốn xóa?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <asp:Panel ID="pnlDanhMuc" runat="server" CssClass="khung-rong mt-4" DefaultButton="btnLuu">
        <h2 class="h5"><asp:Literal ID="litBieuMau" runat="server" Text="Thêm danh mục" /></h2>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtTenDM" CssClass="form-label">Tên danh mục</asp:Label>
                <asp:TextBox ID="txtTenDM" runat="server" CssClass="form-control" MaxLength="100" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTenDM" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="DanhMuc" ErrorMessage="Vui lòng nhập tên danh mục." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtMoTa" CssClass="form-label">Mô tả (không bắt buộc)</asp:Label>
                <asp:TextBox ID="txtMoTa" runat="server" CssClass="form-control" MaxLength="300" />
            </div>
            <div class="form-check mb-3">
                <input type="checkbox" id="chkTrangThai" runat="server" class="form-check-input" checked="checked" />
                <asp:Label runat="server" AssociatedControlID="chkTrangThai" CssClass="form-check-label">Hiển thị</asp:Label>
            </div>
            <asp:Button ID="btnLuu" runat="server" Text="Thêm" CssClass="btn btn-primary" ValidationGroup="DanhMuc" OnClick="btnLuu_Click" />
            <asp:Button ID="btnBoQua" runat="server" Text="Bỏ qua" CssClass="btn btn-outline-secondary" CausesValidation="false" Visible="false" OnClick="btnBoQua_Click" />
    </asp:Panel>
</asp:Content>

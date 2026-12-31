<%@ Page Title="Khóa học" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="KhoaHoc.aspx.cs" Inherits="KhoaHocTrucTuyen.Admin.QuanLyKhoaHoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
        <h1 class="h3 mb-0">Khóa học</h1>
        <a class="btn btn-primary" runat="server" href="~/Admin/KhoaHocSua.aspx">Thêm khóa học</a>
    </div>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="status" />
    <asp:Panel ID="pnlTim" runat="server" CssClass="d-flex gap-2 mb-3" DefaultButton="btnTim">
        <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="form-control" MaxLength="100" placeholder="Tên khóa học hoặc giảng viên" aria-label="Từ khóa" />
        <asp:Button ID="btnTim" runat="server" Text="Tìm" CssClass="btn btn-primary" OnClick="btnTim_Click" />
    </asp:Panel>
    <div class="table-responsive">
        <asp:GridView ID="gvKhoaHoc" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table align-middle"
            AllowPaging="true" PageSize="10" OnPageIndexChanging="gvKhoaHoc_PageIndexChanging" OnRowCommand="gvKhoaHoc_RowCommand"
            EmptyDataText="Không có khóa học phù hợp.">
            <PagerStyle CssClass="phan-trang" />
            <Columns>
                <asp:BoundField DataField="TenKH" HeaderText="Tên khóa học" />
                <asp:BoundField DataField="TenDM" HeaderText="Danh mục" />
                <asp:BoundField DataField="GiangVien" HeaderText="Giảng viên" />
                <asp:BoundField DataField="HocPhi" HeaderText="Học phí (đ)" DataFormatString="{0:N0}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                <asp:BoundField DataField="SoHocVien" HeaderText="Học viên" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                <asp:TemplateField HeaderText="Trạng thái"><ItemTemplate><%#: (bool)Eval("TrangThai") ? "Đang mở" : "Đang ẩn" %></ItemTemplate></asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <div class="d-flex gap-1">
                            <asp:HyperLink runat="server" CssClass="btn btn-outline-secondary btn-sm" Text="Sửa" NavigateUrl='<%# "~/Admin/KhoaHocSua.aspx?id=" + Eval("MaKH") %>' />
                            <asp:HyperLink runat="server" CssClass="btn btn-outline-secondary btn-sm text-nowrap" Text="Bài học" NavigateUrl='<%# "~/Admin/BaiHoc.aspx?khoaHoc=" + Eval("MaKH") %>' />
                            <asp:LinkButton runat="server" CssClass="btn btn-outline-secondary btn-sm" CommandName="DoiTrangThai"
                                CommandArgument='<%# Eval("MaKH") %>' Text='<%# (bool)Eval("TrangThai") ? "Ẩn" : "Mở" %>' />
                            <asp:LinkButton runat="server" CssClass="btn btn-outline-danger btn-sm" CommandName="Xoa"
                                CommandArgument='<%# Eval("MaKH") %>' Text="Xóa" OnClientClick="return hoiLai(this, 'Xóa khóa học cùng các bài học của nó?');" />
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>

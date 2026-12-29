<%@ Page Title="Thống kê" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ThongKe.aspx.cs" Inherits="KhoaHocTrucTuyen.Admin.ThongKe" %>
<%@ Import Namespace="KhoaHocTrucTuyen.Common" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-1">Thống kê</h1>
    <p class="text-secondary mb-4">Không tính các lượt đăng ký đã hủy. Doanh thu là số dự kiến theo học phí lúc đăng ký.</p>

    <h2 class="h5">Theo danh mục</h2>
    <div class="table-responsive mb-4">
        <asp:GridView ID="gvDanhMuc" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table" EmptyDataText="Chưa có danh mục nào.">
            <Columns>
                <asp:BoundField DataField="TenDM" HeaderText="Danh mục" />
                <asp:BoundField DataField="SoKhoaHoc" HeaderText="Khóa học" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                <asp:BoundField DataField="TongLuotDangKy" HeaderText="Lượt đăng ký" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                <asp:BoundField DataField="TongDoanhThu" HeaderText="Doanh thu (đ)" DataFormatString="{0:N0}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
            </Columns>
        </asp:GridView>
    </div>

    <div class="d-flex align-items-center gap-2 mb-2">
        <h2 class="h5 mb-0">Theo tháng, năm</h2>
        <asp:DropDownList ID="ddlNam" runat="server" CssClass="form-select form-select-sm w-auto" AutoPostBack="true"
            OnSelectedIndexChanged="ddlNam_SelectedIndexChanged" aria-label="Năm" />
    </div>
    <div class="table-responsive mb-4">
        <asp:GridView ID="gvThang" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table" EmptyDataText="Năm này chưa có lượt đăng ký nào.">
            <Columns>
                <asp:BoundField DataField="Thang" HeaderText="Tháng" />
                <asp:BoundField DataField="SoLuot" HeaderText="Lượt đăng ký" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                <asp:BoundField DataField="DoanhThu" HeaderText="Doanh thu (đ)" DataFormatString="{0:N0}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
            </Columns>
        </asp:GridView>
    </div>

    <h2 class="h5">Khóa học nổi bật</h2>
    <div class="table-responsive">
        <asp:GridView ID="gvNoiBat" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table" EmptyDataText="Chưa có lượt đăng ký nào.">
            <Columns>
                <asp:BoundField DataField="TenKH" HeaderText="Khóa học" />
                <asp:BoundField DataField="SoLuot" HeaderText="Lượt đăng ký" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                <asp:TemplateField HeaderText="Đánh giá"><ItemTemplate><%#: DinhDang.Diem(Eval("DiemTrungBinh")) %></ItemTemplate></asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>

<%@ Page Title="Tổng quan" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KhoaHocTrucTuyen.Admin.TongQuan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-4">Tổng quan</h1>
    <div class="row row-cols-2 row-cols-xl-4 g-3 mb-4">
        <div class="col"><div class="border rounded p-3 h-100">
            <p class="text-secondary mb-1">Khóa học</p>
            <p class="h4 mb-0"><asp:Literal ID="litSoKhoaHoc" runat="server" /></p>
        </div></div>
        <div class="col"><div class="border rounded p-3 h-100">
            <p class="text-secondary mb-1">Học viên</p>
            <p class="h4 mb-0"><asp:Literal ID="litSoHocVien" runat="server" /></p>
        </div></div>
        <div class="col"><div class="border rounded p-3 h-100">
            <p class="text-secondary mb-1">Lượt đăng ký</p>
            <p class="h4 mb-0"><asp:Literal ID="litSoLuotDangKy" runat="server" /></p>
        </div></div>
        <div class="col"><div class="border rounded p-3 h-100">
            <p class="text-secondary mb-1">Doanh thu dự kiến</p>
            <p class="h4 mb-0"><asp:Literal ID="litDoanhThu" runat="server" /></p>
        </div></div>
    </div>

    <h2 class="h5">Lượt đăng ký mới nhất</h2>
    <div class="table-responsive">
        <asp:GridView ID="gvDangKy" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table align-middle"
            EmptyDataText="Chưa có lượt đăng ký nào.">
            <Columns>
                <asp:BoundField DataField="NgayDangKy" HeaderText="Ngày" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="HocVien" HeaderText="Học viên" />
                <asp:BoundField DataField="TenKH" HeaderText="Khóa học" />
                <asp:BoundField DataField="HocPhiLucDK" HeaderText="Học phí (đ)" DataFormatString="{0:N0}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                <asp:BoundField DataField="TrangThai" HeaderText="Trạng thái" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>

<%@ Page Title="Khóa học của tôi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KhoaHocTrucTuyen.HocVien.KhoaHocCuaToi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-4">Khóa học của tôi</h1>
    <div class="table-responsive">
        <asp:GridView ID="gvKhoaHoc" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table align-middle"
            EmptyDataText="Bạn chưa đăng ký khóa học nào.">
            <Columns>
                <asp:BoundField DataField="TenKH" HeaderText="Khóa học" />
                <asp:BoundField DataField="GiangVien" HeaderText="Giảng viên" />
                <asp:BoundField DataField="NgayDangKy" HeaderText="Ngày đăng ký" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="HocPhiLucDK" HeaderText="Học phí (đ)" DataFormatString="{0:N0}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                <asp:BoundField DataField="TrangThai" HeaderText="Trạng thái" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>

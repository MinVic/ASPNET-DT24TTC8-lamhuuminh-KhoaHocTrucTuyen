<%@ Page Title="Khóa học của tôi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KhoaHocTrucTuyen.HocVien.KhoaHocCuaToi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="mb-4">Khóa học của tôi</h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="status" />
    <div class="table-responsive">
        <asp:GridView ID="gvKhoaHoc" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table align-middle"
            DataKeyNames="MaKH" OnRowCommand="gvKhoaHoc_RowCommand" EmptyDataText="Bạn chưa đăng ký khóa học nào.">
            <Columns>
                <asp:BoundField DataField="TenKH" HeaderText="Khóa học" />
                <asp:BoundField DataField="GiangVien" HeaderText="Giảng viên" />
                <asp:BoundField DataField="NgayDangKy" HeaderText="Ngày đăng ký" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="HocPhiLucDK" HeaderText="Học phí (đ)" DataFormatString="{0:N0}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                <asp:BoundField DataField="TrangThai" HeaderText="Trạng thái" />
                <asp:TemplateField HeaderText="Tiến độ">
                    <ItemTemplate>
                        <%# Eval("SoBaiQua") %>/<%# Eval("SoBai") %> bài
                        <div class="thanh-tien-do nho"><div style="width: <%# PhanTram(Eval("SoBaiQua"), Eval("SoBai")) %>%"></div></div>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:HyperLink runat="server" CssClass="btn btn-primary btn-sm" Text="Vào học"
                            NavigateUrl='<%# "~/HocVien/BaiHoc.aspx?khoaHoc=" + Eval("MaKH") %>' Visible='<%# !LaDaHuy(Eval("TrangThai")) %>' />
                        <asp:HyperLink runat="server" CssClass="btn btn-nhan btn-sm" Text="Giấy chứng nhận"
                            NavigateUrl='<%# "~/HocVien/ChungNhan.aspx?khoaHoc=" + Eval("MaKH") %>'
                            Visible='<%# !LaDaHuy(Eval("TrangThai")) && PhanTram(Eval("SoBaiQua"), Eval("SoBai")) == 100 %>' />
                        <asp:LinkButton runat="server" CssClass="btn btn-outline-danger btn-sm" Text="Hủy" CommandName="Huy"
                            CommandArgument='<%# Eval("MaKH") %>' Visible='<%# LaDangHoc(Eval("TrangThai")) %>'
                            OnClientClick="return hoiLai(this, 'Hủy khóa học này?', 'Bạn vẫn đăng ký lại được sau này.');" />
                        <asp:HyperLink runat="server" CssClass="btn btn-outline-secondary btn-sm" Text="Xem khóa học"
                            NavigateUrl='<%# "~/ChiTiet.aspx?id=" + Eval("MaKH") %>' Visible='<%# LaDaHuy(Eval("TrangThai")) %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>

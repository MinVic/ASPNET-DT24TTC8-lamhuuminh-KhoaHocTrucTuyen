<%@ Page Title="Lượt đăng ký" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="KhoaHocTrucTuyen.Admin.QuanLyDangKy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-4">Lượt đăng ký</h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="status" />
    <asp:Panel ID="pnlTim" runat="server" CssClass="d-flex flex-wrap gap-2 mb-3" DefaultButton="btnTim">
        <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="form-control w-auto flex-grow-1" MaxLength="100" placeholder="Tên học viên hoặc khóa học" aria-label="Từ khóa" />
        <asp:DropDownList ID="ddlTrangThai" runat="server" CssClass="form-select w-auto" AppendDataBoundItems="true" aria-label="Trạng thái">
            <asp:ListItem Value="" Text="Tất cả trạng thái" />
        </asp:DropDownList>
        <asp:Button ID="btnTim" runat="server" Text="Tìm" CssClass="btn btn-primary" OnClick="btnTim_Click" />
    </asp:Panel>
    <div class="table-responsive">
        <asp:GridView ID="gvDangKy" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table align-middle"
            DataKeyNames="MaDK" AllowPaging="true" PageSize="10" OnPageIndexChanging="gvDangKy_PageIndexChanging"
            OnRowCommand="gvDangKy_RowCommand" OnRowDataBound="gvDangKy_RowDataBound" EmptyDataText="Không có lượt đăng ký phù hợp.">
            <PagerStyle CssClass="phan-trang" />
            <Columns>
                <asp:BoundField DataField="NgayDangKy" HeaderText="Ngày" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="HocVien" HeaderText="Học viên" />
                <asp:BoundField DataField="TenKH" HeaderText="Khóa học" />
                <asp:BoundField DataField="HocPhiLucDK" HeaderText="Học phí (đ)" DataFormatString="{0:N0}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                <asp:TemplateField HeaderText="Trạng thái">
                    <ItemTemplate>
                        <div class="d-flex gap-1">
                            <asp:DropDownList ID="ddlTrangThaiMoi" runat="server" CssClass="form-select form-select-sm w-auto" aria-label="Trạng thái" />
                            <asp:LinkButton runat="server" CssClass="btn btn-outline-secondary btn-sm" CommandName="DoiTrangThai"
                                CommandArgument='<%# ((GridViewRow)Container).RowIndex %>' Text="Lưu" />
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>

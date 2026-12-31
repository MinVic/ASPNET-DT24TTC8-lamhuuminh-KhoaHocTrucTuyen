<%@ Page Title="Câu hỏi" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="CauHoi.aspx.cs" Inherits="KhoaHocTrucTuyen.Admin.QuanLyCauHoi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <p class="mb-1"><asp:HyperLink ID="lnkQuayLai" runat="server" Text="Quay lại danh sách bài học" /></p>
    <h1 class="h3 mb-4">Câu hỏi: <asp:Literal ID="litTieuDe" runat="server" Mode="Encode" /></h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="status" />
    <div class="table-responsive">
        <asp:GridView ID="gvCauHoi" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table align-middle"
            OnRowCommand="gvCauHoi_RowCommand" EmptyDataText="Bài học chưa có câu hỏi. Học viên chỉ cần xem hết video là qua bài.">
            <Columns>
                <asp:BoundField DataField="NoiDung" HeaderText="Câu hỏi" />
                <asp:BoundField DataField="DapAnA" HeaderText="A" />
                <asp:BoundField DataField="DapAnB" HeaderText="B" />
                <asp:BoundField DataField="DapAnC" HeaderText="C" />
                <asp:BoundField DataField="DapAnDung" HeaderText="Đúng" />
                <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-nowrap">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" CssClass="btn btn-outline-secondary btn-sm" CausesValidation="false" CommandName="ChonSua"
                            CommandArgument='<%# Eval("MaCH") %>' Text="Sửa" />
                        <asp:LinkButton runat="server" CssClass="btn btn-outline-danger btn-sm" CausesValidation="false" CommandName="Xoa"
                            CommandArgument='<%# Eval("MaCH") %>' Text="Xóa" OnClientClick="return hoiLai(this, 'Bạn chắc chắn muốn xóa?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <asp:Panel ID="pnlCauHoi" runat="server" CssClass="khung-rong mt-4" DefaultButton="btnLuu">
        <h2 class="h5"><asp:Literal ID="litBieuMau" runat="server" Text="Thêm câu hỏi" /></h2>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtNoiDung" CssClass="form-label">Câu hỏi</asp:Label>
            <asp:TextBox ID="txtNoiDung" runat="server" CssClass="form-control" MaxLength="500" ValidateRequestMode="Disabled" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNoiDung" CssClass="loi-nhap" Display="Dynamic"
                ValidationGroup="CauHoi" ErrorMessage="Vui lòng nhập câu hỏi." />
        </div>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtDapAnA" CssClass="form-label">Đáp án A</asp:Label>
            <asp:TextBox ID="txtDapAnA" runat="server" CssClass="form-control" MaxLength="300" ValidateRequestMode="Disabled" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDapAnA" CssClass="loi-nhap" Display="Dynamic"
                ValidationGroup="CauHoi" ErrorMessage="Vui lòng nhập đáp án A." />
        </div>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtDapAnB" CssClass="form-label">Đáp án B</asp:Label>
            <asp:TextBox ID="txtDapAnB" runat="server" CssClass="form-control" MaxLength="300" ValidateRequestMode="Disabled" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDapAnB" CssClass="loi-nhap" Display="Dynamic"
                ValidationGroup="CauHoi" ErrorMessage="Vui lòng nhập đáp án B." />
        </div>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtDapAnC" CssClass="form-label">Đáp án C</asp:Label>
            <asp:TextBox ID="txtDapAnC" runat="server" CssClass="form-control" MaxLength="300" ValidateRequestMode="Disabled" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDapAnC" CssClass="loi-nhap" Display="Dynamic"
                ValidationGroup="CauHoi" ErrorMessage="Vui lòng nhập đáp án C." />
        </div>
        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="ddlDapAnDung" CssClass="form-label">Đáp án đúng</asp:Label>
            <asp:DropDownList ID="ddlDapAnDung" runat="server" CssClass="form-select w-auto">
                <asp:ListItem Value="A" />
                <asp:ListItem Value="B" />
                <asp:ListItem Value="C" />
            </asp:DropDownList>
        </div>
        <asp:Button ID="btnLuu" runat="server" Text="Thêm" CssClass="btn btn-primary" ValidationGroup="CauHoi" OnClick="btnLuu_Click" />
        <asp:Button ID="btnBoQua" runat="server" Text="Bỏ qua" CssClass="btn btn-outline-secondary" CausesValidation="false" Visible="false" OnClick="btnBoQua_Click" />
    </asp:Panel>
</asp:Content>

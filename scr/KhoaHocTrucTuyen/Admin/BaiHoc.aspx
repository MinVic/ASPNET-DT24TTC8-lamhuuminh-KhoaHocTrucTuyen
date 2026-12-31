<%@ Page Title="Bài học" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="BaiHoc.aspx.cs" Inherits="KhoaHocTrucTuyen.Admin.QuanLyBaiHoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <p class="mb-1"><a runat="server" href="~/Admin/KhoaHoc.aspx">Quay lại danh sách khóa học</a></p>
    <h1 class="h3 mb-4">Bài học: <asp:Literal ID="litTenKH" runat="server" Mode="Encode" /></h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="status" />
    <div class="table-responsive">
        <asp:GridView ID="gvBaiHoc" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table align-middle"
            OnRowCommand="gvBaiHoc_RowCommand" EmptyDataText="Khóa học chưa có bài học.">
            <Columns>
                <asp:BoundField DataField="ThuTu" HeaderText="Thứ tự" />
                <asp:BoundField DataField="TieuDe" HeaderText="Tiêu đề" />
                <asp:BoundField DataField="ThoiLuongPhut" HeaderText="Phút" />
                <asp:TemplateField HeaderText="Xem thử"><ItemTemplate><%#: (bool)Eval("MienPhiXemThu") ? "Có" : "Không" %></ItemTemplate></asp:TemplateField>
                <asp:TemplateField HeaderText="Video"><ItemTemplate><%#: TenVideo(Container.DataItem) %></ItemTemplate></asp:TemplateField>
                <asp:BoundField DataField="SoCauHoi" HeaderText="Câu hỏi" />
                <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-nowrap">
                    <ItemTemplate>
                        <asp:HyperLink runat="server" CssClass="btn btn-outline-secondary btn-sm" Text="Câu hỏi"
                            NavigateUrl='<%# "~/Admin/CauHoi.aspx?bai=" + Eval("MaBH") %>' />
                        <asp:LinkButton runat="server" CssClass="btn btn-outline-secondary btn-sm" CausesValidation="false" CommandName="ChonSua"
                            CommandArgument='<%# Eval("MaBH") %>' Text="Sửa" />
                        <asp:LinkButton runat="server" CssClass="btn btn-outline-danger btn-sm" CausesValidation="false" CommandName="Xoa"
                            CommandArgument='<%# Eval("MaBH") %>' Text="Xóa" OnClientClick="return hoiLai(this, 'Bạn chắc chắn muốn xóa?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <asp:Panel ID="pnlBaiHoc" runat="server" CssClass="khung-rong mt-4" DefaultButton="btnLuu">
        <h2 class="h5"><asp:Literal ID="litBieuMau" runat="server" Text="Thêm bài học" /></h2>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtTieuDe" CssClass="form-label">Tiêu đề</asp:Label>
                <asp:TextBox ID="txtTieuDe" runat="server" CssClass="form-control" MaxLength="200" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTieuDe" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="BaiHoc" ErrorMessage="Vui lòng nhập tiêu đề." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtThuTu" CssClass="form-label">Thứ tự</asp:Label>
                <asp:TextBox ID="txtThuTu" runat="server" CssClass="form-control" MaxLength="4" inputmode="numeric" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtThuTu" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="BaiHoc" ErrorMessage="Vui lòng nhập thứ tự." />
                <asp:RangeValidator runat="server" ControlToValidate="txtThuTu" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="BaiHoc" Type="Integer" MinimumValue="1" MaximumValue="9999" ErrorMessage="Thứ tự là số nguyên từ 1." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtThoiLuong" CssClass="form-label">Thời lượng (phút)</asp:Label>
                <asp:TextBox ID="txtThoiLuong" runat="server" CssClass="form-control" MaxLength="4" inputmode="numeric" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtThoiLuong" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="BaiHoc" ErrorMessage="Vui lòng nhập thời lượng." />
                <asp:RangeValidator runat="server" ControlToValidate="txtThoiLuong" CssClass="loi-nhap" Display="Dynamic"
                    ValidationGroup="BaiHoc" Type="Integer" MinimumValue="1" MaximumValue="9999" ErrorMessage="Thời lượng là số nguyên từ 1." />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="fuVideo" CssClass="form-label">Video MP4, tối đa 100 MB (không bắt buộc)</asp:Label>
                <asp:FileUpload ID="fuVideo" runat="server" CssClass="form-control" accept="video/mp4" />
                <div class="form-text"><asp:Literal ID="litVideoCu" runat="server" /></div>
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtLinkVideo" CssClass="form-label">Hoặc liên kết video ở trang khác (không kiểm tra được đã xem hay chưa)</asp:Label>
                <asp:TextBox ID="txtLinkVideo" runat="server" CssClass="form-control" MaxLength="300" placeholder="https://" />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtNoiDung" CssClass="form-label">Nội dung (không bắt buộc)</asp:Label>
                <asp:TextBox ID="txtNoiDung" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="6" ValidateRequestMode="Disabled" />
            </div>
            <div class="form-check mb-3">
                <input type="checkbox" id="chkXemThu" runat="server" class="form-check-input" />
                <asp:Label runat="server" AssociatedControlID="chkXemThu" CssClass="form-check-label">Cho phép xem thử miễn phí</asp:Label>
            </div>
            <asp:Button ID="btnLuu" runat="server" Text="Thêm" CssClass="btn btn-primary" ValidationGroup="BaiHoc" OnClick="btnLuu_Click" />
            <asp:Button ID="btnBoQua" runat="server" Text="Bỏ qua" CssClass="btn btn-outline-secondary" CausesValidation="false" Visible="false" OnClick="btnBoQua_Click" />
    </asp:Panel>
</asp:Content>

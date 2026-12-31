<%@ Page Title="Chi tiết khóa học" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChiTiet.aspx.cs" Inherits="KhoaHocTrucTuyen.ChiTiet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <asp:Panel ID="pnlKhongCo" runat="server" Visible="false">
        <h1 class="h3">Không tìm thấy khóa học</h1>
        <p>Khóa học không tồn tại hoặc đã đóng. <a runat="server" href="~/TimKiem.aspx">Tìm khóa học khác</a></p>
    </asp:Panel>

    <asp:Panel ID="pnlKhoaHoc" runat="server" CssClass="chi-tiet">
        <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false" role="status" />
        <div class="row g-4 g-xl-5">
            <div class="col-lg-8">
                <p class="text-secondary mb-1"><asp:Literal ID="litDanhMuc" runat="server" Mode="Encode" /></p>
                <h1><asp:Literal ID="litTenKH" runat="server" Mode="Encode" /></h1>
                <p class="text-secondary" data-lay="tomTat"><asp:Literal ID="litTomTat" runat="server" Mode="Encode" /></p>
                <p class="giu-xuong-dong" data-lay="moTa"><asp:Literal ID="litMoTa" runat="server" Mode="Encode" /></p>

                <h2 class="h5 mt-4">Danh sách bài học</h2>
                <asp:Repeater ID="rptBaiHoc" runat="server">
                    <HeaderTemplate><ol class="danh-sach-bai" data-lay="baiHoc"></HeaderTemplate>
                    <ItemTemplate>
                        <li>
                            <div class="d-flex justify-content-between gap-3">
                                <span><%#: Eval("TieuDe") %></span>
                                <span class="text-secondary text-nowrap"><%#: Eval("ThoiLuongPhut") %> phút</span>
                            </div>
                            <asp:PlaceHolder runat="server" Visible='<%# Eval("MienPhiXemThu") %>'>
                                <details class="mt-2">
                                    <summary>Xem thử miễn phí</summary>
                                    <p class="giu-xuong-dong mt-2 mb-2"><%#: Eval("NoiDung") %></p>
                                    <asp:PlaceHolder runat="server" Visible='<%# Eval("SoGiayVideo") != DBNull.Value %>'>
                                        <video class="khung-video" controls playsinline preload="none" src="<%# ResolveUrl("~/XemVideo.ashx?bai=" + Eval("MaBH")) %>"></video>
                                    </asp:PlaceHolder>
                                    <asp:HyperLink runat="server" Target="_blank" rel="noopener" Text="Mở video"
                                        NavigateUrl='<%# Eval("LinkVideo") %>' Visible='<%# Eval("SoGiayVideo") == DBNull.Value && Eval("LinkVideo").ToString() != "" %>' />
                                </details>
                            </asp:PlaceHolder>
                        </li>
                    </ItemTemplate>
                    <FooterTemplate></ol></FooterTemplate>
                </asp:Repeater>
                <asp:Label ID="lblChuaCoBai" runat="server" CssClass="text-secondary" Text="Khóa học chưa có bài học." />

                <h2 class="h5 mt-4">Đánh giá của học viên</h2>
                <asp:Panel ID="pnlDanhGia" runat="server" CssClass="khung-the p-3 mb-3" DefaultButton="btnDanhGia">
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="ddlSoSao" CssClass="form-label">Số sao</asp:Label>
                        <asp:DropDownList ID="ddlSoSao" runat="server" CssClass="form-select w-auto">
                            <asp:ListItem Value="" Text="Chọn số sao" />
                            <asp:ListItem Value="5" Text="5 sao, rất tốt" />
                            <asp:ListItem Value="4" Text="4 sao, tốt" />
                            <asp:ListItem Value="3" Text="3 sao, bình thường" />
                            <asp:ListItem Value="2" Text="2 sao, chưa tốt" />
                            <asp:ListItem Value="1" Text="1 sao, kém" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlSoSao" CssClass="loi-nhap" Display="Dynamic"
                            ValidationGroup="DanhGia" ErrorMessage="Vui lòng chọn số sao." />
                        <asp:RangeValidator runat="server" ControlToValidate="ddlSoSao" CssClass="loi-nhap" Display="Dynamic"
                            ValidationGroup="DanhGia" Type="Integer" MinimumValue="1" MaximumValue="5" ErrorMessage="Số sao phải từ 1 đến 5." />
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtNhanXet" CssClass="form-label">Nhận xét (không bắt buộc)</asp:Label>
                        <asp:TextBox ID="txtNhanXet" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" CssClass="form-control" ValidateRequestMode="Disabled" />
                    </div>
                    <asp:Button ID="btnDanhGia" runat="server" Text="Gửi đánh giá" CssClass="btn btn-primary" ValidationGroup="DanhGia" OnClick="btnDanhGia_Click" />
                </asp:Panel>
                <asp:Repeater ID="rptDanhGia" runat="server">
                    <ItemTemplate>
                        <div class="border-bottom py-3">
                            <p class="mb-1"><strong><%#: Eval("HoTen") %></strong>, <%#: Eval("SoSao") %>/5 sao
                                <span class="text-secondary small"><%#: Eval("NgayDanhGia", "{0:dd/MM/yyyy}") %></span></p>
                            <p class="giu-xuong-dong mb-0"><%#: Eval("NhanXet") %></p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblChuaDanhGia" runat="server" CssClass="text-secondary" Text="Chưa có đánh giá nào." />
            </div>

            <div class="col-lg-4 order-first order-lg-last">
                <div class="card dinh-tren">
                    <asp:Image ID="imgAnhBia" runat="server" CssClass="card-img-top anh-bia" AlternateText="" GenerateEmptyAlternateText="true" />
                    <div class="card-body">
                        <p class="h4" data-lay="hocPhi"><asp:Literal ID="litHocPhi" runat="server" Mode="Encode" /></p>
                        <p data-lay="giangVien">Giảng viên: <asp:Literal ID="litGiangVien" runat="server" Mode="Encode" /></p>
                        <asp:Button ID="btnDangKy" runat="server" Text="Đăng ký học" CssClass="btn btn-primary w-100"
                            CausesValidation="false" OnClick="btnDangKy_Click" />
                        <asp:HyperLink ID="lnkVaoHoc" runat="server" Text="Vào học" CssClass="btn btn-primary w-100" />
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

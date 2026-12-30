<%@ Page Title="Thống kê" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ThongKe.aspx.cs" Inherits="KhoaHocTrucTuyen.Admin.ThongKe" %>
<%@ Import Namespace="KhoaHocTrucTuyen.Common" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-1">Thống kê</h1>
    <p class="text-secondary mb-4">Không tính các lượt đăng ký đã hủy. Doanh thu là số dự kiến theo học phí lúc đăng ký.</p>

    <dl class="so-lieu khung-dam p-4 mb-4">
        <div><dt>doanh thu dự kiến</dt><dd><asp:Literal ID="litDoanhThu" runat="server" /></dd></div>
        <div><dt>lượt đăng ký</dt><dd><asp:Literal ID="litSoLuot" runat="server" /></dd></div>
        <div><dt>học viên</dt><dd><asp:Literal ID="litSoHocVien" runat="server" /></dd></div>
        <div><dt>khóa học</dt><dd><asp:Literal ID="litSoKhoaHoc" runat="server" /></dd></div>
    </dl>

    <section class="khung-the p-4 mb-4">
        <div class="d-flex flex-wrap align-items-center gap-2 mb-3">
            <h2 class="h5 mb-0">Lượt đăng ký cộng dồn trong tháng</h2>
            <asp:DropDownList ID="ddlThang" runat="server" CssClass="form-select form-select-sm w-auto" AutoPostBack="true"
                OnSelectedIndexChanged="ddlThang_SelectedIndexChanged" aria-label="Tháng" />
        </div>
        <asp:Panel ID="pnlDuong" runat="server" CssClass="bieu-do-duong">
            <div class="truc-doc" aria-hidden="true">
                <span><%= DinhTruc %></span><span><%= DinhTruc / 2 %></span><span>0</span>
            </div>
            <div class="vung-ve">
                <div class="khung-ve">
                    <svg viewBox="0 0 100 100" preserveAspectRatio="none" aria-hidden="true">
                        <path class="luoi" d="M0 0H100M0 50H100M0 100H100" />
                        <path class="vung" d="<%= DuongVe %>V100Z" />
                        <path class="duong" d="<%= DuongVe %>" />
                    </svg>
                    <asp:Repeater ID="rptDiem" runat="server">
                        <ItemTemplate><span class="diem" tabindex="0" role="img" aria-label="<%#: Eval("GhiChu") %>"
                            style="left: <%# Eval("X") %>%; top: <%# Eval("Y") %>%"><span><%#: Eval("GhiChu") %></span></span></ItemTemplate>
                    </asp:Repeater>
                </div>
                <div class="truc-ngang" aria-hidden="true"><span>Ngày 1</span><span>Ngày <%= SoNgay %></span></div>
            </div>
        </asp:Panel>
        <asp:Label ID="lblChuaCo" runat="server" Visible="false" CssClass="text-secondary" Text="Chưa có lượt đăng ký nào." />
    </section>

    <div class="row g-4 mb-4">
        <div class="col-lg-6">
            <section class="khung-the p-4 h-100">
                <h2 class="h5 mb-3">Doanh thu theo danh mục</h2>
                <asp:Repeater ID="rptDoanhThu" runat="server">
                    <ItemTemplate>
                        <div class="thanh-ngang"><span><%#: Eval("Ten") %></span>
                            <div><i style="width: <%# Eval("Rong") %>%"></i><strong><%#: Eval("Nhan") %></strong></div></div>
                    </ItemTemplate>
                </asp:Repeater>
            </section>
        </div>
        <div class="col-lg-6">
            <section class="khung-the p-4 h-100">
                <h2 class="h5 mb-2">Học viên qua được từng bài</h2>
                <asp:DropDownList ID="ddlKhoaHoc" runat="server" CssClass="form-select form-select-sm mb-3" AutoPostBack="true"
                    DataValueField="MaKH" DataTextField="TenKH" OnSelectedIndexChanged="ddlKhoaHoc_SelectedIndexChanged" aria-label="Khóa học" />
                <asp:Repeater ID="rptQuaBai" runat="server">
                    <ItemTemplate>
                        <div class="thanh-ngang"><span><%#: Eval("Ten") %></span>
                            <div><i style="width: <%# Eval("Rong") %>%"></i><strong><%#: Eval("Nhan") %></strong></div></div>
                    </ItemTemplate>
                </asp:Repeater>
            </section>
        </div>
    </div>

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

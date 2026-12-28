<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KhoaHocTrucTuyen._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h1 class="h3 mb-1">Khóa học đang mở</h1>
    <p class="text-secondary mb-4"><asp:Literal ID="litSoKhoaHoc" runat="server" /></p>

    <div class="row row-cols-1 row-cols-sm-2 row-cols-lg-3 g-4">
        <asp:Repeater ID="rptKhoaHoc" runat="server">
            <ItemTemplate>
                <div class="col">
                    <article class="card h-100">
                        <img class="card-img-top anh-bia" alt="" src="<%#: DuongDanAnh(Eval("AnhBia")) %>" />
                        <div class="card-body d-flex flex-column">
                            <p class="small text-secondary mb-1"><%#: Eval("TenDM") %> · <%#: Eval("TrinhDo") %></p>
                            <h2 class="h6 card-title"><%#: Eval("TenKH") %></h2>
                            <p class="card-text small"><%#: Eval("MoTaNgan") %></p>
                            <p class="small text-secondary mt-auto mb-0">
                                Giảng viên: <%#: Eval("GiangVien") %><br />
                                <%#: Eval("ThoiLuongGio", "{0:0.#}") %> giờ · <%#: Eval("SoHocVien") %> học viên · <%#: DanhGia(Eval("DiemTrungBinh")) %>
                            </p>
                        </div>
                        <div class="card-footer bg-white fw-semibold"><%#: HocPhi(Eval("HocPhi")) %></div>
                    </article>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>

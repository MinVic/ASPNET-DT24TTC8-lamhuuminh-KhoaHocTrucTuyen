<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DanhSachKhoaHoc.ascx.cs" Inherits="KhoaHocTrucTuyen.Controls.DanhSachKhoaHoc" %>
<%@ Import Namespace="KhoaHocTrucTuyen.Common" %>

<div class="row row-cols-1 row-cols-sm-2 row-cols-lg-4 g-4">
    <asp:Repeater ID="rptKhoaHoc" runat="server">
        <ItemTemplate>
            <div class="col">
                <article class="card h-100 the-noi">
                    <img class="card-img-top anh-bia" alt="" src="<%#: DinhDang.AnhBia(Eval("AnhBia")) %>" />
                    <div class="card-body d-flex flex-column">
                        <p class="small text-secondary mb-1"><%#: Eval("TenDM") %> · <%#: Eval("TrinhDo") %></p>
                        <h2 class="h6 card-title">
                            <a class="stretched-link text-decoration-none" href="<%#: ResolveUrl("~/ChiTiet.aspx?id=" + Eval("MaKH")) %>"><%#: Eval("TenKH") %></a>
                        </h2>
                        <p class="card-text small"><%#: Eval("MoTaNgan") %></p>
                        <p class="small text-secondary mt-auto mb-0">
                            Giảng viên: <%#: Eval("GiangVien") %><br />
                            <%#: Eval("ThoiLuongGio", "{0:0.#}") %> giờ · <%#: Eval("SoHocVien") %> học viên · <%#: DinhDang.Diem(Eval("DiemTrungBinh")) %>
                        </p>
                    </div>
                    <div class="card-footer bg-transparent fw-semibold"><%#: DinhDang.HocPhi(Eval("HocPhi")) %></div>
                </article>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>

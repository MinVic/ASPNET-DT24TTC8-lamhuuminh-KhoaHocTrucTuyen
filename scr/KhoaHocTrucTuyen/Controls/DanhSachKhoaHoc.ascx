<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DanhSachKhoaHoc.ascx.cs" Inherits="KhoaHocTrucTuyen.Controls.DanhSachKhoaHoc" %>
<%@ Import Namespace="KhoaHocTrucTuyen.Common" %>

<div class="row row-cols-1 row-cols-sm-2 row-cols-lg-4 g-4 g-xl-5">
    <asp:Repeater ID="rptKhoaHoc" runat="server">
        <ItemTemplate>
            <div class="col">
                <article class="the-dao">
                    <div class="khung-bia"><img class="anh-bia" alt="" src="<%#: DinhDang.AnhBia(Eval("AnhBia")) %>" /></div>
                    <div class="d-flex flex-column flex-grow-1">
                        <p class="text-secondary mb-1"><%#: Eval("TenDM") %>, <%#: Eval("TrinhDo").ToString().ToLower() %></p>
                        <h2 class="h5">
                            <a class="stretched-link text-decoration-none" href="<%#: ResolveUrl("~/ChiTiet.aspx?id=" + Eval("MaKH")) %>"><%#: Eval("TenKH") %></a>
                        </h2>
                        <p class="mb-2"><%#: Eval("MoTaNgan") %></p>
                        <p class="text-secondary mt-auto mb-1">
                            Giảng viên: <%#: Eval("GiangVien") %><br />
                            <%#: Eval("ThoiLuongGio", "{0:0.#}") %> giờ, <%#: Eval("SoHocVien") %> học viên<br />
                            <%#: DinhDang.Diem(Eval("DiemTrungBinh")) %>
                        </p>
                    </div>
                    <strong class="fs-5"><%#: DinhDang.HocPhi(Eval("HocPhi")) %></strong>
                </article>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>

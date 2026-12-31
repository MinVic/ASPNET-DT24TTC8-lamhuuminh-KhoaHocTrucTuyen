<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DanhSachKhoaHoc.ascx.cs" Inherits="KhoaHocTrucTuyen.Controls.DanhSachKhoaHoc" %>
<%@ Import Namespace="KhoaHocTrucTuyen.Common" %>

<div class="<%= DangTruot ? "day-truot" : "luoi-khoa" %>">
    <asp:Repeater ID="rptKhoaHoc" runat="server">
        <ItemTemplate>
            <article class="the-khoa" data-mon="<%# Eval("MaDM") %>">
                <img class="anh-bia" alt="" draggable="false" src="<%#: DinhDang.AnhBia(Eval("AnhBia")) %>" />
                <div class="noi-dung">
                    <p class="text-secondary"><%#: Eval("TenDM") %>, <%#: Eval("TrinhDo").ToString().ToLower() %></p>
                    <h3 class="h5"><a class="stretched-link" draggable="false" href="<%#: ResolveUrl("~/ChiTiet.aspx?id=" + Eval("MaKH")) %>"><%#: Eval("TenKH") %></a></h3>
                    <p><%#: Eval("MoTaNgan") %></p>
                    <p class="text-secondary"><%#: Eval("GiangVien") %>, <%#: Eval("ThoiLuongGio", "{0:0.#}") %> giờ, <%#: Eval("SoHocVien") %> học viên</p>
                    <p class="gia"><strong><%#: DinhDang.HocPhi(Eval("HocPhi")) %></strong><span class="text-secondary"><%#: DinhDang.Diem(Eval("DiemTrungBinh")) %></span></p>
                </div>
            </article>
        </ItemTemplate>
    </asp:Repeater>
</div>

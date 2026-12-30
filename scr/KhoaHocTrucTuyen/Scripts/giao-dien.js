// Chế độ sáng, tối. Chạy ngay ở đầu trang để trang không nháy trắng trước khi đổi màu.
(function () {
    var KHOA = 'cheDo';
    var goc = document.documentElement;

    function doc() {
        try { return localStorage.getItem(KHOA); } catch (e) { return null; }
    }

    function dat(cheDo) {
        goc.setAttribute('data-bs-theme', cheDo);
        var nut = document.getElementById('nutCheDo');
        if (nut) {
            nut.textContent = cheDo === 'dark' ? 'Chế độ sáng' : 'Chế độ tối';
        }
    }

    dat(doc() === 'dark' ? 'dark' : 'light');
    document.addEventListener('DOMContentLoaded', function () {
        dat(goc.getAttribute('data-bs-theme'));
        document.getElementById('nutCheDo').addEventListener('click', function () {
            var moi = goc.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
            dat(moi);
            try { localStorage.setItem(KHOA, moi); } catch (e) { /* trình duyệt chặn lưu thì chỉ đổi trên trang này */ }
        });
    });
})();

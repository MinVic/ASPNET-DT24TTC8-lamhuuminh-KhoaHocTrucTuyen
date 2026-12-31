// Chế độ sáng, tối và bật, tắt chuyển động. Chạy ngay ở đầu trang để trang không nháy trắng trước khi đổi màu.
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

    // Chuyển động: mặc định bật. Lựa chọn tắt được nhớ trên trình duyệt này.
    function datChuyenDong(tat) {
        goc.classList.toggle('dung-yen', tat);
        var nut = document.getElementById('nutChuyenDong');
        if (nut) {
            nut.textContent = tat ? 'Bật chuyển động' : 'Tắt chuyển động';
        }
    }

    try { datChuyenDong(localStorage.getItem('dungYen') === '1'); } catch (e) { /* giữ mặc định */ }

    // Gửi biểu mẫu về chính trang đang mở thì không phải chuyển trang, nên bỏ hiệu ứng trượt.
    window.addEventListener('pageswap', function (e) {
        var toi = e.activation && e.activation.entry && e.activation.entry.url;
        if (e.viewTransition && (goc.classList.contains('dung-yen') || (toi && toi.split('#')[0] === location.href.split('#')[0]))) {
            e.viewTransition.skipTransition();
        }
    });

    document.addEventListener('DOMContentLoaded', function () {
        dat(goc.getAttribute('data-bs-theme'));
        // Thực đơn quản trị: đánh dấu trang đang mở.
        document.querySelectorAll('.list-group a').forEach(function (a) {
            if (a.pathname.toLowerCase() === location.pathname.toLowerCase()) {
                a.classList.add('active');
                a.setAttribute('aria-current', 'page');
            }
        });
        var nutChuyenDong = document.getElementById('nutChuyenDong');
        if (nutChuyenDong) {
            datChuyenDong(goc.classList.contains('dung-yen'));
            nutChuyenDong.addEventListener('click', function () {
                var tat = !goc.classList.contains('dung-yen');
                datChuyenDong(tat);
                try { localStorage.setItem('dungYen', tat ? '1' : '0'); } catch (e) { /* chỉ đổi trên trang này */ }
            });
        }
        document.getElementById('nutCheDo').addEventListener('click', function () {
            var moi = goc.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
            dat(moi);
            try { localStorage.setItem(KHOA, moi); } catch (e) { /* trình duyệt chặn lưu thì chỉ đổi trên trang này */ }
        });
    });
})();

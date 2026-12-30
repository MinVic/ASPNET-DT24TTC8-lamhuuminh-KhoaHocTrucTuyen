// Trang chủ: màn "Introducing" (một lần mỗi phiên, bỏ qua được) và chuyến bay qua các đảo khi cuộn trang.
// Cảnh được dựng 3D sẵn thành 151 khung hình; cuộn tới đâu thì vẽ khung hình tới đó.
// Khi tắt chuyển động chỉ còn một cảnh tĩnh, danh sách khóa học nằm ngay bên dưới.
(function () {
    var goc = document.documentElement;
    var bay = document.getElementById('bay');
    var nen = bay.querySelector('.bay-nen');
    var tam = bay.querySelector('canvas');
    var but = tam.getContext('2d');
    var lop = [].slice.call(bay.querySelectorAll('[data-diem]'));
    var tuyen = bay.querySelector('.bay-tuyen i');
    var SO_DIEM = 5, KHUNG_MOI_CHANG = 30, SO_KHUNG = SO_DIEM * KHUNG_MOI_CHANG + 1;
    var giam = matchMedia('(prefers-reduced-motion: reduce)');
    var khung = [], daTai = false, hienTai = 0, veLuc = -1, dangChay = false;

    function it() { return giam.matches || goc.classList.contains('dung-yen'); }
    function toi() { return goc.getAttribute('data-bs-theme') === 'dark'; }

    // Ảnh nét cho từng điểm dừng, có bản ban ngày và ban đêm.
    var anh = [];
    for (var d = 0; d <= SO_DIEM; d++) {
        ['ngay', 'dem'].forEach(function (buoi) {
            var a = new Image();
            a.className = 'canh-' + buoi;
            a.alt = '';
            a.dataset.src = bay.dataset.canh + buoi + '-' + d + '.webp';
            nen.appendChild(a);
            anh.push({ diem: this.d, dem: buoi === 'dem', the: a });
        }, { d: d });
    }

    function taiAnh(diem) {
        anh.forEach(function (a) {
            if (a.dem === toi() && Math.abs(a.diem - diem) <= 1 && !a.the.src) {
                a.the.src = a.the.dataset.src;
            }
        });
    }

    // Tải khung thưa trước rồi dày dần, để cuộn sớm vẫn có hình.
    function taiKhung() {
        if (daTai) { return; }
        daTai = true;
        var thuTu = [], co = {};
        [10, 5, 2, 1].forEach(function (buoc) {
            for (var i = 0; i < SO_KHUNG; i += buoc) {
                if (!co[i]) { co[i] = 1; thuTu.push(i); }
            }
        });
        var dem = 0;
        function tiep() {
            if (dem >= thuTu.length) { return; }
            var i = thuTu[dem++], a = new Image();
            a.onload = function () { khung[i] = a; veLuc = -1; goiVe(); tiep(); };
            a.onerror = tiep;
            a.src = bay.dataset.khung + ('00' + i).slice(-3) + '.webp';
        }
        for (var k = 0; k < 6; k++) { tiep(); }
    }

    function ganNhat(i) {
        for (var k = 0; k < SO_KHUNG; k++) {
            if (khung[i - k]) { return khung[i - k]; }
            if (khung[i + k]) { return khung[i + k]; }
        }
        return null;
    }

    // Vị trí cuộn đổi thành vị trí trên đường bay: dừng một lúc ở mỗi đảo rồi mới bay tiếp.
    function viTri() {
        var dai = bay.offsetHeight - bay.firstElementChild.offsetHeight;
        if (it() || dai <= 0) { return 0; }
        var p = Math.min(1, Math.max(0, -bay.getBoundingClientRect().top / dai)) * SO_DIEM;
        var i = Math.min(SO_DIEM - 1, Math.floor(p));
        var u = Math.min(1, Math.max(0, (p - i - .22) / .56));
        return i + u * u * (3 - 2 * u);
    }

    function ve() {
        dangChay = false;
        var dich = viTri();
        hienTai = it() ? dich : hienTai + (dich - hienTai) * .16;
        if (Math.abs(dich - hienTai) < .0015) { hienTai = dich; }
        var gan = Math.round(hienTai), lech = Math.abs(hienTai - gan);
        taiAnh(gan);
        bay.firstElementChild.dataset.gan = gan;
        anh.forEach(function (a) {
            a.the.classList.toggle('hien', a.dem === toi() && a.diem === gan && (toi() || lech < .006));
        });
        lop.forEach(function (l) {
            var bat = +l.dataset.diem === gan && lech < .2;
            l.classList.toggle('hien', bat);
            l.inert = !bat;
        });
        bay.classList.toggle('da-di', hienTai > .1);
        tuyen.style.transform = 'scaleX(' + hienTai / SO_DIEM + ')';
        var i = Math.round(hienTai * KHUNG_MOI_CHANG), hinh = !toi() && !it() && ganNhat(i);
        if (hinh && veLuc !== i) {
            veLuc = khung[i] ? i : -1;
            but.drawImage(hinh, 0, 0, tam.width, tam.height);
            tam.classList.add('hien');
        }
        if (hienTai !== dich) { goiVe(); }
    }

    function goiVe() {
        if (!dangChay) { dangChay = true; requestAnimationFrame(ve); }
    }

    tam.width = 1280;
    tam.height = 720;
    addEventListener('scroll', goiVe, { passive: true });
    addEventListener('resize', goiVe);
    new MutationObserver(function () {
        if (toi() || it()) { tam.classList.remove('hien'); veLuc = -1; } else { taiKhung(); }
        goiVe();
    }).observe(goc, { attributes: true, attributeFilter: ['data-bs-theme', 'class'] });
    // Có bàn phím hoặc trình đọc màn hình đi tới một điểm đang ẩn thì vẫn dùng danh sách bên dưới.
    ve();
    if (!it() && !toi()) {
        if (document.readyState === 'complete') { taiKhung(); } else { addEventListener('load', taiKhung); }
    }

    /* Màn mở đầu: biển đêm, chữ Introducing, rồi trời sáng dần. */
    var KHOA = 'daXemMoDau';
    var man = document.getElementById('moDau');
    var hen;

    function dong() {
        clearTimeout(hen);
        document.removeEventListener('keydown', phim);
        goc.classList.remove('dang-mo-dau');
        man.hidden = true;
    }
    function phim(e) { if (e.key === 'Escape') { dong(); } }

    var daXem = true;
    try { daXem = sessionStorage.getItem(KHOA) === '1'; sessionStorage.setItem(KHOA, '1'); } catch (e) { /* không lưu được thì bỏ qua màn mở đầu */ }
    if (daXem || it() || scrollY > 0 || location.hash) { return; }

    var dem = new Image();
    goc.classList.add('dang-mo-dau');
    man.hidden = false;
    document.getElementById('nutBoQua').addEventListener('click', dong);
    document.addEventListener('keydown', phim);
    dem.alt = '';
    dem.src = bay.dataset.canh + 'dem-0.webp';
    man.insertBefore(dem, man.firstChild);
    var batDau = function () {
        man.classList.add('chay');
        // Bỏ lớp che sớm một chút để tiêu đề hiện ra đúng lúc trời vừa sáng.
        hen = setTimeout(function () { goc.classList.remove('dang-mo-dau'); hen = setTimeout(dong, 1500); }, 2900);
    };
    dem.decode ? dem.decode().then(batDau, dong) : batDau();
})();

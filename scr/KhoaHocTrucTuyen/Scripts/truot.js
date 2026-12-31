// Các chi tiết trượt, kéo và pop-up dùng chung cho mọi trang.
// Trình duyệt tắt JavaScript thì mọi liên kết vẫn mở trang riêng như thường.
(function () {
    'use strict';
    const goc = document.documentElement;
    const than = document.body;
    const EM = 'cubic-bezier(.22, 1, .36, 1)';
    const rong = matchMedia('(min-width: 992px)');
    const dienThoai = matchMedia('(max-width: 767.98px)');
    const itDong = matchMedia('(prefers-reduced-motion: reduce)');
    const tim = (chon, trong) => (trong || document).querySelector(chon);
    const timHet = (chon, trong) => Array.from((trong || document).querySelectorAll(chon));
    const dungYen = () => goc.classList.contains('dung-yen') || itDong.matches;

    function dong(o, khung, tuyChon) {
        return o.animate(khung, Object.assign({ duration: dungYen() ? 1 : 450, easing: EM }, dungYen() ? {} : tuyChon));
    }

    // ---------- Ô trượt nằm dưới mục đang chọn ----------
    function datCon(thanh, muc) {
        const con = tim('.con-truot', thanh);
        con.style.width = muc.offsetWidth + 'px';
        con.style.height = muc.offsetHeight + 'px';
        con.style.transform = 'translate(' + muc.offsetLeft + 'px,' + muc.offsetTop + 'px)';
        timHet('a, button', thanh).forEach(m => m.classList.toggle('sang', m === muc));
        thanh.classList.add('san-sang');
    }

    // ---------- Thực đơn ----------
    const thucDon = document.getElementById('thucDon');
    const bang = document.getElementById('bang');
    let dongBang = function () { };
    if (thucDon) {
        const muc = timHet('a', thucDon);
        const dangO = tim('.chon', thucDon) || muc[0];
        const ray = tim('.ray', bang);
        const o = Array.from(ray.children);
        let dangMo = null, hen = 0, keo = null, boBam = false;

        // Vừa chuyển trang thì ô vàng chạy từ mục cũ sang mục mới.
        const cu = +sessionStorage.getItem('mucCu');
        if (muc[cu] && muc[cu] !== dangO && !dungYen()) {
            datCon(thucDon, muc[cu]);
            thucDon.offsetWidth;
        }
        requestAnimationFrame(() => datCon(thucDon, dangO));
        sessionStorage.setItem('mucCu', muc.indexOf(dangO));

        const moBang = function (m) {
            clearTimeout(hen);
            const i = o.findIndex(x => x.id === m.dataset.bang);
            if (i < 0) { dongBang(); datCon(thucDon, m); return; }
            if (!dangMo) { ray.style.transition = 'none'; }
            ray.style.transform = 'translateX(' + -i * 100 + '%)';
            bang.style.height = o[i].offsetHeight + 'px';
            ray.offsetWidth;
            ray.style.transition = '';
            o.forEach((x, j) => { x.inert = j !== i; });
            bang.classList.add('mo');
            dangMo = m;
            datCon(thucDon, m);
        };
        dongBang = function () {
            clearTimeout(hen);
            bang.classList.remove('mo');
            dangMo = null;
            datCon(thucDon, dangO);
        };
        const roi = () => { clearTimeout(hen); hen = setTimeout(dongBang, 260); };

        muc.forEach(m => {
            m.draggable = false;
            m.addEventListener('pointerenter', e => { if (e.pointerType === 'mouse' && !keo) { moBang(m); } });
            m.addEventListener('keydown', e => {
                if (e.key === 'ArrowDown' && m.dataset.bang) {
                    e.preventDefault();
                    moBang(m);
                    const dau = tim('#' + m.dataset.bang + ' a');
                    if (dau) { dau.focus(); }
                }
            });
            m.addEventListener('click', e => {
                if (boBam) { e.preventDefault(); return; }
                // Màn hình chạm không rê được, nên chạm lần đầu thì mở bảng.
                if (e.pointerType && e.pointerType !== 'mouse' && m.dataset.bang) {
                    e.preventDefault();
                    if (dangMo === m) { dongBang(); } else { moBang(m); }
                }
            });
        });
        thucDon.addEventListener('pointerleave', e => { if (e.pointerType === 'mouse' && !keo) { roi(); } });
        bang.addEventListener('pointerenter', () => clearTimeout(hen));
        bang.addEventListener('pointerleave', e => { if (e.pointerType === 'mouse') { roi(); } });

        // Giữ và kéo ngang: ô vàng đi theo tay, bảng trượt theo mục gần nhất.
        thucDon.addEventListener('pointerdown', e => { if (!e.button) { keo = { x: e.clientX, di: false, muc: null }; } });
        addEventListener('pointermove', e => {
            if (!keo) { return; }
            if (!keo.di) {
                if (Math.abs(e.clientX - keo.x) < 8) { return; }
                keo.di = true;
                thucDon.setPointerCapture(e.pointerId);
                thucDon.classList.add('dang-keo');
            }
            const x = e.clientX - thucDon.getBoundingClientRect().left;
            const giua = m => Math.abs(m.offsetLeft + m.offsetWidth / 2 - x);
            const gan = muc.reduce((a, b) => giua(b) < giua(a) ? b : a);
            if (gan !== keo.muc) { keo.muc = gan; moBang(gan); }
            const le = muc[0].offsetLeft;
            const viTri = Math.max(le, Math.min(thucDon.clientWidth - gan.offsetWidth - le, x - gan.offsetWidth / 2));
            tim('.con-truot', thucDon).style.transform = 'translate(' + viTri + 'px,' + gan.offsetTop + 'px)';
        });
        const tha = function () {
            const k = keo;
            keo = null;
            if (!k || !k.di) { return; }
            thucDon.classList.remove('dang-keo');
            boBam = true;
            setTimeout(() => { boBam = false; }, 60);
            datCon(thucDon, k.muc);
            if (!k.muc.dataset.bang && k.muc !== dangO) { location.href = k.muc.href; }
        };
        addEventListener('pointerup', tha);
        addEventListener('pointercancel', tha);
        document.addEventListener('click', e => { if (dangMo && !e.target.closest('.bang, .thuc-don')) { dongBang(); } });
        document.addEventListener('keydown', e => { if (e.key === 'Escape' && dangMo) { dangMo.focus(); dongBang(); } });
        addEventListener('resize', () => datCon(thucDon, dangMo || dangO));
        document.fonts.ready.then(() => datCon(thucDon, dangMo || dangO));
    }

    // ---------- Dãy kéo ngang, có trớn ----------
    let vuaKeo = false;
    function choKeo(day) {
        let k = null, chay = 0;
        day.addEventListener('pointerdown', e => {
            if (e.pointerType !== 'mouse' || e.button) { return; }
            cancelAnimationFrame(chay);
            k = { x: e.clientX, tu: day.scrollLeft, v: 0, cuoi: e.clientX };
        });
        addEventListener('pointermove', e => {
            if (!k) { return; }
            if (Math.abs(e.clientX - k.x) > 6) { day.classList.add('dang-keo'); vuaKeo = true; }
            k.v = k.v * .6 + (e.clientX - k.cuoi) * .4;
            k.cuoi = e.clientX;
            day.scrollLeft = k.tu - (e.clientX - k.x);
        });
        addEventListener('pointerup', () => {
            if (!k) { return; }
            let v = dungYen() ? 0 : k.v;
            k = null;
            setTimeout(() => { vuaKeo = false; }, 60);
            (function troi() {
                v *= .94;
                day.scrollLeft -= v;
                if (Math.abs(v) > .6) { chay = requestAnimationFrame(troi); } else { day.classList.remove('dang-keo'); }
            })();
        });
        day.addEventListener('click', e => { if (vuaKeo) { e.preventDefault(); e.stopPropagation(); } }, true);
    }
    timHet('.day-truot, .day-bai').forEach(choKeo);

    const dayTruot = tim('.day-truot');
    const locMon = document.getElementById('locMon');
    if (dayTruot && locMon) {
        const the = timHet('.the-khoa', dayTruot);
        const nut = timHet('[data-lat]');
        const xetNut = function () {
            nut[0].disabled = dayTruot.scrollLeft < 4;
            nut[1].disabled = dayTruot.scrollLeft > dayTruot.scrollWidth - dayTruot.clientWidth - 4;
        };
        nut.forEach(n => n.addEventListener('click', () => {
            const mot = the.find(t => !t.hidden);
            dayTruot.scrollBy({ left: n.dataset.lat * (mot.offsetWidth + 20), behavior: dungYen() ? 'auto' : 'smooth' });
        }));
        dayTruot.addEventListener('scroll', xetNut, { passive: true });
        addEventListener('resize', () => { xetNut(); datCon(locMon, tim('.sang', locMon)); });
        datCon(locMon, tim('.chon', locMon));
        document.fonts.ready.then(() => datCon(locMon, tim('.sang', locMon)));
        xetNut();

        // Lọc tại chỗ: thẻ cùng môn trượt vào, không phải tải lại trang.
        timHet('a', locMon).forEach(a => a.addEventListener('click', e => {
            if (e.ctrlKey || e.metaKey || e.shiftKey) { return; }
            e.preventDefault();
            datCon(locMon, a);
            a.scrollIntoView({ inline: 'center', block: 'nearest', behavior: dungYen() ? 'auto' : 'smooth' });
            let i = 0;
            the.forEach(t => {
                t.style.display = !a.dataset.mon || t.dataset.mon === a.dataset.mon ? '' : 'none';
                if (!t.style.display) {
                    dong(t, [{ opacity: 0, transform: 'translateX(4rem)' }, { opacity: 1, transform: 'none' }], { delay: i++ * 50, fill: 'backwards' });
                }
            });
            dayTruot.scrollLeft = 0;
            xetNut();
        }));
    }

    const dayBai = document.getElementById('dayBai');
    const baiDangXem = dayBai && tim('.dang-xem', dayBai);
    if (baiDangXem) {
        const li = baiDangXem.parentNode;
        dayBai.scrollLeft = li.offsetLeft - dayBai.offsetLeft - (dayBai.clientWidth - li.offsetWidth) / 2;
    }

    // ---------- Pop-up ----------
    let pop = null, goiTu = null, dangDong = false, sauKhiDong = null;

    // Khung hình của pop-up lúc còn thu nhỏ đúng bằng chỗ vừa bấm.
    function khungThuNho(p) {
        const d = p.getBoundingClientRect();
        const g = goiTu && goiTu.isConnected ? goiTu.getBoundingClientRect() : null;
        if (!g || !g.width) { return { transform: 'translateY(2rem) scale(.94)', opacity: 0 }; }
        return {
            transform: 'translate(' + (g.x + g.width / 2 - d.x - d.width / 2) + 'px,' + (g.y + g.height / 2 - d.y - d.height / 2)
                + 'px) scale(' + g.width / d.width + ',' + g.height / d.height + ')',
            opacity: 0
        };
    }

    function moPop(html, tuyChon) {
        if (pop) { pop.remove(); }
        dongBang();
        const p = document.createElement('dialog');
        p.className = 'pop' + (tuyChon.nho ? ' nho' : '');
        p.setAttribute('aria-label', tuyChon.ten);
        p.innerHTML = '<button type="button" class="nut-tron nut-dong" aria-label="Đóng"><svg class="bieu-tuong" viewBox="0 0 24 24" aria-hidden="true">'
            + '<path d="m6 6 12 12M18 6 6 18"/></svg></button><div class="pop-keo"></div>' + html;
        than.appendChild(p);
        pop = p;
        goiTu = tuyChon.tu || null;
        p.showModal();
        goc.style.overflow = 'hidden';
        requestAnimationFrame(() => p.classList.add('hien'));
        if (dienThoai.matches) {
            dong(p, [{ transform: 'translateY(100%)' }, { transform: 'none' }], { duration: 520 });
        } else {
            const nho = khungThuNho(p);
            dong(p, [nho, { opacity: 1, offset: .35 }, { transform: 'none', opacity: 1 }], { duration: 560 });
        }
        noiDungTruotLen(p);

        p.addEventListener('cancel', e => { e.preventDefault(); dongPop(); });
        p.addEventListener('pointerdown', e => { p.bamNen = e.target === p; });
        p.addEventListener('click', e => { if (e.target === p && p.bamNen) { dongPop(); } });
        tim('.nut-dong', p).addEventListener('click', () => dongPop());
        choVuotXuong(p);
        return p;
    }

    function noiDungTruotLen(p) {
        timHet('.pop-than > :not(.khung-bieu-mau), .khung-bieu-mau > *, .pop-chot > *', p).slice(0, 10).forEach((x, i) =>
            dong(x, [{ opacity: 0, transform: 'translateY(1.6rem)' }, { opacity: 1, transform: 'none' }],
                { duration: 500, delay: 110 + i * 45, fill: 'backwards' }));
    }

    function dongPop(tuDo) {
        if (!pop || dangDong) { return; }
        dangDong = true;
        const p = pop;
        p.classList.remove('hien');
        const cuoi = dienThoai.matches ? { transform: 'translateY(100%)' } : khungThuNho(p);
        const dau = dienThoai.matches ? { transform: 'translateY(' + (tuDo || 0) + 'px)' } : { transform: 'none', opacity: 1 };
        dong(p, [dau, cuoi], { duration: 320, easing: 'cubic-bezier(.4, 0, .2, 1)', fill: 'forwards' }).onfinish = function () {
            p.close();
            p.remove();
            pop = null;
            dangDong = false;
            goc.style.overflow = '';
            if (goiTu && goiTu.isConnected) { (goiTu.matches('a, button') ? goiTu : tim('a', goiTu) || goiTu).focus({ preventScroll: true }); }
            const lam = sauKhiDong;
            sauKhiDong = null;
            if (lam) { lam(); }
        };
    }

    function choVuotXuong(p) {
        const tay = tim('.pop-keo', p);
        let y = null, d = 0;
        tay.addEventListener('pointerdown', e => { y = e.clientY; d = 0; tay.setPointerCapture(e.pointerId); });
        tay.addEventListener('pointermove', e => {
            if (y === null) { return; }
            d = Math.max(0, e.clientY - y);
            p.style.transform = 'translateY(' + d + 'px)';
        });
        const tha = function () {
            if (y === null) { return; }
            y = null;
            p.style.transform = '';
            if (d > 110) { dongPop(d); } else { dong(p, [{ transform: 'translateY(' + d + 'px)' }, { transform: 'none' }]); }
        };
        tay.addEventListener('pointerup', tha);
        tay.addEventListener('pointercancel', tha);
    }

    // Đổi nội dung thì pop-up co giãn mượt theo chiều cao mới.
    function doiNoiDung(p, lam) {
        const cu = p.offsetHeight;
        lam();
        const moi = p.offsetHeight;
        if (cu !== moi) { dong(p, [{ height: cu + 'px' }, { height: moi + 'px' }], { duration: 380 }); }
    }

    function baoNoi(chu) {
        const b = document.createElement('div');
        b.className = 'thong-bao-noi';
        b.setAttribute('role', 'status');
        b.textContent = chu;
        (pop || than).appendChild(b);
        dong(b, [{ opacity: 0, transform: 'translateY(2rem)' }, { opacity: 1, transform: 'none' }]);
        setTimeout(() => { dong(b, [{ opacity: 1 }, { opacity: 0 }], { fill: 'forwards' }).onfinish = () => b.remove(); }, 3200);
    }

    // Lấy một trang của web về để dùng phần nội dung của nó trong pop-up.
    async function layTrang(diaChi, tuyChon) {
        const tl = await fetch(diaChi, Object.assign({ credentials: 'same-origin' }, tuyChon));
        if (!tl.ok) { throw new Error(tl.status); }
        return { url: tl.url, trang: new DOMParser().parseFromString(await tl.text(), 'text/html') };
    }

    // Gửi biểu mẫu của trang đã lấy về, như khi bấm nút ngay trên trang đó.
    function guiNut(kq, nut, oNhap) {
        const gui = new URLSearchParams();
        timHet('input[type=hidden]', kq.trang).forEach(x => gui.set(x.name, x.value));
        (oNhap || []).forEach(x => gui.set(x.name, x.value));
        gui.set(nut.name, nut.value);
        return layTrang(kq.url, { method: 'POST', body: gui });
    }

    // ---------- Pop-up xem khóa học ----------
    const daLay = {};
    const laySan = url => daLay[url] || (daLay[url] = layTrang(url).catch(loi => { delete daLay[url]; throw loi; }));

    timHet('.the-khoa').forEach(the => {
        const lk = tim('a.stretched-link', the);
        the.addEventListener('pointerenter', () => { laySan(lk.href).catch(() => { }); }, { once: true });
        lk.addEventListener('click', e => {
            if (e.ctrlKey || e.metaKey || e.shiftKey) { return; }
            e.preventDefault();
            moKhoa(the, lk);
        });
    });

    async function moKhoa(the, lk) {
        const p = moPop('<img class="pop-bia" alt=""><div class="pop-than"><h2></h2><div class="pop-ruot"><p class="vach-cho"></p><p class="vach-cho"></p><p class="vach-cho"></p></div></div>'
            + '<div class="pop-chot"><strong></strong><div><a class="xem-trang">Trang khóa học</a></div></div>', { ten: lk.textContent, tu: the });
        tim('.pop-bia', p).src = tim('img', the).src;
        tim('h2', p).textContent = lk.textContent;
        tim('.pop-chot strong', p).textContent = tim('.gia strong', the).textContent;
        tim('.xem-trang', p).href = lk.href;
        let kq;
        try {
            kq = await laySan(lk.href);
        } catch (loi) {
            location.href = lk.href;
            return;
        }
        if (pop !== p) { return; }
        const lay = ten => {
            const x = tim('[data-lay=' + ten + ']', kq.trang);
            return x ? document.importNode(x, true) : '';
        };
        doiNoiDung(p, () => {
            const ruot = tim('.pop-ruot', p);
            const tieuDe = document.createElement('h3');
            tieuDe.className = 'h5 mt-4';
            tieuDe.textContent = 'Danh sách bài học';
            const bai = lay('baiHoc');
            ruot.replaceChildren(lay('tomTat'), lay('moTa'), lay('giangVien'), bai ? tieuDe : '', bai);
        });
        nutHoc(p, kq, lk);
    }

    // Nút chính: khách thì đăng nhập, học viên thì đăng ký ngay trong pop-up, đã đăng ký thì vào học.
    function nutHoc(p, kq, lk, vuaXong) {
        const cho = tim('.pop-chot > div', p);
        const cu = tim('.btn', cho);
        const vao = tim('a[id$=lnkVaoHoc]', kq.trang);
        const dangKy = tim('input[id$=btnDangKy]', kq.trang);
        let nut;
        if (vao) {
            nut = document.createElement('a');
            nut.href = vao.getAttribute('href');
            nut.textContent = 'Vào học';
        } else if (dangKy) {
            nut = document.createElement('button');
            nut.type = 'button';
            nut.textContent = 'Đăng ký học';
            nut.addEventListener('click', async () => {
                if (!tim('a[data-bang=bangCuaToi]')) {
                    const the = goiTu;
                    sauKhiDong = () => moBieuMau('DangNhap.aspx?ReturnUrl=' + encodeURIComponent(new URL(lk.href).pathname + new URL(lk.href).search), the);
                    dongPop();
                    return;
                }
                nut.disabled = true;
                nut.classList.add('dang-cho');
                nut.textContent = 'Đang đăng ký';
                try {
                    const moi = await guiNut(kq, dangKy);
                    daLay[lk.href] = Promise.resolve(moi);
                    nutHoc(p, moi, lk, true);
                    const tb = tim('[id$=lblThongBao]', moi.trang);
                    if (tb) { baoNoi(tb.textContent); }
                } catch (loi) {
                    location.href = lk.href;
                }
            });
        } else {
            return;
        }
        nut.className = 'btn btn-primary' + (vuaXong ? ' vua-xong' : '');
        if (cu) { cu.replaceWith(nut); } else { cho.appendChild(nut); }
        dong(nut, [{ opacity: 0, transform: 'scale(.9)' }, { opacity: 1, transform: 'none' }]);
        if (vuaXong) { nut.focus(); }
    }

    // ---------- Pop-up đăng nhập, đăng ký ----------
    const duongGoc = thucDon ? new URL('./', tim('.navbar-brand').href).href : '';

    document.addEventListener('click', e => {
        const a = e.target.closest('a[data-mo-bieu-mau], .pop .khung-bieu-mau a');
        if (!a || e.ctrlKey || e.metaKey || e.shiftKey || (!pop && tim('main .khung-bieu-mau'))) { return; }
        e.preventDefault();
        if (pop) {
            layTrang(a.href).then(kq => dienBieuMau(pop, kq)).catch(() => { location.href = a.href; });
        } else {
            moBieuMau(a.href, a.closest('.bang') ? tim('.sang', thucDon) : a);
        }
    });

    async function moBieuMau(diaChi, tu) {
        const url = new URL(diaChi, duongGoc).href;
        const p = moPop('<div class="pop-than"><p class="vach-cho"></p><p class="vach-cho"></p><p class="vach-cho"></p></div>', { nho: true, ten: 'Tài khoản', tu: tu });
        try {
            const kq = await layTrang(url);
            if (pop === p) { dienBieuMau(p, kq); }
        } catch (loi) {
            location.href = url;
        }
    }

    function dienBieuMau(p, kq, coLoi) {
        const mau = document.importNode(tim('.khung-bieu-mau', kq.trang), true);
        const bieuMau = document.createElement('form');
        bieuMau.className = 'pop-than';
        bieuMau.noValidate = true;
        bieuMau.appendChild(mau);
        mau.removeAttribute('onkeypress');
        const nut = tim('input[type=submit]', mau);
        nut.removeAttribute('onclick');
        bieuMau.addEventListener('submit', async e => {
            e.preventDefault();
            if (nut.disabled) { return; }
            const o = timHet('input:not([type=submit])', mau);
            nut.disabled = true;
            nut.value = 'Đang kiểm tra';
            try {
                const moi = await guiNut(kq, { name: nut.name, value: tim('#' + nut.id, kq.trang).value }, o);
                if (tim('main .khung-bieu-mau', moi.trang)) {
                    const sua = new URL(moi.url).pathname === new URL(kq.url).pathname;
                    dienBieuMau(p, moi, sua);
                    // Điền lại phần đã gõ (máy chủ không gửi lại mật khẩu) để sửa cho nhanh.
                    if (sua) {
                        o.forEach(x => { const y = tim('#' + x.id, p); if (y) { y.value = x.value; } });
                        dong(p, [{ transform: 'none' }, { transform: 'translateX(-.6rem)' }, { transform: 'translateX(.5rem)' }, { transform: 'none' }], { duration: 300 });
                    }
                } else {
                    location.href = moi.url;
                }
            } catch (loi) {
                location.href = kq.url;
            }
        });
        doiNoiDung(p, () => tim('.pop-than', p).replaceWith(bieuMau));
        if (!coLoi) { noiDungTruotLen(p); }
        const dau = tim('input:not([type=hidden])', mau);
        if (rong.matches && dau) { dau.focus({ preventScroll: true }); }
    }

    // ---------- Hỏi lại trước khi xóa, hủy ----------
    window.hoiLai = function (nut, cauHoi, luuY) {
        if (nut.dataset.dongY) { return true; }
        const p = moPop('<div class="pop-than"><h2 class="h4"></h2><p class="mb-0"></p></div>'
            + '<div class="pop-chot"><button type="button" class="btn btn-vien">Giữ lại</button><button type="button" class="btn btn-danger"></button></div>', { nho: true, ten: cauHoi, tu: nut });
        tim('h2', p).textContent = cauHoi;
        tim('p', p).textContent = luuY || 'Đã xóa thì không khôi phục được.';
        const dongY = tim('.btn-danger', p);
        dongY.textContent = (nut.textContent || nut.value).trim();
        dongY.addEventListener('click', () => {
            sauKhiDong = () => { nut.dataset.dongY = '1'; nut.click(); };
            dongPop();
        });
        tim('.btn-vien', p).addEventListener('click', () => dongPop());
        tim('.btn-vien', p).focus();
        return false;
    };

    // ---------- Vừa qua bài ----------
    const mauQuaBai = document.getElementById('mauQuaBai');
    if (mauQuaBai) {
        const tiep = tim('a[id$=lnkBaiSau]') || tim('a[id$=lnkChungNhan]');
        const p = moPop('<div class="pop-than">' + mauQuaBai.innerHTML + '</div><div class="pop-chot justify-content-center"></div>', { nho: true, ten: 'Kết quả', tu: baiDangXem });
        const nut = document.createElement('a');
        nut.className = 'btn btn-nhan';
        nut.href = tiep ? tiep.href : '#';
        nut.textContent = tiep ? tiep.textContent : 'Xem lại bài';
        nut.addEventListener('click', e => { if (!tiep) { e.preventDefault(); dongPop(); } });
        tim('.pop-chot', p).appendChild(nut);
        nut.focus();
    }
})();

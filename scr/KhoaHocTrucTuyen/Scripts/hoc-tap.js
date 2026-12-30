// Theo dõi việc xem video: không cho tua tới đoạn chưa xem, báo tiến độ về máy chủ,
// dừng video và làm tối màn hình khi người học rời đi.
// Máy chủ tự tính lại thời gian xem (TienDoDAL.GhiGiayDaXem) nên sửa mã này không giúp qua bài.
(function () {
    var NHIP_BAO = 5000;   // mili giây
    var video = document.getElementById('video');
    var chu = document.getElementById('chuVideo');
    var manToi = document.getElementById('manToi');
    var nutHocTiep = document.getElementById('nutHocTiep');
    var dai = Number(video.dataset.dai);
    var daQua = video.dataset.daQua === '1';
    var daXem = daQua ? dai : Number(video.dataset.daXem);
    var dangToi = false, phatLai = false, dangBao = false;
    var giuChuDen = 0;   // giữ lời nhắc trên màn hình tới thời điểm này

    function phutGiay(s) {
        s = Math.floor(s);
        return Math.floor(s / 60) + ':' + String(s % 60).padStart(2, '0');
    }

    function hienTienDo() {
        if (Date.now() < giuChuDen) {
            return;
        }
        chu.textContent = daQua ? 'Bạn đã xem hết video này.' : 'Đã xem tới ' + phutGiay(daXem) + ' trên ' + phutGiay(dai) + '.';
    }

    video.addEventListener('loadedmetadata', function () {
        if (!daQua && daXem > 0) {
            video.currentTime = Math.min(daXem, video.duration - 1);
        }
    });

    video.addEventListener('timeupdate', function () {
        if (daQua || video.seeking) {
            return;
        }
        // Khi phát bình thường, mỗi lần báo chỉ nhích chưa tới một giây.
        if (video.currentTime <= daXem + 1.5) {
            daXem = Math.max(daXem, video.currentTime);
            hienTienDo();
        }
    });

    video.addEventListener('seeking', function () {
        if (!daQua && video.currentTime > daXem + 1.5) {
            video.currentTime = daXem;
            giuChuDen = Date.now() + 4000;
            chu.textContent = 'Bạn chưa xem tới đoạn này nên không tua trước được.';
        }
    });

    video.addEventListener('ratechange', function () {
        if (!daQua && video.playbackRate > 1) {
            video.playbackRate = 1;
        }
    });

    function bao() {
        if (daQua || dangBao) {
            return;
        }
        dangBao = true;
        fetch(video.dataset.ghi, {
            method: 'POST',
            credentials: 'same-origin',
            headers: { 'X-Hoc-Tap': '1', 'Content-Type': 'application/x-www-form-urlencoded' },
            body: 'khoaHoc=' + video.dataset.khoaHoc + '&bai=' + video.dataset.bai + '&viTri=' + Math.ceil(daXem)
        }).then(function (tra) {
            if (!tra.ok || tra.redirected) {
                throw new Error();
            }
            return tra.text();
        }).then(function (soGiay) {
            dangBao = false;
            if (Number(soGiay) >= dai - 2 && (video.ended || daXem >= dai - 2)) {
                // Máy chủ đã công nhận xem hết: tải lại để hiện câu hỏi.
                location.hash = 'cauHoi';
                location.reload();
            } else if (video.ended) {
                chu.textContent = 'Đang ghi nhận bạn đã xem hết video...';
                setTimeout(bao, 2000);
            }
        }).catch(function () {
            dangBao = false;
            chu.textContent = 'Chưa ghi được tiến độ. Hãy kiểm tra kết nối hoặc đăng nhập lại.';
            if (video.ended) {
                setTimeout(bao, 5000);
            }
        });
    }

    setInterval(function () {
        if (!video.paused) {
            bao();
        }
    }, NHIP_BAO);
    video.addEventListener('pause', bao);
    video.addEventListener('ended', function () {
        if (!daQua) {
            daXem = dai;
            bao();
        }
    });

    // Làm tối màn hình. nhin-man-hinh.js cũng dùng hai hàm này; cham = tối dần trong vài giây.
    function toi(lyDo, cham) {
        if (dangToi || video.paused) {
            return;
        }
        dangToi = true;
        phatLai = true;
        video.pause();
        if (document.fullscreenElement) {
            document.exitFullscreen();
        }
        document.getElementById('lyDoToi').textContent = lyDo;
        manToi.classList.toggle('cham', !!cham);
        manToi.hidden = false;
        nutHocTiep.focus();
    }

    function sang() {
        if (!dangToi) {
            return;
        }
        dangToi = false;
        manToi.hidden = true;
        if (phatLai) {
            phatLai = false;
            video.play().catch(function () { /* trình duyệt chặn tự phát thì người học bấm phát */ });
        }
    }

    nutHocTiep.addEventListener('click', sang);
    document.addEventListener('visibilitychange', function () {
        if (document.hidden) {
            toi('Bạn vừa chuyển sang thẻ khác nên video tự dừng.');
        }
    });

    hienTienDo();
    window.hocTap = { toi: toi, sang: sang, dangToi: function () { return dangToi; } };
})();

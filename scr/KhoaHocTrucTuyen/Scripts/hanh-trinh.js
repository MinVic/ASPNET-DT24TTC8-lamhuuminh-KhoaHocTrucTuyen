// Trang học bài: đưa đảo đang học vào giữa khi khóa có nhiều bài,
// thả giấy màu khi vừa qua bài, cho hình xung quanh đứng yên khi video đang phát.
(function () {
    var goc = document.documentElement;
    var hanhTrinh = document.getElementById('hanhTrinh');
    if (!hanhTrinh) {
        return;
    }

    var dangXem = hanhTrinh.querySelector('.dang-xem');
    if (dangXem) {
        var o = dangXem.parentNode;
        hanhTrinh.scrollLeft = o.offsetLeft - hanhTrinh.offsetLeft - (hanhTrinh.clientWidth - o.offsetWidth) / 2;
    }

    var video = document.getElementById('video');
    if (video) {
        ['play', 'pause', 'ended'].forEach(function (ten) {
            video.addEventListener(ten, function () {
                goc.classList.toggle('dang-xem-video', !video.paused && !video.ended);
            });
        });
    }

    var it = goc.classList.contains('dung-yen') || matchMedia('(prefers-reduced-motion: reduce)').matches;
    if (hanhTrinh.classList.contains('vua-qua') && !it) {
        var MAU = ['#c93f27', '#f6c667', '#fff', '#4db3c4'];
        var man = document.createElement('div');
        man.className = 'giay-mau';
        man.setAttribute('aria-hidden', 'true');
        for (var i = 0; i < 50; i++) {
            var manh = document.createElement('i');
            manh.style.left = Math.random() * 100 + '%';
            manh.style.backgroundColor = MAU[i % MAU.length];
            manh.style.animationDelay = Math.random() * .8 + 's';
            man.appendChild(manh);
        }
        document.body.appendChild(man);
        setTimeout(function () { man.remove(); }, 3800);
    }
})();

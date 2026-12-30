// Nhắc tập trung bằng webcam. Nhận diện khuôn mặt chạy ngay trong trình duyệt bằng
// thư viện MediaPipe (Google, giấy phép Apache 2.0) lưu tại Scripts/mediapipe.
// Không có hình ảnh nào được lưu hoặc gửi đi. Thư viện vốn gửi số liệu sử dụng về Google;
// trang BaiHoc.aspx chặn việc đó bằng quy tắc connect-src 'self'.
(function () {
    var CHU_KY = 250;              // kiểm tra 4 lần mỗi giây
    var CHO_TOI = 2000;            // quay đi quá 2 giây mới làm tối
    var CHO_SAU_KHI_BAM = 8000;
    var CHO_SANG = 500;            // nhìn lại nửa giây thì sáng
    var GOC_NGANG = 25, GOC_DOC = 25;   // độ; quay đầu khoảng 35 đến 40 độ thật thì vượt mức này

    var nut = document.getElementById('nutWebcam');
    var chu = document.getElementById('chuTapTrung');
    var webcam = document.getElementById('webcam');
    var luong = null, boNhanDien = null, hen = null, mocDoi = 0, dangNhin = true, toiVoiWebcam = false;

    // Tính góc quay đầu từ ma trận 4x4 (lưu theo cột) mà MediaPipe trả về.
    function dangNhinManHinh(kq) {
        if (!kq.facialTransformationMatrixes.length) {
            return false;
        }
        var m = kq.facialTransformationMatrixes[0].data;
        var ngang = Math.atan2(m[8], m[10]) * 180 / Math.PI;
        var doc = Math.asin(Math.max(-1, Math.min(1, -m[9]))) * 180 / Math.PI;
        return Math.abs(ngang) <= GOC_NGANG && Math.abs(doc) <= GOC_DOC;
    }

    function kiemTra() {
        if (!luong) {
            return;
        }
        var luc = performance.now();
        if (webcam.readyState >= 2) {
            var nhin = dangNhinManHinh(boNhanDien.detectForVideo(webcam, luc));
            if (nhin !== dangNhin) {
                dangNhin = nhin;
                mocDoi = luc;
            }
            if (!nhin && luc - mocDoi > CHO_TOI && !window.hocTap.dangToi()) {
                window.hocTap.toi('Bạn rời mắt khỏi màn hình nên video tự dừng. Nhìn lại màn hình để học tiếp.');
                toiVoiWebcam = window.hocTap.dangToi();
            } else if (nhin && toiVoiWebcam && luc - mocDoi > CHO_SANG) {
                toiVoiWebcam = false;
                window.hocTap.sang();
            }
            chu.textContent = nhin ? 'Bạn đang nhìn màn hình.' : 'Không thấy bạn nhìn màn hình.';
        }
        hen = setTimeout(kiemTra, CHU_KY);
    }

    function tat(thongBao) {
        clearTimeout(hen);
        if (luong) {
            luong.getTracks().forEach(function (t) { t.stop(); });
        }
        luong = null;
        webcam.srcObject = null;
        webcam.hidden = true;
        toiVoiWebcam = false;
        nut.disabled = false;
        nut.textContent = 'Bật nhắc bằng webcam';
        chu.textContent = thongBao;
    }

    function taiThuVien(diaChi) {
        return new Promise(function (xong, hong) {
            var the = document.createElement('script');
            the.src = diaChi;
            the.onload = xong;
            the.onerror = hong;
            document.head.appendChild(the);
        });
    }

    async function taiBoNhanDien() {
        var goc = new URL(nut.dataset.thuVien, location.href).href;
        if (!window.Vision) {
            await taiThuVien(goc + 'vision_bundle.js');
        }
        var mp = window.Vision;
        var tep = await mp.FilesetResolver.forVisionTasks(goc + 'wasm');
        return mp.FaceLandmarker.createFromOptions(tep, {
            baseOptions: { modelAssetPath: goc + 'face_landmarker.task' },
            runningMode: 'VIDEO',
            numFaces: 1,
            outputFacialTransformationMatrixes: true
        });
    }

    async function bat() {
        nut.disabled = true;
        chu.textContent = 'Đang bật webcam...';
        try {
            luong = await navigator.mediaDevices.getUserMedia({ video: { width: 320, height: 240 } });
        } catch (e) {
            tat(e.name === 'NotAllowedError'
                ? 'Bạn chưa cho phép dùng webcam. Chuyển sang thẻ khác thì video vẫn tự dừng.'
                : 'Không mở được webcam. Chuyển sang thẻ khác thì video vẫn tự dừng.');
            return;
        }
        try {
            webcam.srcObject = luong;
            webcam.hidden = false;
            await webcam.play();
            chu.textContent = 'Đang chuẩn bị nhận diện...';
            boNhanDien = boNhanDien || await taiBoNhanDien();
        } catch (e) {
            tat('Trình duyệt này không chạy được phần nhận diện. Chuyển sang thẻ khác thì video vẫn tự dừng.');
            return;
        }
        dangNhin = true;
        mocDoi = performance.now();
        nut.disabled = false;
        nut.textContent = 'Tắt webcam';
        kiemTra();
    }

    nut.addEventListener('click', function () {
        if (luong) {
            tat('Đã tắt webcam. Chuyển sang thẻ khác thì video vẫn tự dừng.');
        } else {
            bat();
        }
    });

    // Tự bấm Học tiếp thì chờ thêm rồi mới nhắc lại, phòng khi webcam nhận diện nhầm.
    document.getElementById('nutHocTiep').addEventListener('click', function () {
        toiVoiWebcam = false;
        mocDoi = performance.now() + CHO_SAU_KHI_BAM;
    });
})();

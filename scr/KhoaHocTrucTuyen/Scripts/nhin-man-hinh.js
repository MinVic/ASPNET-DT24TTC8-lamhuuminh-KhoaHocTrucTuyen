// Nhắc tập trung bằng webcam. Nhận diện khuôn mặt chạy ngay trong trình duyệt bằng
// thư viện MediaPipe (Google, giấy phép Apache 2.0) lưu tại Scripts/mediapipe.
// Không có hình ảnh nào được lưu hoặc gửi đi. Thư viện vốn gửi số liệu sử dụng về Google;
// trang BaiHoc.aspx chặn việc đó bằng quy tắc connect-src 'self'.
(function () {
    var CHU_KY = 250;              // kiểm tra 4 lần mỗi giây
    var CHO_NHAC = 5000;           // quay đi 5 giây thì hiện lời nhắc, video vẫn chạy
    var CHO_NHAC_KHI_CUI = 15000;  // đang cúi ghi chép rồi khuất mặt thì nhắc trễ hơn
    var CHO_TOI = 20000;           // không thấy mặt 20 giây mới làm tối
    var GOC_NGANG = 25, GOC_NGUA = 25, GOC_CUI = 15;   // độ, tính từ tư thế ngồi lúc bật webcam
    var SO_MAU = 8;                // số lần đo để lấy tư thế ngồi
    var LECH_TOI_DA = 25;          // tư thế ngồi lệch quá mức này thì coi như đo nhầm

    var nut = document.getElementById('nutWebcam');
    var chu = document.getElementById('chuTapTrung');
    var webcam = document.getElementById('webcam');
    var video = document.getElementById('video');
    var loiNhac = document.getElementById('loiNhac');
    var luong = null, boNhanDien = null, hen = null, toiVoiWebcam = false;
    var mau = [], goc = null, lanTruoc = 0;
    var roi = 0, khuat = 0;        // số mili giây liên tục rời mắt, và không thấy mặt
    var soLanNhin = 0, dangCui = false;

    // Tính góc quay đầu từ ma trận 4x4 (lưu theo cột) mà MediaPipe trả về; null là không thấy mặt.
    // doc dương là cúi xuống.
    function docGoc(kq) {
        if (!kq.facialTransformationMatrixes.length) {
            return null;
        }
        var m = kq.facialTransformationMatrixes[0].data;
        return {
            ngang: Math.atan2(m[8], m[10]) * 180 / Math.PI,
            doc: Math.asin(Math.max(-1, Math.min(1, -m[9]))) * 180 / Math.PI
        };
    }

    // Webcam đặt lệch hoặc màn hình thấp thì lúc nhìn thẳng góc vẫn khác 0,
    // nên lấy giá trị giữa của vài lần đo đầu tiên làm mốc.
    function doTuTheNgoi(g) {
        function giua(ten) {
            var ds = mau.map(function (x) { return x[ten]; }).sort(function (a, b) { return a - b; });
            var v = ds[Math.floor(ds.length / 2)];
            return Math.abs(v) <= LECH_TOI_DA ? v : 0;
        }
        mau.push(g);
        if (mau.length === SO_MAU) {
            goc = { ngang: giua('ngang'), doc: giua('doc') };
        }
    }

    function datLai() {
        roi = khuat = 0;
        loiNhac.hidden = true;
    }

    function nhacNhe(cau) {
        loiNhac.textContent = cau;
        loiNhac.hidden = false;
    }

    function xetTuThe(g, troi) {
        var quay = g && (Math.abs(g.ngang - goc.ngang) > GOC_NGANG || goc.doc - g.doc > GOC_NGUA);
        if (g) {
            dangCui = g.doc - goc.doc > GOC_CUI;
        }

        // Nhìn lại hai lần đo liền nhau mới tính, để một lần đo nhầm không xóa mất thời gian đã đếm.
        soLanNhin = g && !quay ? soLanNhin + 1 : 0;
        if (soLanNhin >= 2) {
            datLai();
            if (toiVoiWebcam) {
                toiVoiWebcam = false;
                window.hocTap.sang();
            }
            chu.textContent = 'Bạn đang theo dõi bài.';
            return;
        }
        // Chỉ đếm khi video đang chạy, nếu không thì vừa bấm phát là bị nhắc ngay.
        if (video.paused) {
            if (!toiVoiWebcam) {
                datLai();
            }
            return;
        }

        if (!g || quay) {
            roi += troi;
        }
        khuat = g ? 0 : khuat + troi;
        if (khuat >= CHO_TOI) {
            datLai();
            window.hocTap.toi('Không thấy bạn trước màn hình nên video tạm dừng. Nhìn lại màn hình để học tiếp.', true);
            toiVoiWebcam = window.hocTap.dangToi();
        } else if (roi >= (!g && dangCui ? CHO_NHAC_KHI_CUI : CHO_NHAC)) {
            nhacNhe(g ? 'Bạn ơi, mình học tiếp nhé!' : 'Không thấy bạn, video sẽ tạm dừng sau ít giây nữa.');
            chu.textContent = 'Bạn đang nhìn chỗ khác.';
        }
    }

    function kiemTra() {
        if (!luong) {
            return;
        }
        var luc = performance.now();
        if (webcam.readyState >= 2) {
            var g = docGoc(boNhanDien.detectForVideo(webcam, luc));
            if (goc) {
                // Máy bị treo hay vừa ngủ dậy thì khoảng trống không được tính là rời mắt.
                xetTuThe(g, Math.min(luc - lanTruoc, CHU_KY * 4));
            } else if (g) {
                doTuTheNgoi(g);
            }
            lanTruoc = luc;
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
        datLai();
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
        var thuMuc = new URL(nut.dataset.thuVien, location.href).href;
        if (!window.Vision) {
            await taiThuVien(thuMuc + 'vision_bundle.js');
        }
        var mp = window.Vision;
        var tep = await mp.FilesetResolver.forVisionTasks(thuMuc + 'wasm');
        return mp.FaceLandmarker.createFromOptions(tep, {
            baseOptions: { modelAssetPath: thuMuc + 'face_landmarker.task' },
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
        mau = [];
        goc = null;
        soLanNhin = 0;
        dangCui = false;
        chu.textContent = 'Bạn nhìn thẳng vào màn hình vài giây để máy ghi nhận tư thế ngồi.';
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

    // Tự bấm Học tiếp thì đếm lại từ đầu, phòng khi webcam nhận diện nhầm.
    document.getElementById('nutHocTiep').addEventListener('click', function () {
        toiVoiWebcam = false;
        datLai();
    });
})();

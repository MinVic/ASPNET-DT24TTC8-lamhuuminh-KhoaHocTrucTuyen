# Báo cáo tiến độ Tuần 04

- **Đề tài:** Xây dựng website chia sẻ khóa học trực tuyến
- **Sinh viên thực hiện:** Lâm Hữu Minh — MSSV: 170124943 — Lớp: DT24TTC8
- **Thời gian:** Tuần 04 (11/01/2027 – 17/01/2027). Các công việc dưới đây được làm sớm, hoàn thành ngày 30/12/2026.

## 1. Công việc đã hoàn thành
- **Học đúng tiến trình:** bài sau chỉ mở khi đã xem hết video và trả lời đúng ít nhất 2/3 câu hỏi của bài trước. Máy chủ tính thời gian xem và chấm câu trả lời.
- **Câu hỏi củng cố:** 21 câu cho 7 bài mẫu, có trang quản trị để thêm, sửa, xóa.
- **Nhắc tập trung:** video dừng và màn hình tối xuống khi chuyển thẻ. Nếu học viên đồng ý bật webcam, quay đi khoảng 5 giây thì có lời nhắc, không thấy mặt khoảng 20 giây thì video mới dừng. Hình từ webcam được xử lý trên máy của học viên, không lưu và không gửi đi.
- **Video:** 7 video mẫu tự làm, phát ngay trong web; máy chủ kiểm tra quyền trước khi phát. Quản trị viên tải được video MP4 lên.
- **Giao diện:** làm lại toàn bộ theo ý tưởng quần đảo, mỗi khóa học là một hòn đảo dựng 3D. Trang chủ có màn mở đầu và cảnh bay qua từng đảo khi cuộn trang; trang học bài hiện tiến trình thành hải trình. Có chế độ tối, nút tắt chuyển động, biểu đồ thống kê, giấy chứng nhận in được.
- **Cơ sở dữ liệu:** thêm bảng `CauHoi`, `TienDoBaiHoc` và cột `BaiHoc.SoGiayVideo`, tổng cộng 8 bảng.

## 2. Kết quả kiểm tra
- Mã nguồn biên dịch thành công với thư viện tham chiếu .NET Framework 4.8.
- 119 bước kiểm tra tự động trên trình duyệt đều đạt, gồm cảnh bay ở trang chủ và các cách học gian: tua video, báo khống thời gian xem, tự gõ địa chỉ bài đang khóa. Việc thử dùng SQL Server 2022 và môi trường Mono trên Linux.
- Phần webcam được thử bằng hình giả lập, chưa thử với webcam thật.

## 3. Công việc chưa hoàn thành
- Chưa chạy thử các chức năng mới trên Visual Studio 2022 và với webcam thật.
- Báo cáo đồ án chưa cập nhật hai bảng mới và các ảnh giao diện mới.

## 4. Kế hoạch tiếp theo
- Chạy thử trên Visual Studio 2022, chụp lại ảnh kết quả.
- Cập nhật Chương 3 và Chương 4 của báo cáo cho khớp với website.

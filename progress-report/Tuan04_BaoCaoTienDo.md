# Báo cáo tiến độ Tuần 04

- **Đề tài:** Xây dựng website chia sẻ khóa học trực tuyến
- **Sinh viên thực hiện:** Lâm Hữu Minh — MSSV: 170124943 — Lớp: DT24TTC8
- **Thời gian:** Tuần 04 (11/01/2027 – 17/01/2027). Các công việc dưới đây được làm sớm, hoàn thành ngày 31/12/2026.

## 1. Công việc đã hoàn thành
- **Học đúng tiến trình:** bài sau chỉ mở khi đã xem hết video và trả lời đúng ít nhất 2/3 câu hỏi của bài trước. Máy chủ tính thời gian xem và chấm câu trả lời.
- **Câu hỏi củng cố:** 21 câu cho 7 bài mẫu, có trang quản trị để thêm, sửa, xóa.
- **Nhắc tập trung:** video dừng và màn hình tối xuống khi chuyển thẻ. Nếu học viên đồng ý bật webcam, quay đi khoảng 5 giây thì có lời nhắc, không thấy mặt khoảng 20 giây thì video mới dừng. Hình từ webcam được xử lý trên máy của học viên, không lưu và không gửi đi.
- **Video:** 7 video mẫu tự làm, phát ngay trong web; máy chủ kiểm tra quyền trước khi phát. Quản trị viên tải được video MP4 lên.
- **Giao diện:** làm lại toàn bộ theo hình ảnh trang vở ô ly và mực tím. Thực đơn trượt theo chuột hoặc ngón tay, dãy khóa học kéo ngang được, xem khóa học, đăng nhập và đăng ký ngay trong pop-up. Có chế độ tối, nút tắt chuyển động, biểu đồ thống kê, giấy chứng nhận in được.
- **Cơ sở dữ liệu:** thêm bảng `CauHoi`, `TienDoBaiHoc` và cột `BaiHoc.SoGiayVideo`, tổng cộng 8 bảng.
- **Báo cáo đồ án:** cập nhật Chương 3, 4, 5 cho khớp với website: 8 bảng, học đúng tiến trình, nhắc tập trung, thực đơn trượt và cửa sổ nổi. Chụp lại toàn bộ ảnh giao diện ngày 31/12/2026. Phần nội dung dài 50 trang.

## 2. Kết quả kiểm tra
- Mã nguồn biên dịch thành công với thư viện tham chiếu .NET Framework 4.8.
- 131 bước kiểm tra tự động trên trình duyệt đều đạt, gồm thực đơn trượt, pop-up và các cách học gian: tua video, báo khống thời gian xem, tự gõ địa chỉ bài đang khóa. Việc thử dùng SQL Server 2022 và môi trường Mono trên Linux.
- Website đã biên dịch không lỗi và chạy được trên Visual Studio 2022 với IIS Express; các trang trong Chương 4 được chụp từ bản chạy này.
- Phần webcam trong kiểm tra tự động dùng hình giả lập.

## 3. Công việc chưa hoàn thành
- Chưa đo độ chính xác của phần nhắc bằng webcam trên nhiều người và nhiều điều kiện ánh sáng.
- Chưa thử giao diện trên điện thoại thật.

## 4. Kế hoạch tiếp theo
- Đọc lại báo cáo, điền tháng trên bìa, in và nộp.

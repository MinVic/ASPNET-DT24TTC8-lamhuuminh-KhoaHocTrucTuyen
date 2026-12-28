# Báo cáo tiến độ Tuần 02

- **Đề tài:** Xây dựng website chia sẻ khóa học trực tuyến
- **Sinh viên thực hiện:** Lâm Hữu Minh — MSSV: 170124943 — Lớp: DT24TTC8
- **Thời gian:** Tuần 02 (28/12/2026 – 03/01/2027)

## 1. Công việc đã hoàn thành
- **Khung website** trong `scr/KhoaHocTrucTuyen` (ASP.NET Web Forms, C#, .NET Framework 4.8), tổ chức theo ba lớp:
  - `Web.config` chứa chuỗi kết nối, lớp `DbHelper` chạy truy vấn có tham số.
  - Hai Master Page: khu vực học viên và khu vực quản trị.
  - Trang chủ hiển thị danh sách khóa học lấy từ cơ sở dữ liệu.
  - Đăng ký, đăng nhập, đăng xuất và phân quyền theo vai trò `Admin`, `HocVien`.
  - Trang "Khóa học của tôi" (học viên) và trang "Tổng quan" (quản trị), hiện chỉ xem.
- **Cơ sở dữ liệu:** thay mật khẩu dạng thô trong dữ liệu mẫu của `setup/KhoaHocTrucTuyen.sql` bằng chuỗi băm PBKDF2-SHA256 có muối.
- **Báo cáo đồ án:** soạn bìa, phần Mở đầu, Chương 1 (Tổng quan) và Chương 2 (Nghiên cứu lý thuyết), lưu tại `thesis/doc` và `thesis/pdf`.

## 2. Kết quả kiểm tra
- Mã nguồn biên dịch thành công với thư viện tham chiếu .NET Framework 4.8.
- Script SQL chạy thành công trên SQL Server 2022, chạy lại nhiều lần không lỗi.
- Đã thử trên trình duyệt các trường hợp: xem trang chủ, đăng ký (hợp lệ, trùng tên, trùng email, mật khẩu ngắn, nhập lại sai), đăng nhập đúng và sai, đăng xuất, truy cập trang không đúng vai trò. Việc thử thực hiện trong môi trường Mono trên Linux.

## 3. Công việc chưa hoàn thành
- Chưa chạy thử trên Visual Studio 2022 và IIS Express.
- Chưa chụp lược đồ quan hệ (Database Diagram) 6 bảng trong SSMS để dùng cho Chương 3.

## 4. Kế hoạch Tuần 03
- Chạy website trên Visual Studio 2022, chụp lược đồ quan hệ trong SSMS.
- Xây dựng trang chi tiết khóa học, tìm kiếm tương đối, lọc theo danh mục, đăng ký học và đánh giá.
- Xây dựng các trang quản trị danh mục, khóa học, bài học (thêm, sửa, xóa).
- Bắt đầu viết Chương 3 (Hiện thực hóa nghiên cứu).

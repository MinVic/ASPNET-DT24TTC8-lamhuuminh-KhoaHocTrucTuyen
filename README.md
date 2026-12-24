# Xây dựng Website Chia sẻ Khóa học Trực tuyến (ASP.NET)

Đồ án môn học **Chuyên đề ASP.NET** — Khoa Kỹ thuật và Công nghệ, Trường Đại học Trà Vinh.

## 1. Thông tin sinh viên thực hiện
- **Họ và tên:** Lâm Hữu Minh
- **Mã số sinh viên:** 170124943
- **Lớp:** DT24TTC8
- **Email:** minhlh040392@tvu-onschool.edu.vn
- **Số điện thoại:** 0775299773
- **Giảng viên hướng dẫn:** ThS. Đoàn Phước Miền

## 2. Giới thiệu đề tài
Hệ thống **Website Chia sẻ Khóa học Trực tuyến** được xây dựng trên nền tảng **ASP.NET (C#)** và **Microsoft SQL Server**, hỗ trợ người dùng tìm kiếm, xem chi tiết, đăng ký và đánh giá các khóa học trực tuyến; đồng thời cung cấp trang quản trị giúp quản lý danh mục, giảng viên, khóa học, bài học, học viên và thống kê số liệu.

### Chức năng chính
- **Phía người dùng (Học viên):**
  - Đăng ký tài khoản, đăng nhập, quản lý hồ sơ cá nhân.
  - Duyệt khóa học theo danh mục, trình độ, học phí (miễn phí / trả phí).
  - Tìm kiếm tương đối theo tên khóa học, giảng viên hoặc từ khóa.
  - Xem chi tiết khóa học, danh sách bài học, đăng ký học và gửi đánh giá (1–5 sao).
- **Phía quản trị (Admin):**
  - Quản lý danh mục khóa học, giảng viên, khóa học, bài học, người dùng và lượt đăng ký (CRUD đầy đủ).
  - Báo cáo, thống kê: số lượng khóa học theo danh mục, lượt đăng ký theo tháng, top khóa học nổi bật, doanh thu dự kiến.

## 3. Công nghệ sử dụng
- **Ngôn ngữ & Framework:** C#, ASP.NET Web Forms (.NET Framework)
- **Cơ sở dữ liệu:** Microsoft SQL Server
- **Công cụ phát triển:** Visual Studio 2022+, SQL Server Management Studio (SSMS)
- **Quản lý mã nguồn:** Git & GitHub

## 4. Cấu trúc thư mục Repository
```text
ASPNET-DT24TTC8-lamhuuminh-KhoaHocTrucTuyen/
├── README.md                  # Tài liệu giới thiệu & hướng dẫn cài đặt
├── scr/                       # Mã nguồn ASP.NET và dữ liệu thử nghiệm
├── setup/                     # Script khởi tạo CSDL SQL Server (KhoaHocTrucTuyen.sql) & hướng dẫn cài đặt
├── progress-report/           # Báo cáo tiến độ hàng tuần
├── thesis/                    # Tài liệu báo cáo đồ án
│   ├── doc/                   # File báo cáo .DOC/.DOCX
│   ├── pdf/                   # File báo cáo .PDF
│   ├── html/                  # Tài liệu dạng web (nếu có)
│   ├── abs/                   # Slide thuyết trình (.PPT/.PPTX) và video demo
│   └── refs/                  # Tài liệu tham khảo (chuẩn IEEE)
└── soft/                      # Phần mềm/công cụ hỗ trợ (nếu có)
```

## 5. Hướng dẫn cài đặt nhanh
1. Cài đặt **Visual Studio 2022+** (chọn workload *ASP.NET and web development*), **SQL Server** và **SSMS**.
2. Mở SSMS, chạy tệp `setup/KhoaHocTrucTuyen.sql` để tạo cơ sở dữ liệu `KhoaHocTrucTuyenDB` và dữ liệu mẫu.
3. Mở giải pháp trong thư mục `scr/` bằng Visual Studio 2022+, cập nhật chuỗi kết nối (`ConnectionString`) trong `Web.config` cho phù hợp với tên máy chủ SQL Server trên máy.
4. Nhấn `F5` để biên dịch và chạy ứng dụng.

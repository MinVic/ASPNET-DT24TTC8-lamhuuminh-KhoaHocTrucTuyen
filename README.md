# Xây dựng Website Chia sẻ Khóa học Trực tuyến (ASP.NET)

Đồ án môn học **Chuyên đề ASP.NET** — Khoa Kỹ thuật và Công nghệ, Trường Đại học Trà Vinh.

## 1. Thông tin sinh viên thực hiện
- **Họ và tên:** Lâm Hữu Minh
- **Mã số sinh viên:** 170124943
- **Lớp:** DT24TTC8
- **Email:** minhlh040392@tvu-onschool.edu.vn
- **Số điện thoại:** 0775299773
- **Giảng viên hướng dẫn:** TS. Đoàn Phước Miền

## 2. Giới thiệu đề tài
Hệ thống **Website Chia sẻ Khóa học Trực tuyến** được xây dựng trên nền tảng **ASP.NET (C#)** và **Microsoft SQL Server**, hỗ trợ người dùng tìm kiếm, xem chi tiết, đăng ký và đánh giá các khóa học trực tuyến; đồng thời cung cấp trang quản trị giúp quản lý danh mục, giảng viên, khóa học, bài học, học viên và thống kê số liệu.

### Chức năng chính
- **Phía người dùng (Học viên):**
  - Đăng ký tài khoản, đăng nhập, quản lý hồ sơ cá nhân.
  - Duyệt khóa học theo danh mục, trình độ, học phí (miễn phí / trả phí).
  - Tìm kiếm tương đối theo tên khóa học, giảng viên hoặc từ khóa.
  - Xem chi tiết khóa học, danh sách bài học, đăng ký học và gửi đánh giá (1–5 sao).
  - Học đúng tiến trình: xem hết video và trả lời đúng ít nhất 2/3 câu hỏi củng cố thì bài tiếp theo mới mở. Máy chủ tự kiểm tra, sửa trang trên trình duyệt không qua được.
  - Nhắc tập trung: chuyển sang thẻ khác thì video dừng và màn hình tối xuống. Nếu bật webcam, quay đi khoảng 5 giây thì có lời nhắc; không thấy mặt khoảng 20 giây thì video mới dừng.
  - Nhận giấy chứng nhận khi qua hết các bài; chọn giao diện sáng hoặc tối, tắt được chuyển động.
  - Trang chủ là chuyến bay qua quần đảo, mỗi hòn đảo là một khóa học; trang học bài hiện tiến trình thành hải trình, qua bài nào cắm cờ ở đảo đó.
- **Phía quản trị (Admin):**
  - Quản lý danh mục, khóa học và bài học (thêm, sửa, xóa); khóa học đã có người đăng ký thì ẩn thay vì xóa.
  - Thêm giảng viên, khóa và mở tài khoản, cập nhật trạng thái lượt đăng ký.
  - Tải video MP4 lên cho bài học, soạn câu hỏi củng cố.
  - Báo cáo, thống kê: số lượng khóa học theo danh mục, lượt đăng ký theo tháng, top khóa học nổi bật, doanh thu dự kiến, số học viên qua từng bài, có biểu đồ.

## 3. Công nghệ sử dụng
- **Ngôn ngữ & Framework:** C#, ASP.NET Web Forms (.NET Framework)
- **Cơ sở dữ liệu:** Microsoft SQL Server
- **Giao diện:** Bootstrap 5.3, phông Be Vietnam Pro (giấy phép OFL)
- **Hình 3D:** cảnh quần đảo tự dựng bằng Blender, xuất sẵn thành ảnh nên trang web không cần thư viện 3D
- **Nhận diện khuôn mặt:** MediaPipe Tasks Vision 1.5.0 của Google (giấy phép Apache 2.0), chạy trong trình duyệt, không lưu và không gửi hình ảnh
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
1. Cài đặt **Visual Studio 2022+** (workload *ASP.NET and web development*, kèm *.NET Framework 4.8 development tools*), **SQL Server Express** và **SSMS**.
2. Mở SSMS, chạy tệp `setup/KhoaHocTrucTuyen.sql` để tạo cơ sở dữ liệu `KhoaHocTrucTuyenDB` và dữ liệu mẫu. Lưu ý: chạy lại tệp này sẽ xóa dữ liệu cũ và tạo lại từ đầu.
3. Mở `scr/KhoaHocTrucTuyen.sln` bằng Visual Studio. Nếu máy chủ SQL Server không phải `.\SQLEXPRESS`, sửa `Data Source` của chuỗi kết nối `KhoaHocTrucTuyenDB` trong `Web.config`.
4. Nhấn `F5` để biên dịch và chạy ứng dụng.
5. Nếu đã cài bản trước, phải chạy lại tệp SQL ở bước 2 vì cơ sở dữ liệu có thêm hai bảng `CauHoi` và `TienDoBaiHoc`.

### Tài khoản dùng thử
Mật khẩu của các tài khoản mẫu đều là `123456` (trong cơ sở dữ liệu chỉ lưu chuỗi băm).

| Tên đăng nhập | Vai trò |
|---|---|
| `admin` | Admin |
| `hv_cuong`, `hv_dung`, `hv_hung` | Học viên |

Tài khoản `gv_an`, `gv_binh` là giảng viên gắn với khóa học, không dùng để đăng nhập.

## 6. Tổ chức mã nguồn trong `scr/KhoaHocTrucTuyen`
| Thư mục | Nội dung |
|---|---|
| Thư mục gốc, `Admin/`, `HocVien/` | Lớp trình bày: Master Page và các trang `.aspx` |
| `BLL/` | Lớp xử lý nghiệp vụ, băm mật khẩu |
| `DAL/` | Lớp truy cập dữ liệu, `DbHelper` và các câu lệnh SQL có tham số |
| `Models/`, `Common/` | Lớp dữ liệu, xử lý vé đăng nhập và các hàm dùng chung |
| `Controls/` | Danh sách khóa học dạng thẻ, dùng ở trang chủ và trang tìm kiếm |
| `Content/`, `Scripts/`, `images/` | Bootstrap 5.3, CSS, phông chữ, mã theo dõi việc học, thư viện MediaPipe, ảnh bìa khóa học và cảnh 3D (`images/bay` là các khung hình của chuyến bay) |
| `App_Data/videos/` | Video bài học, chỉ phát qua `XemVideo.ashx` sau khi kiểm tra quyền |

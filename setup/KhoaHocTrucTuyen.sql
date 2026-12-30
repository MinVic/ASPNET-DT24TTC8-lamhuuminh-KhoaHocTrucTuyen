-- =========================================================================
-- CSDL: WEBSITE CHIA SẺ KHÓA HỌC TRỰC TUYẾN (Chuyên đề ASP.NET - ĐH Trà Vinh)
-- Sinh viên: Lâm Hữu Minh (MSSV: 170124943 - Lớp: DT24TTC8)
-- Hệ quản trị CSDL: Microsoft SQL Server
-- =========================================================================

IF DB_ID(N'KhoaHocTrucTuyenDB') IS NULL
BEGIN
    CREATE DATABASE KhoaHocTrucTuyenDB;
END
GO

USE KhoaHocTrucTuyenDB;
GO

-- Xóa bảng cũ nếu chạy lại script (theo thứ tự khóa ngoại)
IF OBJECT_ID(N'dbo.TienDoBaiHoc', N'U') IS NOT NULL DROP TABLE dbo.TienDoBaiHoc;
IF OBJECT_ID(N'dbo.CauHoi', N'U') IS NOT NULL DROP TABLE dbo.CauHoi;
IF OBJECT_ID(N'dbo.DanhGia', N'U') IS NOT NULL DROP TABLE dbo.DanhGia;
IF OBJECT_ID(N'dbo.DangKyKhoaHoc', N'U') IS NOT NULL DROP TABLE dbo.DangKyKhoaHoc;
IF OBJECT_ID(N'dbo.BaiHoc', N'U') IS NOT NULL DROP TABLE dbo.BaiHoc;
IF OBJECT_ID(N'dbo.KhoaHoc', N'U') IS NOT NULL DROP TABLE dbo.KhoaHoc;
IF OBJECT_ID(N'dbo.DanhMuc', N'U') IS NOT NULL DROP TABLE dbo.DanhMuc;
IF OBJECT_ID(N'dbo.NguoiDung', N'U') IS NOT NULL DROP TABLE dbo.NguoiDung;
GO

-- 1. Bảng Người dùng (Quản trị viên, Giảng viên, Học viên)
CREATE TABLE dbo.NguoiDung (
    MaND        INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50)  NOT NULL UNIQUE,
    MatKhauHash NVARCHAR(255) NOT NULL,
    HoTen       NVARCHAR(100) NOT NULL,
    Email       NVARCHAR(120) NOT NULL UNIQUE,
    SoDienThoai VARCHAR(15)   NULL,
    VaiTro      NVARCHAR(20)  NOT NULL DEFAULT N'HocVien'
                CONSTRAINT CK_NguoiDung_VaiTro CHECK (VaiTro IN (N'Admin', N'GiangVien', N'HocVien')),
    TrangThai   BIT           NOT NULL DEFAULT 1,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- 2. Bảng Danh mục khóa học
CREATE TABLE dbo.DanhMuc (
    MaDM        INT IDENTITY(1,1) PRIMARY KEY,
    TenDM       NVARCHAR(100) NOT NULL UNIQUE,
    MoTa        NVARCHAR(300) NULL,
    TrangThai   BIT           NOT NULL DEFAULT 1
);
GO

-- 3. Bảng Khóa học
CREATE TABLE dbo.KhoaHoc (
    MaKH        INT IDENTITY(1,1) PRIMARY KEY,
    TenKH       NVARCHAR(200) NOT NULL,
    MoTaNgan    NVARCHAR(500) NULL,
    MoTaChiTiet NVARCHAR(MAX) NULL,
    AnhBia      NVARCHAR(255) NULL,
    TrinhDo     NVARCHAR(30)  NOT NULL DEFAULT N'Cơ bản'
                CONSTRAINT CK_KhoaHoc_TrinhDo CHECK (TrinhDo IN (N'Cơ bản', N'Trung cấp', N'Nâng cao')),
    HocPhi      DECIMAL(12,0) NOT NULL DEFAULT 0
                CONSTRAINT CK_KhoaHoc_HocPhi CHECK (HocPhi >= 0),
    ThoiLuongGio DECIMAL(5,1) NOT NULL DEFAULT 1
                CONSTRAINT CK_KhoaHoc_ThoiLuong CHECK (ThoiLuongGio > 0),
    MaDM        INT           NOT NULL,
    MaGiangVien INT           NOT NULL,
    TrangThai   BIT           NOT NULL DEFAULT 1,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_KhoaHoc_DanhMuc   FOREIGN KEY (MaDM)        REFERENCES dbo.DanhMuc(MaDM),
    CONSTRAINT FK_KhoaHoc_GiangVien FOREIGN KEY (MaGiangVien) REFERENCES dbo.NguoiDung(MaND)
);
GO

-- 4. Bảng Bài học trong khóa học
CREATE TABLE dbo.BaiHoc (
    MaBH        INT IDENTITY(1,1) PRIMARY KEY,
    MaKH        INT           NOT NULL,
    TieuDe      NVARCHAR(200) NOT NULL,
    ThuTu       INT           NOT NULL CONSTRAINT CK_BaiHoc_ThuTu CHECK (ThuTu >= 1),
    LinkVideo   NVARCHAR(300) NULL,   -- tên tệp MP4 trong App_Data/videos, hoặc địa chỉ web
    SoGiayVideo INT           NULL CONSTRAINT CK_BaiHoc_SoGiayVideo CHECK (SoGiayVideo > 0),   -- NULL nếu video ở trang khác
    NoiDung     NVARCHAR(MAX) NULL,
    ThoiLuongPhut INT         NOT NULL DEFAULT 10 CONSTRAINT CK_BaiHoc_Phut CHECK (ThoiLuongPhut > 0),
    MienPhiXemThu BIT         NOT NULL DEFAULT 0,
    CONSTRAINT FK_BaiHoc_KhoaHoc FOREIGN KEY (MaKH) REFERENCES dbo.KhoaHoc(MaKH) ON DELETE CASCADE,
    CONSTRAINT UQ_BaiHoc_KhoaHoc_ThuTu UNIQUE (MaKH, ThuTu)
);
GO

-- 5. Bảng Đăng ký khóa học
CREATE TABLE dbo.DangKyKhoaHoc (
    MaDK        INT IDENTITY(1,1) PRIMARY KEY,
    MaND        INT           NOT NULL,
    MaKH        INT           NOT NULL,
    NgayDangKy  DATETIME      NOT NULL DEFAULT GETDATE(),
    HocPhiLucDK DECIMAL(12,0) NOT NULL DEFAULT 0 CONSTRAINT CK_DK_HocPhi CHECK (HocPhiLucDK >= 0),
    TrangThai   NVARCHAR(30)  NOT NULL DEFAULT N'Đang học'
                CONSTRAINT CK_DK_TrangThai CHECK (TrangThai IN (N'Đang học', N'Hoàn thành', N'Đã hủy')),
    CONSTRAINT FK_DK_NguoiDung FOREIGN KEY (MaND) REFERENCES dbo.NguoiDung(MaND),
    CONSTRAINT FK_DK_KhoaHoc   FOREIGN KEY (MaKH) REFERENCES dbo.KhoaHoc(MaKH),
    CONSTRAINT UQ_DK_NguoiDung_KhoaHoc UNIQUE (MaND, MaKH)
);
GO

-- 6. Bảng Đánh giá khóa học
CREATE TABLE dbo.DanhGia (
    MaDG        INT IDENTITY(1,1) PRIMARY KEY,
    MaND        INT           NOT NULL,
    MaKH        INT           NOT NULL,
    SoSao       TINYINT       NOT NULL CONSTRAINT CK_DanhGia_Sao CHECK (SoSao BETWEEN 1 AND 5),
    NhanXet     NVARCHAR(500) NULL,
    NgayDanhGia DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_DG_NguoiDung FOREIGN KEY (MaND) REFERENCES dbo.NguoiDung(MaND),
    CONSTRAINT FK_DG_KhoaHoc   FOREIGN KEY (MaKH) REFERENCES dbo.KhoaHoc(MaKH) ON DELETE CASCADE,
    CONSTRAINT UQ_DG_NguoiDung_KhoaHoc UNIQUE (MaND, MaKH)
);
GO

-- 7. Bảng Câu hỏi củng cố cuối mỗi bài học
CREATE TABLE dbo.CauHoi (
    MaCH        INT IDENTITY(1,1) PRIMARY KEY,
    MaBH        INT           NOT NULL,
    NoiDung     NVARCHAR(500) NOT NULL,
    DapAnA      NVARCHAR(300) NOT NULL,
    DapAnB      NVARCHAR(300) NOT NULL,
    DapAnC      NVARCHAR(300) NOT NULL,
    DapAnDung   CHAR(1)       NOT NULL CONSTRAINT CK_CauHoi_DapAnDung CHECK (DapAnDung IN ('A', 'B', 'C')),
    CONSTRAINT FK_CauHoi_BaiHoc FOREIGN KEY (MaBH) REFERENCES dbo.BaiHoc(MaBH) ON DELETE CASCADE
);
GO

-- 8. Bảng Tiến độ của từng học viên ở từng bài học
CREATE TABLE dbo.TienDoBaiHoc (
    MaND        INT           NOT NULL,
    MaBH        INT           NOT NULL,
    GiayDaXem   INT           NOT NULL DEFAULT 0 CONSTRAINT CK_TienDo_GiayDaXem CHECK (GiayDaXem >= 0),
    LanCapNhat  DATETIME      NOT NULL DEFAULT GETDATE(),   -- dùng để đối chiếu thời gian xem thực tế
    DiemCaoNhat TINYINT       NULL CONSTRAINT CK_TienDo_Diem CHECK (DiemCaoNhat BETWEEN 0 AND 100),
    NgayQua     DATETIME      NULL,                         -- NULL là chưa qua bài
    CONSTRAINT PK_TienDoBaiHoc PRIMARY KEY (MaND, MaBH),
    CONSTRAINT FK_TienDo_NguoiDung FOREIGN KEY (MaND) REFERENCES dbo.NguoiDung(MaND),
    CONSTRAINT FK_TienDo_BaiHoc    FOREIGN KEY (MaBH) REFERENCES dbo.BaiHoc(MaBH) ON DELETE CASCADE
);
GO

-- =========================================================================
-- DỮ LIỆU MẪU PHỤC VỤ KIỂM THỬ & BÁO CÁO
-- =========================================================================

-- Mật khẩu của mọi tài khoản mẫu là 123456, lưu dạng băm: PBKDF2-SHA256$số vòng$muối$kết quả.
-- Tài khoản GiangVien chỉ là dữ liệu gắn với khóa học, website không cho đăng nhập.
INSERT INTO dbo.NguoiDung (TenDangNhap, MatKhauHash, HoTen, Email, SoDienThoai, VaiTro) VALUES
(N'admin',       N'PBKDF2-SHA256$600000$idUFS7jJhk9eIJAyUEoZ4A==$O6GeObgRLz+nESQ547AbZGvWF/PAzFAU4od9taSE5Eg=', N'Lâm Hữu Minh',      N'minhlh040392@tvu-onschool.edu.vn', '0775299773', N'Admin'),
(N'gv_an',       N'PBKDF2-SHA256$600000$arMYSsl7bDOrXOCqAB0EWA==$zwqMe7IJ30o2x6ovmijH8SLKfUCMrWlbiwqC8Wru+WM=', N'Nguyễn Văn An',     N'an.nv@edushare.vn',                '0901234567', N'GiangVien'),
(N'gv_binh',     N'PBKDF2-SHA256$600000$JASo56uPn34NzCKgsFOpkw==$+KtuylDDcT2Ldn2GGC05a8OvNn4GXCsmHuc7h/BQoUE=', N'Trần Thị Bình',     N'binh.tt@edushare.vn',              '0902345678', N'GiangVien'),
(N'hv_cuong',    N'PBKDF2-SHA256$600000$7aLxy8gxHra3ReihKVTKYQ==$PdLeNXnKFZH+ljODP6Jb0tLNewUpOROSxlRwY1uxFic=', N'Lê Minh Cường',     N'cuong.lm@gmail.com',               '0913456789', N'HocVien'),
(N'hv_dung',     N'PBKDF2-SHA256$600000$N5Mc1fT4i+wa9z4y7L01VQ==$2r1/q5ARLX4FbHhLBEMWK9tRkUF4COlbhMtrqdgVgaI=', N'Phạm Thùy Dung',    N'dung.pt@gmail.com',                '0914567890', N'HocVien'),
(N'hv_hung',     N'PBKDF2-SHA256$600000$21PD8qhh/s110dsZArfacw==$dOE4a7O51L/VCMqr0xoJJd3p0MEM8vQFnqYfPIA1SQw=', N'Võ Quốc Hùng',      N'hung.vq@gmail.com',                '0915678901', N'HocVien');
GO

INSERT INTO dbo.DanhMuc (TenDM, MoTa) VALUES
(N'Lập trình Web',           N'Các khóa học HTML, CSS, JavaScript, ASP.NET, PHP'),
(N'Cơ sở dữ liệu',           N'Thiết kế và quản trị SQL Server, MySQL, PostgreSQL'),
(N'Trí tuệ nhân tạo & Dữ liệu', N'Machine Learning, Python cho khoa học dữ liệu, ứng dụng AI'),
(N'Thiết kế UI/UX',          N'Thiết kế giao diện người dùng và trải nghiệm số');
GO

INSERT INTO dbo.KhoaHoc (TenKH, MoTaNgan, MoTaChiTiet, AnhBia, TrinhDo, HocPhi, ThoiLuongGio, MaDM, MaGiangVien) VALUES
(N'Lập trình Web với ASP.NET và C# từ cơ bản đến thực tế',
 N'Xây dựng ứng dụng web hoàn chỉnh bằng ASP.NET và SQL Server.',
 N'Khóa học hướng dẫn từ nền tảng .NET Framework, Web Forms, ADO.NET cho đến hoàn thiện website có đăng nhập, tìm kiếm và thống kê.',
 N'images/aspnet.jpg', N'Cơ bản', 0, 18.5, 1, 2),
(N'Thiết kế và Truy vấn SQL Server chuyên sâu',
 N'Thành thạo chuẩn hóa CSDL, ràng buộc toàn vẹn, Stored Procedure và báo cáo.',
 N'Phù hợp cho sinh viên CNTT cần nắm chắc thiết kế quan hệ, tối ưu truy vấn và lập báo cáo thống kê.',
 N'images/sqlserver.jpg', N'Trung cấp', 350000, 14.0, 2, 2),
(N'Ứng dụng AI trong học tập và công việc văn phòng',
 N'Khai thác công cụ AI để tăng tốc nghiên cứu, lập trình và thuyết trình.',
 N'Hướng dẫn thực hành thiết kế prompt, tự động hóa tài liệu và xây dựng quy trình làm việc thông minh.',
 N'images/ai-office.jpg', N'Cơ bản', 250000, 10.0, 3, 3),
(N'Thiết kế giao diện Web hiện đại với Bootstrap & Figma',
 N'Tạo giao diện hài hòa, tương thích di động cho các dự án web.',
 N'Cung cấp tư duy bố cục, phối màu chuẩn tối đa 3 màu chủ đạo và chuyển đổi thiết kế sang HTML/CSS.',
 N'images/uiux.jpg', N'Cơ bản', 0, 12.0, 4, 3);
GO

INSERT INTO dbo.BaiHoc (MaKH, TieuDe, ThuTu, LinkVideo, SoGiayVideo, NoiDung, ThoiLuongPhut, MienPhiXemThu) VALUES
(1, N'Bài 1: Tổng quan ASP.NET và .NET Framework',          1, N'aspnet-bai1.mp4', 48, N'Giới thiệu kiến trúc CLR, FCL và cài đặt Visual Studio.', 25, 1),
(1, N'Bài 2: Làm việc với Web Forms và Master Page',        2, N'aspnet-bai2.mp4', 48, N'Tách biệt giao diện và code-behind trong ASP.NET.',       35, 1),
(1, N'Bài 3: Kết nối SQL Server bằng ADO.NET',              3, N'aspnet-bai3.mp4', 48, N'Thực hành SqlConnection, SqlCommand và GridView.',        40, 0),
(2, N'Bài 1: Mô hình thực thể kết hợp (ERD) và chuẩn hóa',  1, N'sqlserver-bai1.mp4', 48, N'Thiết kế khóa chính, khóa ngoại và ràng buộc CHECK.',     30, 1),
(2, N'Bài 2: Truy vấn tổng hợp GROUP BY và báo cáo',        2, N'sqlserver-bai2.mp4', 48, N'Viết truy vấn thống kê doanh thu và lượt đăng ký.',       35, 0),
(3, N'Bài 1: Nguyên tắc viết Prompt hiệu quả',              1, N'ai-bai1.mp4', 48, N'Cấu trúc ngữ cảnh, vai trò và tiêu chí đầu ra.',          20, 1),
(4, N'Bài 1: Hệ thống lưới Grid và màu sắc hài hòa',        1, N'uiux-bai1.mp4', 48, N'Áp dụng Bootstrap 5 cho trang web giáo dục.',             25, 1);
GO

INSERT INTO dbo.CauHoi (MaBH, NoiDung, DapAnA, DapAnB, DapAnC, DapAnDung) VALUES
(1, N'CLR làm nhiệm vụ gì?', N'Chạy và quản lý mã .NET', N'Vẽ giao diện web', N'Lưu dữ liệu vào bảng', 'A'),
(1, N'FCL là gì?', N'Một hệ quản trị cơ sở dữ liệu', N'Thư viện lớp có sẵn của .NET Framework', N'Một trình duyệt web', 'B'),
(1, N'Phần mềm nào dùng để viết và chạy dự án ASP.NET trong bài?', N'Microsoft Word', N'Figma', N'Visual Studio', 'C'),
(2, N'Master Page dùng để làm gì?', N'Kết nối cơ sở dữ liệu', N'Dùng chung bố cục cho nhiều trang', N'Mã hóa mật khẩu', 'B'),
(2, N'Mã C# xử lý của trang Default.aspx nằm ở tệp nào?', N'Default.aspx.cs', N'site.css', N'Web.config', 'A'),
(2, N'Nội dung riêng của mỗi trang dùng Master Page đặt trong thẻ nào?', N'asp:Button', N'asp:Label', N'asp:Content', 'C'),
(3, N'Lớp nào mở kết nối tới SQL Server?', N'GridView', N'SqlConnection', N'Repeater', 'B'),
(3, N'Vì sao nên dùng truy vấn có tham số?', N'Để chống chèn mã SQL', N'Để đổi màu giao diện', N'Để giảm dung lượng ảnh', 'A'),
(3, N'GridView dùng để làm gì?', N'Gửi thư điện tử', N'Phát video', N'Hiển thị dữ liệu dạng bảng', 'C'),
(4, N'Khóa chính của một bảng có đặc điểm gì?', N'Được phép trùng nhau', N'Không trùng và không rỗng', N'Luôn là kiểu chữ', 'B'),
(4, N'Khóa ngoại dùng để làm gì?', N'Tham chiếu tới khóa của bảng khác', N'Sắp xếp dữ liệu', N'Mã hóa dữ liệu', 'A'),
(4, N'Ràng buộc nào buộc học phí không được âm?', N'UNIQUE', N'DEFAULT', N'CHECK', 'C'),
(5, N'GROUP BY dùng để làm gì?', N'Xóa các dòng trùng', N'Gom các dòng thành nhóm để tổng hợp', N'Nối hai bảng', 'B'),
(5, N'Hàm nào đếm số dòng?', N'COUNT', N'SUM', N'AVG', 'A'),
(5, N'Muốn lọc theo kết quả đã gom nhóm thì dùng mệnh đề nào?', N'WHERE', N'ORDER BY', N'HAVING', 'C'),
(6, N'Một prompt tốt nên có gì?', N'Càng ngắn càng tốt', N'Ngữ cảnh, vai trò và yêu cầu đầu ra', N'Chỉ cần một từ khóa', 'B'),
(6, N'Vì sao cần kiểm tra lại câu trả lời của AI?', N'Vì AI có thể trả lời sai', N'Vì AI luôn trả lời chậm', N'Vì AI không hiểu tiếng Việt', 'A'),
(6, N'Khi câu trả lời chưa đúng ý, nên làm gì?', N'Bỏ cuộc', N'Gửi lại y nguyên', N'Bổ sung yêu cầu rồi hỏi tiếp', 'C'),
(7, N'Lưới của Bootstrap 5 chia mỗi hàng thành bao nhiêu cột?', N'6', N'12', N'24', 'B'),
(7, N'Lớp col-md-6 chiếm bao nhiêu bề ngang từ màn hình cỡ vừa trở lên?', N'Một nửa', N'Một phần ba', N'Toàn bộ', 'A'),
(7, N'Theo bài học, một giao diện nên có tối đa mấy màu chủ đạo?', N'10', N'7', N'3', 'C');
GO

INSERT INTO dbo.DangKyKhoaHoc (MaND, MaKH, NgayDangKy, HocPhiLucDK, TrangThai) VALUES
(4, 1, '2026-12-05', 0,      N'Đang học'),
(4, 2, '2026-12-10', 350000, N'Đang học'),
(5, 1, '2026-12-12', 0,      N'Hoàn thành'),
(5, 3, '2026-12-15', 250000, N'Đang học'),
(6, 2, '2026-12-18', 350000, N'Đang học'),
(6, 4, '2026-12-20', 0,      N'Đang học');
GO

INSERT INTO dbo.TienDoBaiHoc (MaND, MaBH, GiayDaXem, LanCapNhat, DiemCaoNhat, NgayQua) VALUES
(4, 1, 48, '2026-12-08', 100, '2026-12-08'),
(5, 1, 48, '2026-12-14', 100, '2026-12-14'),
(5, 2, 48, '2026-12-17', 67,  '2026-12-17'),
(5, 3, 48, '2026-12-21', 100, '2026-12-21'),
(6, 4, 48, '2026-12-22', 67,  '2026-12-22');
GO

INSERT INTO dbo.DanhGia (MaND, MaKH, SoSao, NhanXet) VALUES
(4, 1, 5, N'Bài giảng dễ hiểu, ví dụ thực hành sát với đồ án môn học.'),
(5, 1, 5, N'Giảng viên hướng dẫn rất chi tiết phần kết nối SQL Server.'),
(5, 3, 4, N'Nội dung thực tế, áp dụng ngay được vào công việc.');
GO

-- =========================================================================
-- MẪU TRUY VẤN TÌM KIẾM TƯƠNG ĐỐI & BÁO CÁO THỐNG KÊ (PHỤC VỤ PHIẾU CHẤM)
-- =========================================================================

-- 1. Tìm kiếm tương đối theo từ khóa (Tên khóa học / Mô tả / Tên giảng viên)
-- SELECT kh.MaKH, kh.TenKH, dm.TenDM, gv.HoTen AS GiangVien, kh.TrinhDo, kh.HocPhi
-- FROM dbo.KhoaHoc kh
-- JOIN dbo.DanhMuc dm ON kh.MaDM = dm.MaDM
-- JOIN dbo.NguoiDung gv ON kh.MaGiangVien = gv.MaND
-- WHERE kh.TenKH LIKE N'%ASP%' OR kh.MoTaNgan LIKE N'%ASP%' OR gv.HoTen LIKE N'%ASP%';

-- 2. Thống kê số khóa học, tổng lượt đăng ký và doanh thu theo danh mục
-- SELECT dm.TenDM,
--        COUNT(DISTINCT kh.MaKH) AS SoKhoaHoc,
--        COUNT(dk.MaDK)          AS TongLuotDangKy,
--        ISNULL(SUM(dk.HocPhiLucDK), 0) AS TongDoanhThu
-- FROM dbo.DanhMuc dm
-- LEFT JOIN dbo.KhoaHoc kh ON dm.MaDM = kh.MaDM
-- LEFT JOIN dbo.DangKyKhoaHoc dk ON kh.MaKH = dk.MaKH AND dk.TrangThai <> N'Đã hủy'
-- GROUP BY dm.TenDM;

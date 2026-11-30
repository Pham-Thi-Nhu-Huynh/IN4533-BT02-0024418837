# IN4533 - Bài tập 02: EduHub mini
## Thông tin sinh viên

- Họ và tên: Phạm Thị Như Huỳnh
- MSSV: 0024418837
- Học phần: Lập trình Back End

## 1.1. Cài đặt PostgreSQL và kết nối
### a. Phương pháp cài đặt

Sử dụng phương pháp cài đặt trực tiếp (Native Installation) trên hệ điều hành Windows, không sử dụng Docker hoặc dịch vụ cơ sở dữ liệu trực tuyến.

Các bước thực hiện:

1. Truy cập trang tải PostgreSQL chính thức: https://www.postgresql.org/download/windows/
2. Tải bộ cài đặt PostgreSQL dành cho Windows (EDB Installer).
3. Chạy tệp cài đặt với quyền phù hợp và thực hiện theo hướng dẫn của trình cài đặt.
4. Chọn các thành phần cần thiết, bao gồm PostgreSQL Server, pgAdmin 4 và các công cụ hỗ trợ.
5. Thiết lập mật khẩu cho tài khoản quản trị `postgres`.
6. Giữ cổng kết nối mặc định `5432` và hoàn tất quá trình cài đặt.
7. Mở pgAdmin 4 để quản lý và kết nối đến PostgreSQL Server vừa cài đặt.

### b. Thông tin môi trường

- Hệ điều hành: Windows.
- Phương pháp: Cài đặt trực tiếp trên máy tính.
- Hệ quản trị cơ sở dữ liệu: PostgreSQL 19.
- Công cụ quản lý: pgAdmin 4.
- Host: localhost.
- Port: 5432.
- Tài khoản kết nối: postgres.

### c. Kết quả kết nối

Sử dụng pgAdmin 4 kết nối thành công đến PostgreSQL 19 trên máy tính cá nhân. Sau khi kết nối, tạo cơ sở dữ liệu có tên `eduhub` để thực hiện các yêu cầu tiếp theo của bài tập.

Ảnh minh chứng kết nối thành công:

![Kết nối PostgreSQL thành công](docs/images/postgresql-connection.png)

## Kết quả truy vấn SQL (mục 1.4)
### a. Danh sách thành viên và khóa học có đăng ký confirmed

Kết quả trả về 2 phiếu đăng ký có trạng thái confirmed,
được sắp xếp theo họ tên thành viên.

![Kết quả truy vấn a](docs/images/query-a.png)

### b. Số phiếu đăng ký của từng khóa học

Kết quả hiển thị đầy đủ 3 khóa học, kể cả khóa học
chưa có phiếu đăng ký nào.

![Kết quả truy vấn b](docs/images/query-b.png)

### c. Các thành viên chưa đăng ký khóa học nào

Kết quả trả về thành viên Lê Văn C (ID = 4)
chưa đăng ký khóa học nào.

![Kết quả truy vấn c](docs/images/query-c.png)

Lưu ý: Các kết quả trên được thực hiện trên dữ liệu mẫu
ban đầu, trước khi kiểm thử endpoint POST.

## Hướng dẫn khởi tạo cơ sở dữ liệu

1. Mở pgAdmin 4 và kết nối PostgreSQL.
2. Tạo cơ sở dữ liệu mới có tên eduhub.
3. Mở Query Tool của cơ sở dữ liệu eduhub.
4. Chạy lần lượt ba tệp SQL theo thứ tự:

| Tệp SQL | Chức năng |
|---|---|
| sql/01-schema.sql | Tạo bảng và các ràng buộc |
| sql/02-seed.sql | Thêm dữ liệu mẫu |
| sql/03-queries.sql | Thực hiện ba truy vấn theo yêu cầu |

Các tệp khởi tạo được chạy trên cơ sở dữ liệu mới, chưa có bảng và dữ liệu.


## Hướng dẫn cài đặt và chạy API
### a. Công nghệ sử dụng

- ASP.NET Core Minimal API.
- .NET SDK 10.0.
- Ngôn ngữ lập trình C#.
- Npgsql 11.0.0.
- PostgreSQL 19.

### b. Khôi phục thư viện

Mở Terminal tại thư mục gốc của bài tập và thực hiện:

```powershell
cd src
dotnet restore
```

### c. Cấu hình kết nối PostgreSQL

Sử dụng User Secrets để lưu chuỗi kết nối bên ngoài mã nguồn.

```powershell
dotnet user-secrets init
```

```powershell
dotnet user-secrets set "ConnectionStrings:EduHub" "Host=localhost;Port=5432;Database=eduhub;Username=postgres;Password=MAT_KHAU_CUA_BAN"
```

Thay MAT_KHAU_CUA_BAN bằng mật khẩu PostgreSQL trên máy thực hiện.

Không lưu mật khẩu thật trong mã nguồn hoặc đưa lên GitHub.

### d. Chạy chương trình

```powershell
dotnet build
dotnet run --urls "http://localhost:5000"
```

API hoạt động tại địa chỉ http://localhost:5000 trong môi trường Development.

## Thiết kế và kiểm thử REST API

- Tài liệu thiết kế API: [api.md](docs/api.md).
- Các lệnh curl và kết quả kiểm thử: [requests.md](docs/requests.md).
- Mã nguồn chương trình: [Program.cs](src/Program.cs).

Mở một Terminal Command Prompt (CMD) khác trong khi API đang chạy, sau đó thực hiện các lệnh curl trong tệp requests.md.

### Kết quả kiểm thử thực tế

| Chức năng | Mã HTTP | Kết quả |
|---|---|---|
| Xem danh sách đăng ký | 200 OK | Thành công |
| Tạo đăng ký | 201 Created | Thành công |
| Kiểm tra đăng ký trùng | 409 Conflict | Thành công |

Thực hiện POST trên dữ liệu mẫu ban đầu để nhận kết quả 201 Created. Gửi lại cùng yêu cầu sẽ nhận kết quả 409 Conflict.

### Phạm vi cài đặt

Bài tập đã thiết kế đầy đủ bốn chức năng REST API và cài đặt hai endpoint theo yêu cầu mục 3.2:

- GET: Xem danh sách đăng ký của một khóa học.
- POST: Tạo phiếu đăng ký mới.

Hai chức năng xác nhận và hủy đăng ký bằng PATCH được trình bày ở mức thiết kế, chưa cài đặt trong chương trình.

Các câu truy vấn SQL sử dụng tham số để tránh nối chuỗi trực tiếp vào câu lệnh SQL.


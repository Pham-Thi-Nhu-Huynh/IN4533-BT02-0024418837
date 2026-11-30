# Kiểm thử REST API - EduHub mini
## 3.1. Các lệnh curl

Địa chỉ API: http://localhost:5000

Các lệnh dưới đây sử dụng cú pháp Command Prompt (CMD) trên Windows.

### 1. Xem danh sách đăng ký của một khóa học

```bash
curl.exe -i http://localhost:5000/api/v1/courses/2/registrations
```

Mã trạng thái dự kiến: 200 OK.

### 2. Tạo đăng ký

```bash
curl.exe -i -X POST http://localhost:5000/api/v1/courses/2/registrations -H "Content-Type: application/json" -d "{\"memberId\":4}"
```

Mã trạng thái dự kiến: 201 Created.

### 3. Xác nhận đăng ký

```bash
curl.exe -i -X PATCH http://localhost:5000/api/v1/registrations/7 -H "Content-Type: application/json" -d "{\"status\":\"confirmed\"}"
```

Mã trạng thái dự kiến: 200 OK.

### 4. Hủy đăng ký

```bash
curl.exe -i -X PATCH http://localhost:5000/api/v1/registrations/7 -H "Content-Type: application/json" -d "{\"status\":\"cancelled\"}"
```

Mã trạng thái dự kiến: 200 OK.

### 5. Kiểm tra lỗi trùng đăng ký

```bash
curl.exe -i -X POST http://localhost:5000/api/v1/courses/2/registrations -H "Content-Type: application/json" -d "{\"memberId\":4}"
```

Mã trạng thái dự kiến: 409 Conflict.


Lưu ý: Thực hiện lệnh kiểm tra trùng đăng ký sau khi đã tạo đăng ký thành công. ID 7 là ID phiếu đăng ký mới dự kiến, cần thay bằng ID thực tế nếu khác.


## 3.2. Kết quả kiểm thử thực tế

| Nội dung kiểm thử | Mã dự kiến | Mã thực tế | Kết quả |
|---|---|---|---|
| Xem danh sách đăng ký | 200 OK | 200 OK | Đạt |
| Tạo đăng ký | 201 Created | 201 Created | Đạt |
| Tạo đăng ký trùng | 409 Conflict | 409 Conflict | Đạt |
| Xác nhận đăng ký | 200 OK | Chưa kiểm thử | Chưa cài đặt |
| Hủy đăng ký | 200 OK | Chưa kiểm thử | Chưa cài đặt |

### Ảnh minh chứng

**1. Xem danh sách đăng ký - GET**

![GET - 200 OK](images/api-get.png)

**2. Tạo đăng ký - POST**

![POST - 201 Created](images/api-post.png)

**3. Kiểm tra lỗi trùng đăng ký**

![POST - 409 Conflict](images/api-post-conflict.png)

### Kiểm tra cơ sở dữ liệu

Sau khi tạo đăng ký thành công, bảng registrations có 7 phiếu đăng ký. Phiếu mới có id = 7, member_id = 4, course_id = 2 và status = pending.

Khi gửi lại yêu cầu đăng ký trùng, API trả về 409 Conflict và không tạo thêm phiếu đăng ký.


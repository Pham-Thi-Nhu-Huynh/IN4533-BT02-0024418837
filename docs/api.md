# Thiết kế REST API - EduHub mini
## 2.1. Bảng thiết kế REST API

| Chức năng | Method | URI | Mã thành công | Các mã lỗi có thể gặp |
|---|---|---|---|---|
| Xem danh sách đăng ký của một khóa học | GET | /api/v1/courses/{courseId}/registrations | 200 OK | 404 Not Found |
| Tạo đăng ký | POST | /api/v1/courses/{courseId}/registrations | 201 Created | 400 Bad Request, 404 Not Found, 409 Conflict |
| Xác nhận đăng ký | PATCH | /api/v1/registrations/{registrationId} | 200 OK | 400 Bad Request, 404 Not Found |
| Hủy đăng ký | PATCH | /api/v1/registrations/{registrationId} | 200 OK | 400 Bad Request, 404 Not Found |

### Giải thích thiết kế

- GET: Lấy danh sách đăng ký của một khóa học.
- POST: Tạo phiếu đăng ký mới với trạng thái mặc định là pending.
- PATCH: Cập nhật trạng thái của phiếu đăng ký.
  - Xác nhận đăng ký: cập nhật status thành confirmed.
  - Hủy đăng ký: cập nhật status thành cancelled.
- URI sử dụng danh từ số nhiều (courses, registrations), không chứa động từ.
- courseId là mã khóa học, registrationId là mã phiếu đăng ký.



## 2.2. JSON request và response mẫu
### a. Request - Tạo đăng ký

POST /api/v1/courses/2/registrations

Content-Type: application/json

```json
{
    "memberId": 4
}
```

### b. Response thành công

201 Created

Content-Type: application/json

```json
{
    "id": 7,
    "memberId": 4,
    "courseId": 2,
    "status": "pending"
}
```

### c. Response lỗi trùng đăng ký

409 Conflict

Content-Type: application/problem+json

```json
{
    "type": "about:blank",
    "title": "Conflict",
    "status": 409,
    "detail": "Thành viên có ID 4 đã đăng ký khóa học có ID 2."
}
```

Response lỗi được trình bày theo định dạng Problem Details (RFC 9457).
Lỗi 409 xảy ra khi thành viên đăng ký lại một khóa học đã đăng ký,
vi phạm ràng buộc UNIQUE (member_id, course_id).


## Phạm vi cài đặt API

Theo yêu cầu mục 3.2, bài tập đã cài đặt hai endpoint bằng ASP.NET Core Minimal API kết nối PostgreSQL:

- GET: Xem danh sách đăng ký của một khóa học.
- POST: Tạo phiếu đăng ký mới.

Hai chức năng xác nhận và hủy đăng ký bằng PATCH được trình bày ở mức thiết kế, chưa triển khai trong mã nguồn.


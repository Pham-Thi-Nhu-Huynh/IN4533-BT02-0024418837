-- sql/02-seed.sql

INSERT INTO members (full_name, email)
VALUES
    ('Phạm Thị Như Huỳnh', 'nhu.huynh@example.com'),
    ('Nguyễn Văn A', 'nguyenvana@example.com'),
    ('Trần Thị B', 'tranthib@example.com'),
    ('Lê Văn C', 'levanc@example.com');

INSERT INTO courses (title, capacity)
VALUES
    ('Lập trình căn bản', 40),
    ('Cơ sở dữ liệu', 35),
    ('Lập trình Back End', 45);

INSERT INTO registrations (member_id, course_id, status)
VALUES
    (1, 1, 'confirmed'),
    (1, 2, 'confirmed'),
    (2, 1, 'pending'),
    (2, 2, 'cancelled'),
    (3, 1, 'cancelled'),
    (3, 2, 'pending');

    
-- sql/01-schema.sql

CREATE TABLE members (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE courses (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    title VARCHAR(150) NOT NULL,
    capacity INT NOT NULL
);

CREATE TABLE registrations (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    member_id INT NOT NULL,
    course_id INT NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'pending',

    CONSTRAINT fk_registrations_members
        FOREIGN KEY (member_id)
        REFERENCES members(id),

    CONSTRAINT fk_registrations_courses
        FOREIGN KEY (course_id)
        REFERENCES courses(id),

    CONSTRAINT uq_member_course
        UNIQUE (member_id, course_id),

    CONSTRAINT chk_registration_status
        CHECK (status IN ('pending', 'confirmed', 'cancelled'))
);



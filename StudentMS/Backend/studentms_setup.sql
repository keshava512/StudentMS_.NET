-- ============================================================
-- StudentMS — MySQL Database Setup Script
-- Run this manually OR let EF Core handle it via EnsureCreated()
-- ============================================================

CREATE DATABASE IF NOT EXISTS StudentMS CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE StudentMS;

-- ── Students ──────────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS Students (
    Id       INT AUTO_INCREMENT PRIMARY KEY,
    Name     VARCHAR(100) NOT NULL,
    Email    VARCHAR(150) NOT NULL,
    Phone    VARCHAR(15)  NULL,
    DOB      DATE         NULL,
    CONSTRAINT UQ_Students_Email UNIQUE (Email)
);

-- ── Courses ───────────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS Courses (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    CourseName  VARCHAR(150) NOT NULL,
    Duration    INT          NOT NULL CHECK (Duration > 0),
    Fees        DECIMAL(10,2) NOT NULL CHECK (Fees > 0)
);

-- ── Enrollments ───────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS Enrollments (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    StudentId   INT NOT NULL,
    CourseId    INT NOT NULL,
    EnrolledOn  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT UQ_Enrollment UNIQUE (StudentId, CourseId),
    CONSTRAINT FK_Enrollment_Student FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Enrollment_Course  FOREIGN KEY (CourseId)  REFERENCES Courses(Id)  ON DELETE CASCADE
);

-- ── Sample Seed Data (optional) ───────────────────────────────────
INSERT IGNORE INTO Students (Name, Email, Phone, DOB) VALUES
  ('Rahul Sharma',   'rahul@example.com',   '9876543210', '2000-04-15'),
  ('Priya Patel',    'priya@example.com',   '9123456780', '2001-07-22'),
  ('Arun Kumar',     'arun@example.com',    NULL,          '1999-12-01'),
  ('Sneha Reddy',    'sneha@example.com',   '9988776655', '2002-03-10');

INSERT IGNORE INTO Courses (CourseName, Duration, Fees) VALUES
  ('Full Stack Development', 6,  45000),
  ('Data Science & ML',      8,  60000),
  ('Cloud DevOps',           4,  35000),
  ('UI/UX Design',           3,  25000);

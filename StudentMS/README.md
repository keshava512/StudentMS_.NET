# 📘 Student Management System — Setup Guide

## Tech Stack
- **Backend**: ASP.NET Core 8 Web API + Entity Framework Core + Pomelo MySQL
- **Database**: MySQL 8.x
- **Frontend**: Single-page HTML/CSS/JS (no framework required)

---

## 📁 Project Structure

```
StudentMS/
├── Backend/
│   ├── Controllers/
│   │   ├── StudentsController.cs
│   │   ├── CoursesController.cs
│   │   └── EnrollmentsController.cs
│   ├── Services/
│   │   ├── StudentService.cs
│   │   ├── CourseService.cs
│   │   └── EnrollmentService.cs
│   ├── Models/
│   │   └── Models.cs          (Student, Course, Enrollment)
│   ├── DTOs/
│   │   └── DTOs.cs            (Request/Response + ApiResponse<T>)
│   ├── Data/
│   │   └── AppDbContext.cs    (EF Core context with constraints)
│   ├── Middleware/
│   │   └── ExceptionMiddleware.cs
│   ├── Program.cs
│   ├── appsettings.json
│   └── studentms_setup.sql
└── Frontend/
    └── index.html             (Full SPA — no build step needed)
```

---

## ⚙️ Backend Setup

### 1. Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- MySQL Server 8.x running locally

### 2. Configure MySQL
Edit `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=StudentMS;User=root;Password=YOUR_PASSWORD;"
}
```

### 3. Create Database (Option A — Manual SQL)
```bash
mysql -u root -p < studentms_setup.sql
```

### 4. Create Database (Option B — EF Auto-Create)
EF Core's `EnsureCreated()` in `Program.cs` will auto-create tables on first run.

### 5. Install packages & run
```bash
cd Backend
dotnet restore
dotnet run
```
API runs at: `http://localhost:5000`
Swagger UI:  `http://localhost:5000/swagger`

---

## 🌐 Frontend Setup

Simply open `Frontend/index.html` in any browser.

> **Important**: Make sure the `API` constant at the top of `index.html` matches your backend URL:
> ```js
> const API = 'http://localhost:5000/api';
> ```

---

## 📡 API Reference

### Students
| Method | Route               | Description          |
|--------|---------------------|----------------------|
| GET    | /api/students       | Get all students     |
| GET    | /api/students/{id}  | Get student by ID    |
| POST   | /api/students       | Create student       |
| PUT    | /api/students/{id}  | Update student       |
| DELETE | /api/students/{id}  | Delete student       |

### Courses
| Method | Route              | Description        |
|--------|--------------------|--------------------|
| GET    | /api/courses       | Get all courses    |
| GET    | /api/courses/{id}  | Get course by ID   |
| POST   | /api/courses       | Create course      |
| PUT    | /api/courses/{id}  | Update course      |
| DELETE | /api/courses/{id}  | Delete course      |

### Enrollments
| Method | Route                            | Description              |
|--------|----------------------------------|--------------------------|
| GET    | /api/enrollments                 | Get all enrollments      |
| GET    | /api/enrollments/student/{id}    | Enrollments by student   |
| GET    | /api/enrollments/course/{id}     | Enrollments by course    |
| POST   | /api/enrollments                 | Create enrollment        |
| DELETE | /api/enrollments/{id}            | Remove enrollment        |

---

## ✅ Validation Rules Implemented

### Students
- Name: required, min 2 chars (frontend + backend)
- Email: valid format + **unique constraint** (DB + service layer)
- Phone: 7–15 digits (optional)

### Courses
- CourseName: required, min 2 chars, unique
- Duration: 1–60 months
- Fees: > 0

### Enrollments
- StudentId must exist
- CourseId must exist
- **No duplicate enrollments** (DB unique constraint + service check)

---

## ⚠️ Edge Cases Handled

| Scenario | Behavior |
|----------|----------|
| Duplicate student email | 400 Bad Request with message |
| Update non-existing student | 404 Not Found |
| Delete student with enrollments | Cascade delete (enrollments auto-removed) |
| Duplicate enrollment | 400 Bad Request with message |
| Invalid StudentId in enrollment | 400 Bad Request |
| Delete non-existing record | 404 Not Found |
| Server exception | 500 with generic message (no stack trace) |

---

## 🧪 Test Checklist

### Positive Cases
- [ ] Add student → appears in list
- [ ] Edit student → changes saved
- [ ] Add course → appears in list
- [ ] Enroll student → shows in enrollments
- [ ] Delete enrollment → removed

### Negative Cases
- [ ] Submit empty student form → validation errors shown
- [ ] Duplicate email → error toast shown
- [ ] Enroll same student+course twice → error toast shown
- [ ] Delete non-existent ID via API → 404 response

---

## 🏗️ Architecture Decisions

- **Service layer**: All business logic in `*Service.cs` — controllers just route
- **DTOs**: Separate Create/Update/Response DTOs prevent over-posting
- **ApiResponse<T>**: Consistent `{ success, message, data }` shape for all responses
- **EF Cascade Delete**: Student/Course deletion automatically cleans up enrollments
- **Global middleware**: Unhandled exceptions caught; client never sees stack traces
- **CORS AllowAll**: For development — restrict in production

# ?? Library Management API

A complete **ASP.NET Core 8 Web API** project for managing a library system.  
It supports **user authentication**, **book management**, and **borrowing system** with **caching**, **pagination**, and **JWT authentication**.

---

## ?? Features

? User authentication using **ASP.NET Identity + JWT**  
? CRUD operations for books  
? Borrow & return system for users  
? Role-based authorization (Admin / User)  
? Pagination, filtering, and sorting for books  
? MemoryCache for better performance  
? Swagger UI with JWT support  
? Unit & integration test ready structure  

---

## ?? Technologies Used

- **ASP.NET Core 8 Web API**
- **Entity Framework Core**
- **SQL Server**
- **ASP.NET Identity**
- **AutoMapper**
- **JWT Authentication**
- **Swagger / OpenAPI**
- **xUnit**, **Moq**, and **FluentAssertions** (for testing)

---

## ?? Setup Instructions

### 1. Clone the Project
```bash
git clone https://github.com/mohamedgomaa12456/
cd LibrarySystemDexef
```

### 2. Configure the Database
Update the connection string inside **`appsettings.json`**:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=LibraryDexefDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3. Apply Database Migrations
Run the following commands in the terminal:
```bash
dotnet ef database update
```

This will create all necessary tables including:
- **AspNetUsers**, **AspNetRoles**, **Books**, **BorrowedBooks**, etc.

---

## ?? Authentication Setup

When the application starts, a default **Admin** user and roles are created automatically:

| Role | Email | Password |
|------|--------|-----------|
| Admin | admin@email.com | Admin@123 |

You can use these credentials to log in and access admin-only endpoints (like adding or deleting books).

---

## ?? API Endpoints Overview

### ?? AuthController
| Method | Endpoint | Description |
|--------|-----------|-------------|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Log in and get JWT token |

---

### ?? BooksController
| Method | Endpoint | Description | Authorization |
|--------|-----------|-------------|----------------|
| GET | `/api/books` | Get all books (filter, paginate, sort) | Public |
| GET | `/api/books/{id}` | Get a book by ID | Public |
| POST | `/api/books` | Add a new book | Admin only |
| PUT | `/api/books/{id}` | Update a book | Admin only |
| DELETE | `/api/books/{id}` | Delete a book | Admin only |

---

### ?? BorrowController
| Method | Endpoint | Description | Authorization |
|--------|-----------|-------------|----------------|
| GET | `/api/borrow/my` | View borrowed books for logged-in user | User |
| POST | `/api/borrow/borrow/{bookId}` | Borrow a book | User |
| POST | `/api/borrow/return/{bookId}` | Return a borrowed book | User |

---

## ? Performance Optimization

- **Caching**: GET `/api/books` uses `MemoryCache` to store and reuse results for 5 minutes.  
- **Indexes**: Added on `Book.Title` and `Book.Author` to improve search speed.  
- **AsNoTracking()** used for read-only queries to improve EF performance.

---

## ?? Testing

### Unit Tests
Located under:
```
LibrarySystemDexef.Tests/Services/
```

- `BorrowServiceTests.cs`: Tests borrowing & returning logic.  
- `BookServiceTests.cs`: (Planned) To cover book service operations.

### Integration Tests
Planned using **InMemoryDatabase** to test API endpoints directly.

---

## ?? Swagger Documentation

Swagger is enabled by default.  
To view it, run the project and open:

http://localhost:5248/swagger/index.html

You can log in using the admin account, copy the JWT token,  
and click **Authorize** in Swagger UI to test secured endpoints.

---

## ????? Author

**Mohamed Samy Maher Eldesoky**  
?? mohamed12456gomaa@gmail.com  
?? B.Sc. in Computer Science – Benha University  

---

## ?? Summary

? Fully functional Library API  
? Supports Authentication, Role Management, and Borrowing  
? Optimized with Caching and Pagination  
?? Next step: Add integration tests & complete book service unit tests  


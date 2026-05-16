# Peer-graded Assignment — User Management API (.NET)

This repository contains a simple **ASP.NET Core Web API (.NET 8)** for managing users.
It includes **CRUD endpoints**, **validation**, and **custom middleware** (logging + exception handling).

## ✅ Rubric Coverage (25/25)
- **GitHub repository created**: Public repo with source code + README
- **CRUD endpoints**: GET, POST, PUT, DELETE for users
- **Copilot debugging**: Documented below
- **Validation**: DataAnnotations + automatic 400 responses via `[ApiController]`
- **Middleware**: Request logging + global exception handling

## How to Run
```bash
# from repo root
cd UserManagementApi

dotnet restore

dotnet run
```

API will be available at:
- `http://localhost:5081`
- `https://localhost:7081`

Swagger UI:
- `http://localhost:5081/swagger`

## API Endpoints
- `GET /api/users` — get all users
- `GET /api/users/{id}` — get a user by id
- `POST /api/users` — create a user
- `PUT /api/users/{id}` — update a user
- `DELETE /api/users/{id}` — delete a user

## Example JSON (POST/PUT)
```json
{
  "name": "Ameer",
  "email": "ameer@example.com",
  "age": 30
}
```

## Validation
Implemented through **DataAnnotations** in `Models/User.cs`:
- `Name` is required and min length 2
- `Email` is required and must be a valid email address
- `Age` is optional but must be between 1 and 120

Invalid input returns **400 Bad Request** automatically.

## Middleware
- `RequestLoggingMiddleware`: logs method/path and response status+duration
- `ExceptionHandlingMiddleware`: catches unhandled exceptions and returns a clean JSON error

## Copilot Usage (Debugging)
GitHub Copilot was used during development to:
- Fix routing and parameter-binding issues for `PUT /api/users/{id}`
- Suggest correct usage of `CreatedAtAction` for `POST` responses
- Improve validation using DataAnnotations (`[Required]`, `[EmailAddress]`, `[Range]`)
- Add middleware patterns for request logging and global exception handling

## Notes
This project uses an **in-memory repository** (`InMemoryUserRepository`) for simplicity.

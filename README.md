# User Management API

The **User Management API** is a .NET Web API project that provides endpoints to create, update, retrieve, and delete users. It follows a clean layered structure, making it easy to extend and maintain.

---

## 🚀 Features

- Create new users
- Retrieve all users or a single user
- Update user details
- Delete users
- Validation for required fields
- Entity Framework Core-based persistence
- Simple, clean architecture suitable for demos and learning

---

## 🏗 Project Structure
```plaintext
/UserManagementAPI
│
├── Controllers/
│   └── UsersController.cs      # API endpoints for user operations
│
├── Models/
│   └── User.cs                  # Entity model for User
│
├── Data/
│   └── AppDbContext.cs          # EF Core DbContext
│
├── Services/                    # (optional depending on architecture)
│   └── UserService.cs           # Business logic layer
│
├── Program.cs                   # Application entrypoint + DI setup
├── appsettings.json             # App configuration
└── README.md                    # Project documentation
```

---

## 🛠 Development Process

This project was built following modern .NET Web API practices:

1. Initialized a new .NET Web API project
2. Added EF Core and configured `AppDbContext`
3. Created the `User` model and added validation
4. Implemented REST endpoints in `UsersController`
5. Added basic error handling and validation responses
6. Tested using tools like `curl`, Postman, and Swagger

---

## 🤖 Use of AI Assistance

ChatGPT (AI assistant) was used during:

- Project setup
- Code scaffolding and explanations
- Git/GitHub configuration
- Writing the initial version of this README

All code was reviewed and adapted manually for correctness.

---

## ▶️ Running the Application

Run the API:
```bash
dotnet run
```

Navigate to: `http://localhost:5299/swagger` to test the endpoints.
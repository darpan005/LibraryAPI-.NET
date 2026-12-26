# 📚 Folio Library — Library Management System

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)

A full-stack Library Management System built with **ASP.NET Core Web API (.NET 10)**, Entity Framework Core, and JavaScript.

Folio Library provides a web-based interface for managing books, borrowing and returning books, tracking loans, and managing user access through JWT authentication and role-based authorization.

---

## 🚀 Features

### 🔐 Authentication & Authorization
- User registration and login
- JWT-based authentication
- Role-based authorization
- BCrypt password hashing
- Administrator account creation

### 📖 Book Management
- Add new books
- View all available books
- Search books by title or author
- Update book details
- Delete books without loan history
- Track total and available copies

### 📋 Loan Management
- Borrow available books
- Calculate due dates automatically
- Return borrowed books
- View loan history
- Filter active loans
- Automatically update book availability
- Prevent borrowing when no copies are available

### 🌐 Web Interface
- Integrated frontend served by ASP.NET Core
- Book catalog and search
- User login and registration
- Administrator book management
- Loan management dashboard

### ☁️ Deployment
- Docker support
- Render deployment configuration
- PostgreSQL support
- Automatic PostgreSQL migrations when enabled
- Application health check endpoint

---

## 🛠️ Tech Stack

| Technology | Purpose |
|------------|---------|
| C# | Programming language |
| ASP.NET Core Web API | Backend development |
| .NET 10 | Application framework |
| Entity Framework Core | Object-relational mapping |
| SQL Server | Default database |
| PostgreSQL | Alternative database and cloud deployment |
| JWT | Authentication |
| BCrypt.Net | Password hashing |
| HTML5 | Frontend structure |
| CSS3 | User interface styling |
| JavaScript | Frontend functionality |
| Docker | Containerization |
| Render | Cloud deployment |

---

## 👥 User Roles & Permissions

| Feature | Guest | Member | Admin |
|---------|:-----:|:------:|:-----:|
| View Books | ✅ | ✅ | ✅ |
| Search Books | ✅ | ✅ | ✅ |
| Borrow Books | ❌ | ✅ | ✅ |
| Add Books | ❌ | ❌ | ✅ |
| Update Books | ❌ | ❌ | ✅ |
| Delete Books | ❌ | ❌ | ✅ |
| View All Loans | ❌ | ❌ | ✅ |
| Return Books | ❌ | ❌ | ✅ |
| Create Admin Accounts | ❌ | ❌ | ✅ |

---

## 📂 Project Structure

```text
Library-Api/
│
├── LibraryApi/
│   │
│   ├── Controllers/
│   │   ├── AdminUsersController.cs
│   │   ├── AuthController.cs
│   │   ├── BookCntroller.cs
│   │   └── LoansController.cs
│   │
│   ├── DTOs/
│   │   ├── AuthDtos.cs
│   │   ├── BookDtos.cs
│   │   └── LoanDtos.cs
│   │
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   ├── PostgresAppDbContext.cs
│   │   └── PostgresDesignTimeFactory.cs
│   │
│   ├── Models/
│   │   ├── Book.cs
│   │   ├── User.cs
│   │   └── Loan.cs
│   │
│   ├── Services/
│   │   ├── AuthService.cs
│   │   └── IAuthService.cs
│   │
│   ├── Migrations/
│   │   └── Postgres/
│   │
│   ├── wwwroot/
│   │   ├── index.html
│   │   ├── styles.css
│   │   └── app.js
│   │
│   ├── Properties/
│   ├── Dockerfile
│   ├── Program.cs
│   ├── appsettings.json
│   └── LibraryApi.csproj
│
├── render.yaml
├── .gitignore
└── README.md
```

---

## ⚙️ Getting Started

### Prerequisites

Make sure you have the following installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or PostgreSQL
- [Git](https://git-scm.com/)
- Visual Studio or Visual Studio Code
- Entity Framework Core CLI

### 1. Clone the Repository

```bash
git clone https://github.com/darpan005/Library-Api.git
```

### 2. Navigate to the Project

```bash
cd Library-Api/LibraryApi
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Configure the Database

Create an `appsettings.Local.json` file inside the `LibraryApi` directory for local development.

```json
{
  "DatabaseProvider": "SqlServer",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "REPLACE_WITH_A_RANDOM_SECRET_OF_AT_LEAST_32_CHARACTERS",
    "Issuer": "LibraryApi",
    "Audience": "LibraryClient"
  }
}
```

Update the connection string according to your SQL Server instance and replace the JWT key with a randomly generated secret.

> Never commit database credentials, JWT secrets, or local configuration files containing sensitive information.

### 5. Install Entity Framework CLI

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

### 6. Apply Database Migrations

Using PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"

dotnet ef database update --context AppDbContext
```

### 7. Run the Application

```bash
dotnet run --launch-profile http
```

Open the following URL in your browser:

```text
http://localhost:5108
```

For HTTPS:

```bash
dotnet run --launch-profile https
```

```text
https://localhost:7043
```

Register a new account to get started as a member. Administrator features require an account with the `Admin` role.

---

## 📡 API Endpoints

### 🔑 Authentication

| Method | Endpoint | Description | Access |
|--------|----------|-------------|--------|
| POST | `/api/auth/register` | Register a new user | Public |
| POST | `/api/auth/login` | Login and generate JWT token | Public |

### 📚 Books

| Method | Endpoint | Description | Access |
|--------|----------|-------------|--------|
| GET | `/api/book` | Get all books | Public |
| GET | `/api/book/{id}` | Get book by ID | Public |
| GET | `/api/book?search=term` | Search by title or author | Public |
| POST | `/api/book` | Create a new book | Admin |
| PUT | `/api/book/{id}` | Update book details | Admin |
| DELETE | `/api/book/{id}` | Delete a book | Admin |
| POST | `/api/book/borrow/{id}` | Borrow a book | Member / Admin |

### 📋 Loans

| Method | Endpoint | Description | Access |
|--------|----------|-------------|--------|
| GET | `/api/loans` | Get all loans | Admin |
| GET | `/api/loans?activeOnly=true` | Get active loans | Admin |
| POST | `/api/loans/{id}/return` | Return a borrowed book | Admin |

### 👑 Admin Management

| Method | Endpoint | Description | Access |
|--------|----------|-------------|--------|
| POST | `/api/admin/users` | Create an administrator | Admin |

### ❤️ Health Check

| Method | Endpoint | Description | Access |
|--------|----------|-------------|--------|
| GET | `/health` | Check application status | Public |

---

## 🧪 API Request Examples

### Register a User

**POST** `/api/auth/register`

```json
{
  "email": "member@example.com",
  "password": "Example@123"
}
```

### Login

**POST** `/api/auth/login`

```json
{
  "email": "member@example.com",
  "password": "Example@123"
}
```

**Example Response**

```json
{
  "token": "your_generated_jwt_token",
  "role": "Member"
}
```

### Add a New Book

**POST** `/api/book`

```json
{
  "title": "Atomic Habits",
  "author": "James Clear",
  "totalCopies": 10
}
```

### Update a Book

**PUT** `/api/book/1`

```json
{
  "title": "Atomic Habits",
  "author": "James Clear",
  "totalCopies": 15,
  "availableCopies": 12
}
```

### Search Books

**GET** `/api/book?search=Atomic`

### Borrow a Book

**POST** `/api/book/borrow/1`

```json
{
  "borrower": "Darpan",
  "days": 14
}
```

The borrowing period can range from 1 to 90 days. The default borrowing period is 14 days.

### Return a Book

**POST** `/api/loans/1/return`

Use the loan ID in the URL.

**Response**

```json
{
  "message": "Book returned."
}
```

---

## 🔒 JWT Authentication

Protected endpoints require a valid JWT token.

1. Register a user.
2. Login using the registered credentials.
3. Copy the JWT token from the login response.
4. Include the token in the authorization header.

```http
Authorization: Bearer YOUR_JWT_TOKEN
```

The API validates the token signature, issuer, audience, expiration time, and role permissions.

---

## 🗄️ Database Design

The application uses three main entities.

### Users

Stores user credentials and role information.

| Field | Description |
|-------|-------------|
| Id | Unique user identifier |
| Email | User email address |
| PasswordHash | BCrypt-hashed password |
| Role | Member or Admin |

### Books

Stores book information and inventory details.

| Field | Description |
|-------|-------------|
| Id | Unique book identifier |
| Title | Book title |
| Author | Author name |
| TotalCopies | Total number of copies |
| AvailableCopies | Copies available for borrowing |

### Loans

Stores borrowing and return records.

| Field | Description |
|-------|-------------|
| Id | Unique loan identifier |
| BookId | Reference to the borrowed book |
| Borrower | Borrower's name |
| BorrowedAt | Borrowing date and time |
| DueAt | Expected return date |
| ReturnedAt | Actual return date |

### Entity Relationship Diagram

```mermaid
erDiagram
    BOOKS ||--o{ LOANS : has

    BOOKS {
        int Id PK
        string Title
        string Author
        int TotalCopies
        int AvailableCopies
    }

    LOANS {
        int Id PK
        int BookId FK
        string Borrower
        datetime BorrowedAt
        datetime DueAt
        datetime ReturnedAt
    }

    USERS {
        int Id PK
        string Email
        string PasswordHash
        string Role
    }
```

---

## 🏗️ Application Architecture

```mermaid
flowchart TD
    A[Browser / API Client] --> B[ASP.NET Core Web API]
    B --> C[Authentication and Authorization]
    C --> D[Controllers]
    D --> E[Authentication Service]
    D --> F[Entity Framework Core]
    E --> F
    F --> G[(SQL Server)]
    F --> H[(PostgreSQL)]
```

The application follows a controller-based architecture with separate models, DTOs, authentication services, and database contexts.

---

## 📌 Business Rules

- A book can only be borrowed when copies are available.
- Borrowing a book decreases the available copy count.
- Returning a book increases the available copy count.
- A loan cannot be returned more than once.
- Available copies cannot exceed total copies.
- Books with loan history cannot be deleted.
- Book inventory updates must account for active loans.
- Only administrators can manage books and process returns.
- Borrowing and return operations use database transactions.

---

## 🐳 Docker & Cloud Deployment

The project includes a `Dockerfile` and `render.yaml` for containerized deployment on Render.

### Environment Variables

| Variable | Description |
|----------|-------------|
| `DatabaseProvider` | Set to `Postgres` for PostgreSQL |
| `ConnectionStrings__PostgresConnection` | PostgreSQL connection string |
| `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `DatabaseMigrate` | Enable automatic PostgreSQL migrations |
| `Jwt__Key` | Secret key for JWT signing |
| `Jwt__Issuer` | JWT issuer |
| `Jwt__Audience` | JWT audience |
| `BootstrapAdmin__Email` | Initial administrator email |
| `BootstrapAdmin__Password` | Initial administrator password |

### Deploy on Render

1. Fork or clone this repository.
2. Create a PostgreSQL database.
3. Connect the GitHub repository to Render.
4. Create a Blueprint using `render.yaml`.
5. Configure the PostgreSQL connection string.
6. Review the environment variables and deploy.
7. Verify the deployment using the `/health` endpoint.

When PostgreSQL migrations are enabled, the application can create the initial administrator account using the bootstrap environment variables.

The bootstrap administrator password must contain at least 12 characters.

### Health Check Response

```json
{
  "status": "ok"
}
```

For additional deployment instructions, see the [Render Deployment Guide](LibraryApi/README-Render.md).

---

## 🎯 Future Improvements

- [ ] Book categories and genres
- [ ] Book cover image uploads
- [ ] Overdue fine calculation
- [ ] Email reminders for due dates
- [ ] Member borrowing history
- [ ] Book reservation system
- [ ] Pagination and advanced filtering
- [ ] Dashboard analytics
- [ ] Swagger API documentation
- [ ] Unit and integration testing

---

## 🤝 Contributing

Contributions, suggestions, and improvements are welcome.

1. Fork the repository.
2. Create a new feature branch.

   ```bash
   git checkout -b feature/new-feature
   ```

3. Commit your changes.

   ```bash
   git commit -m "Add new feature"
   ```

4. Push your branch.

   ```bash
   git push origin feature/new-feature
   ```

5. Open a Pull Request.

---

## 👨‍💻 Author

**Darpan**

[![GitHub](https://img.shields.io/badge/GitHub-darpan005-181717?style=for-the-badge&logo=github)](https://github.com/darpan005)

---

## ⭐ Support

If you find this project useful, consider giving it a star on GitHub.

---

<div align="center">

**Built with ❤️ using ASP.NET Core and C#**

</div>

# 📚 Book Management API

A comprehensive RESTful API for managing books, authors, publishers, and their relationships. Built with ASP.NET Core and Entity Framework Core, featuring JWT authentication, role-based authorization, and a clean architecture with repository pattern and service layer.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat&logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Entity Framework](https://img.shields.io/badge/Entity_Framework-Core-512BD4?style=flat)](https://docs.microsoft.com/en-us/ef/core/)
[![JWT](https://img.shields.io/badge/JWT-Authentication-000000?style=flat&logo=json-web-tokens)](https://jwt.io/)
[![NUnit](https://img.shields.io/badge/Tests-NUnit-22B14C?style=flat)](https://nunit.org/)

---

## 🌟 Features

### 🔐 Authentication & Authorization
- **JWT Token-Based Authentication** with refresh token support
- **ASP.NET Core Identity** integration for user management
- Secure password hashing and validation
- Token expiration and refresh mechanism (6-month refresh token validity)

### 📖 Core Functionality
- **Book Management**: Full CRUD operations with search and filtering
- **Author Management**: Manage author information and relationships
- **Publisher Management**: Publisher CRUD with pagination and sorting
- **Book-Author Relationships**: Many-to-many relationship management
- **Advanced Querying**: Search by title, filter by publisher, pagination support

### 🏗️ Architecture & Patterns
- **Repository Pattern** for data access abstraction
- **Service Layer** for business logic separation
- **DTO Pattern** for clean API contracts
- **Dependency Injection** throughout the application
- **Async/Await** for optimal performance

### 🧪 Testing
- Comprehensive **NUnit** test suite
- Unit tests for controllers with mocking
- Integration tests with in-memory database
- Repository layer testing
- High code coverage

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) or later
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or any EF Core compatible database)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/ezzmasre/BookManagement.git
   cd BookManagement
   ```

2. **Configure the database connection**
   
   Update `appsettings.json` with your database connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=BookManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true"
     }
   }
   ```

3. **Configure JWT settings**
   
   Update JWT configuration in `appsettings.json`:
   ```json
   {
     "JWT": {
       "Secret": "YourSuperSecretKeyHere_MakeItLongAndComplex_AtLeast32Characters",
       "Issuer": "BookManagementAPI",
       "Audience": "BookManagementClient"
     }
   }
   ```

4. **Apply database migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the API**
   - API: `https://localhost:5001` or `http://localhost:5000`
   - Swagger UI: `https://localhost:5001/swagger`

---

## 📋 API Endpoints

### 🔐 Authentication

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/User/register` | Register new user | ❌ |
| POST | `/api/User/Login` | Login and get JWT token | ❌ |

### 📚 Books

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/Book` | Get all books | ❌ |
| GET | `/api/Book/{id}` | Get book by ID | ❌ |
| POST | `/api/Book` | Create new book | ❌ |
| PUT | `/api/Book/{id}` | Update book | ❌ |
| DELETE | `/api/Book/{id}` | Delete book | ❌ |
| GET | `/api/Book/search?title={title}` | Search books by title | ❌ |
| GET | `/api/Book/publisher/{publisherId}` | Get books by publisher | ❌ |

### ✍️ Authors

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/Author` | Get all authors | ❌ |
| GET | `/api/Author/{id}` | Get author by ID | ❌ |
| POST | `/api/Author` | Create new author | ❌ |
| PUT | `/api/Author/{id}` | Update author | ❌ |
| DELETE | `/api/Author/{id}` | Delete author | ❌ |

### 🏢 Publishers

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/Publisher?sort={sort}&pageNumber={page}&pageSize={size}` | Get all publishers with pagination | ✅ |
| GET | `/api/Publisher/{id}` | Get publisher by ID | ✅ |
| POST | `/api/Publisher` | Create new publisher | ✅ |
| PUT | `/api/Publisher/{id}` | Update publisher | ✅ |
| DELETE | `/api/Publisher/{id}` | Delete publisher | ✅ |

### 🔗 Book-Author Relationships

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/BookAuthor` | Get all book-author relationships | ❌ |
| GET | `/api/BookAuthor/{id}` | Get relationship by ID | ❌ |
| POST | `/api/BookAuthor` | Create book-author relationship | ❌ |
| DELETE | `/api/BookAuthor/{id}` | Delete relationship by ID | ❌ |
| DELETE | `/api/BookAuthor/book/{bookId}/author/{authorId}` | Delete specific relationship | ❌ |
| GET | `/api/BookAuthor/book/{bookId}/authors` | Get all authors for a book | ❌ |
| GET | `/api/BookAuthor/author/{authorId}/books` | Get all books by an author | ❌ |

---

## 📦 Project Structure

```
BookManagement/
├── Controllers/
│   ├── UserController.cs          # Authentication & user management
│   ├── BookController.cs          # Book operations
│   ├── AuthorController.cs        # Author operations
│   ├── PublisherController.cs     # Publisher operations
│   └── BookAuthorController.cs    # Book-Author relationships
├── Services/
│   ├── IBookService.cs
│   └── BookService.cs             # Business logic for books
├── Repositories/
│   ├── IAuthorRepository.cs
│   ├── AuthorServices.cs
│   ├── IPublisherRepository.cs
│   ├── PublisherService.cs
│   ├── IBookAuthorRepository.cs
│   └── BookAuthorService.cs
├── Models/
│   ├── AppUser.cs                 # Identity user model
│   ├── Book.cs
│   ├── Author.cs
│   ├── Publisher.cs
│   ├── Book_Author.cs             # Junction table
│   ├── RefreshToken.cs
│   └── AuthResult.cs
├── DTOs/
│   ├── AuthorDTOs.cs
│   ├── PublisherDTOs.cs
│   ├── BookDTOs.cs
│   └── UserDTOs.cs
├── Data/
│   └── DbContextApp.cs            # EF Core DbContext
└── Tests/
    ├── AuthorControllerTests.cs
    ├── AuthorServicesTests.cs
    ├── PublisherControllerTests.cs
    └── PublisherServiceTests.cs
```

---

## 🔑 Authentication Flow

### 1. Register a New User

```http
POST /api/User/register
Content-Type: application/json

{
  "userName": "john_doe",
  "email": "john@example.com",
  "password": "SecurePass123!"
}
```

**Response:**
```json
"User Created Successful"
```

### 2. Login

```http
POST /api/User/Login?email=john@example.com&password=SecurePass123!
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "550e8400-e29b-41d4-a716-446655440000-550e8400-e29b-41d4-a716-446655440001",
  "dateExpire": "2024-12-10T14:30:00Z"
}
```

### 3. Use the Token

Include the JWT token in the Authorization header for protected endpoints:

```http
GET /api/Publisher
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

---

## 📝 Example Requests

### Create a Book

```http
POST /api/Book
Content-Type: application/json

{
  "title": "Clean Code",
  "description": "A Handbook of Agile Software Craftsmanship",
  "publisherId": 1
}
```

### Create a Publisher

```http
POST /api/Publisher
Authorization: Bearer {your-jwt-token}
Content-Type: application/json

{
  "name": "O'Reilly Media"
}
```

### Link Book with Author

```http
POST /api/BookAuthor
Content-Type: application/json

{
  "bookId": 1,
  "authorId": 1
}
```

### Search Books

```http
GET /api/Book/search?title=Clean
```

### Get Publishers with Pagination

```http
GET /api/Publisher?sort=O'Reilly&pageNumber=1&pageSize=10
Authorization: Bearer {your-jwt-token}
```

---

## 🧪 Running Tests

The project includes comprehensive unit and integration tests using NUnit.

```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run tests with coverage
dotnet test /p:CollectCoverage=true
```

### Test Coverage

- ✅ Controller unit tests with mocking
- ✅ Service/Repository integration tests
- ✅ CRUD operations testing
- ✅ Authentication flow testing
- ✅ Error handling validation

---

## 🛠️ Technologies Used

- **ASP.NET Core 8.0** - Web API framework
- **Entity Framework Core** - ORM for database operations
- **ASP.NET Core Identity** - User authentication and authorization
- **JWT Bearer Authentication** - Secure token-based auth
- **SQL Server** - Primary database (configurable)
- **NUnit** - Testing framework
- **Moq** - Mocking framework for unit tests
- **Swagger/OpenAPI** - API documentation
- **In-Memory Database** - For integration testing

---

## 📊 Database Schema

```
┌─────────────┐
│   AppUser   │
└─────────────┘

┌──────────────┐       ┌─────────────┐       ┌──────────────┐
│  Publisher   │──1:N──│    Book     │──N:M──│    Author    │
└──────────────┘       └─────────────┘       └──────────────┘
                              │
                              │ (via)
                              │
                       ┌─────────────┐
                       │ Book_Author │
                       └─────────────┘

┌──────────────┐
│ RefreshToken │──N:1── AppUser
└──────────────┘
```

---

## 🔒 Security Features

- Password hashing using ASP.NET Core Identity
- JWT token-based authentication
- Refresh token mechanism for extended sessions
- Secure token validation with configurable parameters
- Role-based authorization ready
- Input validation on all endpoints
- SQL injection prevention through EF Core

---

## 🚧 Roadmap

- [ ] Add role-based authorization (Admin, User roles)
- [ ] Implement refresh token endpoint
- [ ] Add book categories/genres
- [ ] Implement book ratings and reviews
- [ ] Add file upload for book covers
- [ ] Email verification for user registration
- [ ] Password reset functionality
- [ ] API rate limiting
- [ ] Response caching
- [ ] Docker containerization
- [ ] CI/CD pipeline setup

---

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👨‍💻 Author

**Ezz Masre**

- GitHub: [@ezzmasre](https://github.com/ezzmasre)
- Instagram: [@ezzmasre1](https://instagram.com/ezzmasre1)

---

## 📞 Support

If you have any questions or need help, feel free to:
- Open an issue on GitHub
- Reach out via Instagram
- Submit a pull request with improvements

---

## ⭐ Show Your Support

If you found this project helpful, please give it a ⭐️!

---

<div align="center">
  <sub>Built with ❤️ by Ezz Masre</sub>
</div>

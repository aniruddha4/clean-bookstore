# Clean Architecture Bookstore API

A bookstore management API built with strict Clean Architecture principles, CQRS pattern using MediatR, and domain-driven design.

🌐 **Live Demo:** https://clean-bookstore-production.up.railway.app/scalar/v1  
💻 **GitHub:** https://github.com/aniruddha4/clean-bookstore

> **Testing:** Use Postman for endpoints requiring authentication or file upload. The Scalar UI works for read-only endpoints.

---

## Overview

This project demonstrates Clean Architecture in a real-world .NET application. The codebase is divided into four strict layers — Domain, Application, Infrastructure, and API — where each layer can only depend on the layer below it. Business rules live exclusively in the Domain layer and have zero knowledge of databases, HTTP, or any external concern. The CQRS pattern separates read operations (Queries) from write operations (Commands), each handled by a dedicated MediatR handler.

---

## High-Level Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        Presentation Layer                       │
│                       (Bookstore.API)                           │
│   ┌─────────────────┐  ┌──────────────────┐  ┌─────────────┐  │
│   │ AuthController  │  │ BooksController  │  │OrdersCtrl   │  │
│   └────────┬────────┘  └────────┬─────────┘  └──────┬──────┘  │
└────────────┼────────────────────┼───────────────────┼──────────┘
             │                    │ IMediator.Send()   │
             ▼                    ▼                    ▼
┌─────────────────────────────────────────────────────────────────┐
│                       Application Layer                         │
│                    (Bookstore.Application)                      │
│   ┌──────────────────────────────────────────────────────────┐  │
│   │                    MediatR Pipeline                      │  │
│   │  Commands                      Queries                   │  │
│   │  ┌──────────────────┐          ┌────────────────────┐   │  │
│   │  │ CreateBookCommand│          │ GetAllBooksQuery    │   │  │
│   │  │ UpdateBookCommand│          │ GetBookByIdQuery    │   │  │
│   │  │ DeleteBookCommand│          │ GetOrdersQuery      │   │  │
│   │  │ PlaceOrderCommand│          └────────────────────┘   │  │
│   │  └──────────────────┘                                    │  │
│   └──────────────────────────────────────────────────────────┘  │
│   Interfaces: IBookRepository, IOrderRepository                  │
└────────────────────────────┬────────────────────────────────────┘
                             │ Implements interfaces
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│                     Infrastructure Layer                        │
│                   (Bookstore.Infrastructure)                    │
│   ┌─────────────────────────────────────────────────────────┐  │
│   │  ApplicationDbContext (EF Core + Identity)              │  │
│   │  BookRepository    OrderRepository                      │  │
│   └─────────────────────────────────────────────────────────┘  │
└────────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
                ┌────────────────────────┐
                │   PostgreSQL (prod)    │
                │   SQLite (local dev)   │
                └────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                        Domain Layer                             │
│                      (Bookstore.Domain)                         │
│  ┌──────────┐  ┌──────────┐  ┌────────────┐  ┌─────────────┐  │
│  │   Book   │  │  Order   │  │ OrderItem  │  │ BaseEntity  │  │
│  │ (entity) │  │ (entity) │  │  (entity)  │  │ (abstract)  │  │
│  └──────────┘  └──────────┘  └────────────┘  └─────────────┘  │
│  ┌──────────────────┐  ┌─────────────────────────────────────┐  │
│  │  Domain Events   │  │         Result Pattern              │  │
│  │ BookCreatedEvent │  │ Result<T>.Success() / .Failure()    │  │
│  │ OrderPlacedEvent │  └─────────────────────────────────────┘  │
│  └──────────────────┘                                           │
└─────────────────────────────────────────────────────────────────┘
```

---

## CQRS Flow Diagram

```
HTTP Request         API Layer          Application Layer       Infrastructure
     │                   │                     │                      │
     │──POST /books──────►│                     │                      │
     │                   │──CreateBookCommand──►│                      │
     │                   │                     │──Validate command     │
     │                   │                     │──Book.Create()        │
     │                   │                     │  (domain logic)       │
     │                   │                     │──IBookRepository      │
     │                   │                     │  .AddAsync()─────────►│
     │                   │                     │                      │──INSERT Book
     │                   │                     │◄─────────────────────│
     │                   │◄──Result<BookDto>───│                      │
     │◄──201 Created──── │                     │                      │
     │                   │                     │                      │
     │──GET /books───────►│                     │                      │
     │                   │──GetAllBooksQuery───►│                      │
     │                   │                     │──IBookRepository      │
     │                   │                     │  .GetAllAsync()──────►│
     │                   │                     │                      │──SELECT Books
     │                   │                     │◄─────────────────────│
     │                   │◄──IEnumerable<BookDto>│                    │
     │◄──200 OK + books──│                     │                      │
```

---

## Project Structure

```
CleanBookstore/
├── Bookstore.Domain/                      # Core business layer (no dependencies)
│   ├── Common/
│   │   ├── BaseEntity.cs                  # Base class with Id, timestamps, domain events
│   │   ├── BaseEvent.cs                   # MediatR INotification base for domain events
│   │   └── Result.cs                      # Result<T> pattern for error handling
│   ├── Entities/
│   │   ├── Book.cs                        # Book aggregate root with factory method
│   │   ├── Order.cs                       # Order aggregate with AddItem business rule
│   │   └── OrderItem.cs                   # Order line item value object
│   └── Events/
│       ├── BookCreatedEvent.cs            # Domain event fired on book creation
│       └── OrderPlacedEvent.cs            # Domain event fired on order confirmation
│
├── Bookstore.Application/                 # Use cases and business workflows
│   ├── Common/
│   │   ├── Interfaces/
│   │   │   ├── IBookRepository.cs         # Repository contract for books
│   │   │   ├── IOrderRepository.cs        # Repository contract for orders
│   │   │   └── IApplicationDbContext.cs   # DbContext contract
│   │   └── DTOs/
│   │       ├── BookDto.cs                 # Book response DTO
│   │       └── OrderDto.cs                # Order + OrderItem response DTOs
│   ├── Books/
│   │   ├── Commands/
│   │   │   ├── CreateBook/
│   │   │   │   ├── CreateBookCommand.cs   # Command request (IRequest)
│   │   │   │   └── CreateBookHandler.cs   # Command handler
│   │   │   ├── UpdateBook/
│   │   │   └── DeleteBook/
│   │   └── Queries/
│   │       ├── GetAllBooks/
│   │       └── GetBookById/
│   └── Orders/
│       ├── Commands/PlaceOrder/
│       └── Queries/GetOrders/
│
├── Bookstore.Infrastructure/              # External concerns implementation
│   ├── Data/
│   │   └── ApplicationDbContext.cs        # EF Core context (extends IdentityDbContext)
│   └── Repositories/
│       ├── BookRepository.cs              # IBookRepository implementation
│       └── OrderRepository.cs             # IOrderRepository implementation
│
└── Bookstore.API/                         # HTTP entry point
    ├── Controllers/
    │   ├── AuthController.cs              # Register + Login → JWT token
    │   ├── BooksController.cs             # Dispatches to MediatR
    │   └── OrdersController.cs            # Dispatches to MediatR
    └── Program.cs                         # DI wiring, middleware pipeline
```

---

## Components

### Domain Layer — `Bookstore.Domain`
The heart of the application. Contains zero dependencies on any framework or external library (except MediatR's `INotification` interface for domain events). Business rules are enforced inside the entities themselves, not in controllers or services.

**Book entity** — uses a private constructor and a static `Book.Create()` factory method that validates inputs and returns `Result<Book>`. Stock is managed via `UpdateStock(quantity)` which prevents negative stock.

**Result Pattern** — instead of throwing exceptions for business rule violations, methods return `Result<T>.Success(value)` or `Result<T>.Failure("error message")`. The API layer checks `result.IsSuccess` and returns the appropriate HTTP status code.

**Domain Events** — when a book is created or an order is confirmed, a domain event is raised via `AddDomainEvent()`. These events are stored in-memory on the entity and can be dispatched by MediatR after persistence.

### Application Layer — `Bookstore.Application`
Orchestrates use cases using the CQRS pattern with MediatR. Each use case is a single file containing a Command/Query record and its handler. The layer depends only on Domain interfaces — it never references EF Core or any infrastructure concern directly.

**Commands** mutate state: `CreateBookCommand`, `UpdateBookCommand`, `DeleteBookCommand`, `PlaceOrderCommand`.  
**Queries** read state: `GetAllBooksQuery`, `GetBookByIdQuery`, `GetOrdersQuery`.

### Infrastructure Layer — `Bookstore.Infrastructure`
Implements the interfaces defined in Application. `ApplicationDbContext` extends `IdentityDbContext` for ASP.NET Core Identity and maps Domain entities to database tables. `BookRepository` and `OrderRepository` implement the repository interfaces using EF Core LINQ queries.

### API Layer — `Bookstore.API`
The HTTP entry point. Controllers receive HTTP requests, construct the appropriate Command or Query, send it through the MediatR pipeline, and translate the result into an HTTP response. Controllers contain no business logic.

---

## API Endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/register` | ❌ | Register a new user |
| POST | `/api/auth/login` | ❌ | Login and receive JWT token |
| GET | `/api/books` | ❌ | Get all books |
| GET | `/api/books/{id}` | ❌ | Get a book by ID |
| POST | `/api/books` | ✅ | Create a new book |
| PUT | `/api/books/{id}` | ✅ | Update a book |
| DELETE | `/api/books/{id}` | ✅ | Delete a book |
| GET | `/api/orders` | ✅ | Get current user's orders |
| POST | `/api/orders` | ✅ | Place a new order |

---

## Tech Stack

| Technology | Purpose |
|------------|---------|
| ASP.NET Core 10 | Web API framework |
| MediatR | CQRS pipeline |
| Entity Framework Core | ORM |
| PostgreSQL (prod) / SQLite (dev) | Database |
| ASP.NET Core Identity | User management |
| JWT Bearer Auth | Authentication |
| Docker | Containerization |
| Railway | Cloud deployment |

---

## Running Locally

```bash
git clone https://github.com/aniruddha4/clean-bookstore.git
cd clean-bookstore/Bookstore.API
dotnet run
```

SQLite is used locally — the database file (`bookstore.db`) is created automatically on first run. No Docker needed for local development.

Open `http://localhost:5000/scalar/v1` to explore the API.

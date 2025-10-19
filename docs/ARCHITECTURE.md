# System Architecture

## Overview

The Employee Management System is built using **Clean Architecture** principles, ensuring separation of concerns, testability, and maintainability.

## Architecture Layers

```
┌─────────────────────────────────────────────────────────┐
│                      Presentation Layer                  │
│                   (WebApi + React Client)                │
├─────────────────────────────────────────────────────────┤
│                      Application Layer                   │
│            (Use Cases, DTOs, Interfaces, Services)       │
├─────────────────────────────────────────────────────────┤
│                     Infrastructure Layer                 │
│      (Database, Auth, Reporting, External Services)      │
├─────────────────────────────────────────────────────────┤
│                         Core Layer                       │
│             (Entities, Enums, Exceptions)                │
└─────────────────────────────────────────────────────────┘
```

## Layer Details

### 1. Core Layer (Domain)
**Purpose**: Contains enterprise-wide business rules and domain entities.

**Components**:
- **Entities**: Domain models (User, Employee, Department, Attendance, SalaryRecord)
- **Enums**: UserRole, AttendanceStatus
- **Exceptions**: Custom exception types
- **Value Objects**: (Future) Email, PhoneNumber, etc.

**Dependencies**: None (Pure domain logic)

**Key Principles**:
- No dependencies on other layers
- Contains only business logic
- Framework-agnostic

### 2. Application Layer
**Purpose**: Contains application-specific business rules and use cases.

**Components**:
- **Contracts**: Interfaces for repositories and services
- **DTOs**: Data Transfer Objects for API contracts
- **Services**: Application services implementing business logic
- **Validators**: FluentValidation rules
- **Mappings**: Object-to-object mappings

**Dependencies**: Core Layer only

**Key Principles**:
- Orchestrates flow of data
- Implements use cases
- Independent of infrastructure details

### 3. Infrastructure Layer
**Purpose**: Implements interfaces from Application layer and handles external concerns.

**Components**:
- **Persistence**: DbContext, Repositories, Migrations
- **Auth**: JWT token service, Authentication service
- **Reporting**: PDF and Excel generation services
- **IoC**: Dependency Injection configuration

**Dependencies**: Core + Application Layers

**Key Principles**:
- Implements abstract interfaces
- Handles external dependencies
- Database and framework-specific code

### 4. Presentation Layer (WebApi)
**Purpose**: API endpoints and HTTP concerns.

**Components**:
- **Controllers**: API endpoints
- **Middlewares**: Exception handling, logging
- **Extensions**: Service configuration
- **Program.cs**: Application entry point

**Dependencies**: All layers (through DI)

**Key Principles**:
- Thin controllers
- Maps HTTP to application layer
- Handles request/response formatting

## Data Flow

### Request Flow
```
HTTP Request
    ↓
Controller (WebApi)
    ↓
Application Service
    ↓
Repository (Infrastructure)
    ↓
Database
    ↓
Entity (Core)
    ↓
DTO (Application)
    ↓
API Response
```

### Example: Create Employee

1. **Client** sends POST request with employee data
2. **Controller** receives request, validates input
3. **Application Service** processes business logic
4. **Repository** persists to database
5. **Response** returns created employee DTO

## Design Patterns Used

### 1. Repository Pattern
```csharp
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(long id);
    Task<T> AddAsync(T entity);
    // ...
}
```

**Benefits**:
- Abstracts data access
- Easier testing with mocks
- Centralized data access logic

### 2. Unit of Work Pattern
```csharp
public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Employee> Employees { get; }
    Task<int> SaveChangesAsync();
}
```

**Benefits**:
- Manages transactions
- Single point of commit
- Maintains consistency

### 3. Dependency Injection
```csharp
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAuthService, AuthService>();
```

**Benefits**:
- Loose coupling
- Easy testing
- Configuration flexibility

### 4. CQRS (Simplified)
- Separate read and write operations
- Optimized DTOs for queries
- Command/Query separation in services

## Authentication & Authorization

### JWT Token Flow
```
1. User logs in → Credentials validated
2. Server generates JWT + Refresh Token
3. Client stores tokens
4. Subsequent requests include JWT in header
5. Server validates JWT on each request
6. Refresh token used to obtain new access token
```

### Role-Based Access Control
```
Admin → Full access to all endpoints
HR → Employee & Attendance management
Employee → Read-only access, own attendance
```

## Database Design

### Entity Relationships
```
User (1) ─────> (0..n) Department
           manages

Department (1) ─────> (0..n) Employee
                belongs to

Employee (1) ─────> (0..n) Attendance
             has

Employee (1) ─────> (0..n) SalaryRecord
             has
```

### Indexing Strategy
- Primary keys: Clustered index
- Email fields: Unique index
- EmployeeCode: Unique index
- Foreign keys: Non-clustered index

## Frontend Architecture

### Component Structure
```
App
├── AuthProvider (Context)
├── Router
│   ├── Login (Public)
│   └── Layout (Private)
│       ├── Dashboard
│       ├── Employees
│       ├── Attendance
│       ├── Departments
│       └── Reports
```

### State Management
- **Auth State**: React Context API
- **Local State**: React useState hook
- **Form State**: React Hook Form

### API Communication
```
Component
    ↓
API Client (Fetch)
    ↓
Backend API
    ↓
Response Handler
    ↓
Component Update
```

## Security Measures

### Backend
1. **Authentication**: JWT with refresh tokens
2. **Authorization**: Role-based access control
3. **Password Hashing**: BCrypt
4. **SQL Injection**: Prevented by EF Core
5. **CORS**: Configured for specific origins
6. **Validation**: Multiple layers (client + server)

### Frontend
1. **Token Storage**: localStorage
2. **Private Routes**: Authentication check
3. **Role-Based UI**: Conditional rendering
4. **Input Validation**: React Hook Form + HTML5

## Performance Considerations

### Backend
- **Async/Await**: All I/O operations
- **Pagination**: Limit data transfer
- **Eager Loading**: Include related entities when needed
- **Connection Pooling**: Database connections
- **Caching**: (Future) Redis for frequently accessed data

### Frontend
- **Lazy Loading**: Route-based code splitting
- **Debouncing**: Search inputs
- **Pagination**: Limit rendered items
- **Memoization**: (Future) React.memo for expensive components

## Testing Strategy

### Unit Tests
- Core business logic
- Application services
- Validators

### Integration Tests
- API endpoints
- Database operations
- Authentication flows

### E2E Tests
- Complete user workflows
- Critical business paths

## Scalability

### Horizontal Scaling
- Stateless API design
- JWT tokens (no server-side sessions)
- Database connection pooling

### Vertical Scaling
- Async operations
- Efficient queries
- Resource optimization

## Future Enhancements

1. **Microservices**: Split into domain-specific services
2. **Event Sourcing**: Track entity state changes
3. **CQRS**: Separate read/write databases
4. **Message Queue**: Async processing (RabbitMQ/Kafka)
5. **Caching Layer**: Redis for performance
6. **API Gateway**: Centralized routing
7. **Monitoring**: Application Insights, ELK Stack
8. **CI/CD**: Automated deployment pipeline

## Technology Choices Rationale

### Why Clean Architecture?
- **Testability**: Easy to mock dependencies
- **Maintainability**: Clear separation of concerns
- **Flexibility**: Easy to swap implementations
- **Scalability**: Well-organized growth path

### Why ASP.NET Core?
- Cross-platform
- High performance
- Rich ecosystem
- Enterprise-grade

### Why React?
- Component-based architecture
- Large community
- Excellent tooling
- Virtual DOM performance

### Why MySQL?
- Reliable and mature
- Good performance
- Wide support
- Cost-effective

## Conclusion

This architecture provides:
- ✅ Separation of Concerns
- ✅ Testability
- ✅ Maintainability
- ✅ Scalability
- ✅ Flexibility
- ✅ Security

The system is designed to evolve with changing requirements while maintaining code quality and performance.


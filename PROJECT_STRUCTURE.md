# Project Structure

```
Assesment/
│
├── .gitignore                          # Git ignore file for .NET
├── README.md                           # Main documentation
├── ARCHITECTURE.md                     # Architecture and design patterns
├── API_EXAMPLES.md                     # API usage examples
├── QUICKSTART.md                       # Quick start guide
│
└── src/
    └── main/
        │
        ├── MoneyTransferAPI.csproj     # Project file
        ├── Program.cs                  # Application entry point
        ├── appsettings.json            # Configuration
        ├── appsettings.Development.json # Development configuration
        │
        ├── Controllers/
        │   └── TransferController.cs   # REST API endpoints
        │       ├── POST /api/transfer
        │       └── GET /api/transfer/account/{id}/balance
        │
        ├── DTOs/                       # Data Transfer Objects
        │   ├── TransferRequestDto.cs   # Request model
        │   ├── TransferResponseDto.cs  # Response model
        │   └── AccountBalanceDto.cs    # Balance response model
        │
        ├── Entities/                   # Domain models
        │   ├── Account.cs              # Account entity
        │   └── Transaction.cs          # Transaction entity
        │
        ├── Repositories/               # Data access layer
        │   ├── IAccountRepository.cs   # Account repo interface
        │   ├── AccountRepository.cs    # Account repo implementation
        │   ├── ITransactionRepository.cs # Transaction repo interface
        │   ├── TransactionRepository.cs  # Transaction repo implementation
        │   ├── IUnitOfWork.cs          # Unit of Work interface
        │   └── UnitOfWork.cs           # Unit of Work implementation
        │
        ├── Services/                   # Business logic layer
        │   ├── ITransferService.cs     # Service interface
        │   └── TransferService.cs      # ⭐ ATOMIC TRANSACTION LOGIC ⭐
        │
        ├── Data/
        │   └── ApplicationDbContext.cs # Entity Framework DbContext
        │
        └── Exceptions/
            └── InsufficientBalanceException.cs # Custom exception
```

---

## File Statistics

| Category | Count | Files |
|----------|-------|-------|
| **Controllers** | 1 | TransferController.cs |
| **DTOs** | 3 | TransferRequestDto, TransferResponseDto, AccountBalanceDto |
| **Entities** | 2 | Account, Transaction |
| **Repositories** | 6 | IAccountRepository, AccountRepository, ITransactionRepository, TransactionRepository, IUnitOfWork, UnitOfWork |
| **Services** | 2 | ITransferService, TransferService |
| **Data** | 1 | ApplicationDbContext |
| **Exceptions** | 1 | InsufficientBalanceException |
| **Configuration** | 4 | Program.cs, .csproj, appsettings.json, appsettings.Development.json |
| **Documentation** | 5 | README.md, ARCHITECTURE.md, API_EXAMPLES.md, QUICKSTART.md, PROJECT_STRUCTURE.md |
| **Other** | 1 | .gitignore |
| **TOTAL** | **26** | |

---

## Lines of Code (Approximate)

| File | Lines | Purpose |
|------|-------|---------|
| TransferService.cs | ~200 | **ATOMIC TRANSACTION LOGIC** |
| ApplicationDbContext.cs | ~100 | Database configuration |
| TransferController.cs | ~60 | REST API endpoints |
| UnitOfWork.cs | ~70 | Transaction management |
| Account.cs | ~50 | Account entity |
| Transaction.cs | ~50 | Transaction entity |
| Other files | ~400 | Supporting code |
| **TOTAL** | **~930** | |

---

## Technology Stack

### Core Technologies
- **.NET 8** - Latest LTS version
- **ASP.NET Core Web API** - REST API framework
- **Entity Framework Core 8** - ORM
- **SQL Server** - Database

### Libraries & Packages
- **Microsoft.EntityFrameworkCore** (8.0.0)
- **Microsoft.EntityFrameworkCore.SqlServer** (8.0.0)
- **Microsoft.EntityFrameworkCore.Tools** (8.0.0)
- **Microsoft.EntityFrameworkCore.Design** (8.0.0)
- **Swashbuckle.AspNetCore** (6.5.0) - Swagger/OpenAPI

### Design Patterns
- Repository Pattern
- Unit of Work Pattern
- Dependency Injection
- DTO Pattern
- Layered Architecture

---

## API Endpoints Summary

### 1. Transfer Money
```
POST /api/transfer
Content-Type: application/json

Request:
{
  "sourceAccountId": "guid",
  "targetAccountId": "guid",
  "amount": decimal,
  "currency": "string",
  "description": "string"
}

Response (200 OK):
{
  "transactionId": "guid",
  "sourceAccountId": "guid",
  "targetAccountId": "guid",
  "amount": decimal,
  "currency": "string",
  "status": "string",
  "timestamp": "datetime",
  "description": "string",
  "sourceAccountBalance": decimal,
  "targetAccountBalance": decimal
}
```

### 2. Get Account Balance
```
GET /api/transfer/account/{accountId}/balance

Response (200 OK):
{
  "accountId": "guid",
  "accountNumber": "string",
  "balance": decimal,
  "currency": "string",
  "accountHolderName": "string",
  "lastUpdated": "datetime"
}
```

---

## Database Schema

### Accounts Table
```sql
CREATE TABLE Accounts (
    AccountId UNIQUEIDENTIFIER PRIMARY KEY,
    AccountNumber NVARCHAR(20) UNIQUE NOT NULL,
    AccountHolderName NVARCHAR(200) NOT NULL,
    Balance DECIMAL(18,2) NOT NULL,
    Currency NVARCHAR(3) NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL,
    RowVersion ROWVERSION
);
```

### Transactions Table
```sql
CREATE TABLE Transactions (
    TransactionId UNIQUEIDENTIFIER PRIMARY KEY,
    SourceAccountId UNIQUEIDENTIFIER NOT NULL,
    TargetAccountId UNIQUEIDENTIFIER NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Currency NVARCHAR(3) NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    Description NVARCHAR(500),
    Timestamp DATETIME2 NOT NULL,
    FOREIGN KEY (SourceAccountId) REFERENCES Accounts(AccountId),
    FOREIGN KEY (TargetAccountId) REFERENCES Accounts(AccountId)
);
```

---

## Atomic Transaction Flow

```
┌─────────────────────────────────────────────┐
│         Client Makes Transfer Request       │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│      Controller: TransferController.cs      │
│      - Receives TransferRequestDto          │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│      Service: TransferService.cs            │
│                                              │
│  1. BEGIN TRANSACTION                       │
│  2. Validate Accounts                       │
│  3. Check Balance                           │
│  4. Create Transaction Record               │
│  5. ┌──────────────────────────┐           │
│     │  ATOMIC BLOCK:           │           │
│     │  - Debit Source Account  │           │
│     │  - Credit Target Account │           │
│     │  - Update Transaction    │           │
│     └──────────────────────────┘           │
│  6. COMMIT TRANSACTION                      │
│     (or ROLLBACK on error)                  │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│      UnitOfWork: Transaction Manager        │
│      - Ensures atomicity                    │
│      - Manages DbContext transaction        │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│      Repositories: Data Access              │
│      - AccountRepository                    │
│      - TransactionRepository                │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│      DbContext: ApplicationDbContext        │
│      - Entity Framework Core                │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│      Database: SQL Server                   │
│      - Accounts Table                       │
│      - Transactions Table                   │
└─────────────────────────────────────────────┘
```

---

## Key Features

✅ **Atomic Transactions** - Both debit and credit succeed or both fail  
✅ **ACID Compliance** - Full transactional integrity  
✅ **Optimistic Concurrency** - Row versioning prevents conflicts  
✅ **Comprehensive Validation** - Multi-layer validation  
✅ **Error Handling** - Graceful error management with rollback  
✅ **Audit Trail** - Every transaction logged  
✅ **RESTful Design** - Standard HTTP methods and status codes  
✅ **Swagger Documentation** - Auto-generated API docs  
✅ **Dependency Injection** - Testable and maintainable code  
✅ **Seeded Data** - Ready-to-use sample accounts  

---

## How Atomicity is Ensured

### 1. Database Transaction
```csharp
await _unitOfWork.BeginTransactionAsync();
// All operations here are part of single transaction
await _unitOfWork.CommitAsync(); // or RollbackAsync()
```

### 2. Try-Catch-Rollback
```csharp
try {
    // Debit source
    // Credit target
    // Commit
} catch {
    // Automatic rollback on any error
    await _unitOfWork.RollbackAsync();
}
```

### 3. Single Unit of Work
- All repository operations share same DbContext
- All changes tracked in single transaction
- Commit persists all or nothing

### 4. Transaction Isolation
- Database ensures isolation between concurrent transactions
- Row versioning prevents concurrent modification

---

## Testing Checklist

- [ ] Transfer with sufficient balance → Success
- [ ] Transfer with insufficient balance → Failure, no changes
- [ ] Transfer to same account → Validation error
- [ ] Transfer with invalid account → Not found error
- [ ] Transfer with zero/negative amount → Validation error
- [ ] Get balance for existing account → Success
- [ ] Get balance for non-existent account → Not found
- [ ] Concurrent transfers → Handled correctly
- [ ] Database error during transfer → Complete rollback
- [ ] Currency mismatch → Validation error

---

## Deployment Considerations

### Prerequisites
- .NET 8 Runtime
- SQL Server or Azure SQL Database
- HTTPS certificate (for production)

### Environment Variables (Production)
```
ConnectionStrings__DefaultConnection=<production-connection-string>
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=https://+:443;http://+:80
```

### Docker (Optional)
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MoneyTransferAPI.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MoneyTransferAPI.dll"]
```

---

## Summary

This project provides a **production-ready skeleton** for a money transfer REST API with:

- Complete directory structure
- All necessary DTOs, entities, and interfaces
- **Full implementation of atomic transaction logic**
- Comprehensive error handling
- Database configuration with seeded data
- API documentation with Swagger
- Usage examples and guides

The **atomic transaction logic** in `TransferService.cs` ensures that money transfers are safe, reliable, and ACID-compliant.

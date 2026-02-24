# Money Transfer API - .NET REST API

## Overview
This is a REST API built with .NET 8 for transferring money between accounts with **ATOMIC transactions** ensuring that debit and credit operations either both succeed or both fail.

## Directory Structure

```
src/main/
├── Controllers/
│   └── TransferController.cs          # REST API endpoints
├── DTOs/
│   ├── TransferRequestDto.cs          # Request model for money transfer
│   ├── TransferResponseDto.cs         # Response model for money transfer
│   └── AccountBalanceDto.cs           # Account balance information
├── Entities/
│   ├── Account.cs                     # Account entity model
│   └── Transaction.cs                 # Transaction entity model
├── Repositories/
│   ├── IAccountRepository.cs          # Account repository interface
│   ├── AccountRepository.cs           # Account repository implementation
│   ├── ITransactionRepository.cs      # Transaction repository interface
│   ├── TransactionRepository.cs       # Transaction repository implementation
│   ├── IUnitOfWork.cs                 # Unit of Work interface
│   └── UnitOfWork.cs                  # Unit of Work implementation
├── Services/
│   ├── ITransferService.cs            # Transfer service interface
│   └── TransferService.cs             # Transfer service implementation (ATOMIC LOGIC)
├── Data/
│   └── ApplicationDbContext.cs        # Entity Framework DbContext
├── Exceptions/
│   └── InsufficientBalanceException.cs # Custom exception
├── MoneyTransferAPI.csproj            # Project file
├── Program.cs                         # Application entry point
├── appsettings.json                   # Configuration
└── appsettings.Development.json       # Development configuration
```

## Key Components

### 1. DTOs (Data Transfer Objects)
- **TransferRequestDto**: Contains source account, target account, amount, currency, and description
- **TransferResponseDto**: Returns transaction details, including balances after transfer
- **AccountBalanceDto**: Account balance information

### 2. Entities
- **Account**: Represents a bank account with balance, currency, status, and optimistic concurrency control
- **Transaction**: Represents a money transfer transaction with full audit trail

### 3. Repositories
- **IAccountRepository / AccountRepository**: CRUD operations for accounts
- **ITransactionRepository / TransactionRepository**: CRUD operations for transactions
- **IUnitOfWork / UnitOfWork**: Manages database transactions and coordinates repositories

### 4. Services
- **ITransferService / TransferService**: Core business logic for atomic money transfers

### 5. Controller
- **TransferController**: REST API endpoints for money transfer and balance inquiry

## Atomic Transaction Implementation

The **TransferService.TransferMoneyAsync** method implements atomic transactions using the following approach:

```csharp
1. Begin Database Transaction (BeginTransactionAsync)
2. Validate source and target accounts
3. Check sufficient balance
4. Create transaction record (status: Pending)
5. DEBIT source account
6. CREDIT target account
7. Update transaction status to Success
8. Commit Transaction (CommitAsync)
   - If commit succeeds: Both debit and credit are persisted
   - If commit fails: Both operations are rolled back
9. On any error: Rollback transaction (RollbackAsync)
```

### Key Features of Atomic Implementation:
- **Database Transactions**: Uses Entity Framework transactions via Unit of Work pattern
- **All-or-Nothing**: Both debit and credit happen within the same transaction
- **Automatic Rollback**: Any exception triggers complete rollback
- **Optimistic Concurrency**: Uses row versioning to prevent concurrent updates
- **Comprehensive Validation**: Validates accounts, balance, currency before transfer
- **Audit Trail**: Every transaction is logged with timestamp and status

## API Endpoints

### 1. Transfer Money
**POST** `/api/transfer`

**Request Body:**
```json
{
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "targetAccountId": "22222222-2222-2222-2222-222222222222",
  "amount": 500.00,
  "currency": "USD",
  "description": "Payment for services"
}
```

**Response:**
```json
{
  "transactionId": "99999999-9999-9999-9999-999999999999",
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "targetAccountId": "22222222-2222-2222-2222-222222222222",
  "amount": 500.00,
  "currency": "USD",
  "status": "Success",
  "timestamp": "2026-02-24T10:30:00Z",
  "description": "Payment for services",
  "sourceAccountBalance": 9500.00,
  "targetAccountBalance": 5500.00
}
```

### 2. Get Account Balance
**GET** `/api/transfer/account/{accountId}/balance`

**Response:**
```json
{
  "accountId": "11111111-1111-1111-1111-111111111111",
  "accountNumber": "ACC001",
  "balance": 10000.00,
  "currency": "USD",
  "accountHolderName": "John Doe",
  "lastUpdated": "2026-02-24T10:00:00Z"
}
```

## Setup Instructions

### 1. Prerequisites
- .NET 8 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or VS Code

### 2. Configuration
Update connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MoneyTransferDB;Trusted_Connection=true"
  }
}
```

### 3. Database Setup
```bash
# Add migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

### 4. Run Application
```bash
dotnet restore
dotnet build
dotnet run
```

### 5. Access Swagger UI
Navigate to: `https://localhost:5001/swagger`

## Sample Accounts (Seeded Data)
- **Account 1**: ACC001 - John Doe - $10,000 USD
- **Account 2**: ACC002 - Jane Smith - $5,000 USD
- **Account 3**: ACC003 - Bob Johnson - $15,000 USD

## Error Handling
- **400 Bad Request**: Invalid input, insufficient balance, inactive accounts
- **404 Not Found**: Account not found
- **500 Internal Server Error**: Database or system errors

## Technologies Used
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- SQL Server
- Swagger/OpenAPI
- Repository Pattern
- Unit of Work Pattern
- Dependency Injection

## Testing the Atomic Behavior
To verify atomic transactions work correctly:
1. Try transferring more than available balance → Both operations should fail
2. Simulate database errors → Entire transaction should rollback
3. Check transaction logs → Failed transactions should be marked as "Failed"
4. Concurrent transfers → Optimistic concurrency control should prevent race conditions

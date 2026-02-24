# Quick Start Guide

## Run the Application (5 Steps)

### Step 1: Navigate to Project Directory
```powershell
cd "c:\Users\KishlayKumar\Downloads\Assesment\src\main"
```

### Step 2: Restore NuGet Packages
```powershell
dotnet restore
```

### Step 3: Create Database Migration
```powershell
dotnet ef migrations add InitialCreate
```

### Step 4: Update Database
```powershell
dotnet ef database update
```

### Step 5: Run the Application
```powershell
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`
- Swagger UI: `https://localhost:5001/swagger`

---

## Quick Test (Using PowerShell)

### 1. Check if Application is Running
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/swagger" -SkipCertificateCheck
```

### 2. Get Account Balance
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/transfer/account/11111111-1111-1111-1111-111111111111/balance" -SkipCertificateCheck
```

### 3. Transfer Money
```powershell
$body = @{
    sourceAccountId = "11111111-1111-1111-1111-111111111111"
    targetAccountId = "22222222-2222-2222-2222-222222222222"
    amount = 500.00
    currency = "USD"
    description = "Test transfer"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/transfer" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body `
    -SkipCertificateCheck
```

---

## Troubleshooting

### Issue: "dotnet: command not found"
**Solution:** Install .NET 8 SDK from https://dotnet.microsoft.com/download

### Issue: "Unable to connect to database"
**Solution:** 
1. Ensure SQL Server LocalDB is installed
2. Update connection string in `appsettings.json`
3. Run `sqllocaldb start mssqllocaldb`

### Issue: "Entity Framework tools not found"
**Solution:** 
```powershell
dotnet tool install --global dotnet-ef
```

### Issue: Port already in use
**Solution:** Change port in `Program.cs` or stop the application using that port

---

## Project Overview

### Total Files Created: 24

**Controllers (1):**
- TransferController.cs

**DTOs (3):**
- TransferRequestDto.cs
- TransferResponseDto.cs
- AccountBalanceDto.cs

**Entities (2):**
- Account.cs
- Transaction.cs

**Repositories (6):**
- IAccountRepository.cs & AccountRepository.cs
- ITransactionRepository.cs & TransactionRepository.cs
- IUnitOfWork.cs & UnitOfWork.cs

**Services (2):**
- ITransferService.cs
- TransferService.cs (Contains ATOMIC transaction logic)

**Data (1):**
- ApplicationDbContext.cs

**Exceptions (1):**
- InsufficientBalanceException.cs

**Configuration (4):**
- Program.cs
- MoneyTransferAPI.csproj
- appsettings.json
- appsettings.Development.json

**Documentation (4):**
- README.md
- ARCHITECTURE.md
- API_EXAMPLES.md
- QUICKSTART.md

**Other (1):**
- .gitignore

---

## Key Architecture Decisions

✅ **Repository Pattern** - Abstracts data access layer  
✅ **Unit of Work Pattern** - Manages database transactions  
✅ **Dependency Injection** - Loose coupling and testability  
✅ **DTOs** - Separation of concerns  
✅ **ACID Transactions** - Ensures data integrity  
✅ **Optimistic Concurrency** - Row versioning to prevent conflicts  
✅ **Exception Handling** - Comprehensive error management  
✅ **Swagger Documentation** - Auto-generated API docs  

---

## Next Steps (Optional Enhancements)

- [ ] Add unit tests (xUnit)
- [ ] Add integration tests
- [ ] Implement authentication (JWT)
- [ ] Add caching (Redis)
- [ ] Implement logging (Serilog)
- [ ] Add API versioning
- [ ] Implement rate limiting
- [ ] Add Docker support
- [ ] Set up CI/CD pipeline
- [ ] Add monitoring and metrics

---

## Support

For issues or questions:
1. Check the README.md
2. Review ARCHITECTURE.md
3. See API_EXAMPLES.md for usage examples

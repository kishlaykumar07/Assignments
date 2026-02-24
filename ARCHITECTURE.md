# Architecture Overview

## Design Pattern: Layered Architecture

```
┌─────────────────────────────────────────────────┐
│              CLIENT (HTTP Requests)              │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│         PRESENTATION LAYER (Controller)          │
│  ┌───────────────────────────────────────┐     │
│  │    TransferController.cs              │     │
│  │  - POST /api/transfer                 │     │
│  │  - GET /api/transfer/account/{id}/... │     │
│  └───────────────────────────────────────┘     │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│        APPLICATION LAYER (DTOs)                  │
│  ┌───────────────────────────────────────┐     │
│  │  - TransferRequestDto                 │     │
│  │  - TransferResponseDto                │     │
│  │  - AccountBalanceDto                  │     │
│  └───────────────────────────────────────┘     │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│          BUSINESS LOGIC LAYER (Services)         │
│  ┌───────────────────────────────────────┐     │
│  │    ITransferService                    │     │
│  │         ↑                              │     │
│  │         │                              │     │
│  │    TransferService                     │     │
│  │  - TransferMoneyAsync() ←── ATOMIC    │     │
│  │  - GetAccountBalanceAsync()            │     │
│  └───────────────────────────────────────┘     │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│      DATA ACCESS LAYER (Repositories)            │
│  ┌───────────────────────────────────────┐     │
│  │         IUnitOfWork                    │     │
│  │              ↑                         │     │
│  │         UnitOfWork                     │     │
│  │  - BeginTransactionAsync()             │     │
│  │  - CommitAsync()                       │     │
│  │  - RollbackAsync()                     │     │
│  │  - Accounts (IAccountRepository)       │     │
│  │  - Transactions (ITransactionRepository)│    │
│  └───────────────────────────────────────┘     │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│         PERSISTENCE LAYER (DbContext)            │
│  ┌───────────────────────────────────────┐     │
│  │    ApplicationDbContext                │     │
│  │  - DbSet<Account>                      │     │
│  │  - DbSet<Transaction>                  │     │
│  └───────────────────────────────────────┘     │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│              DATABASE (SQL Server)               │
│  ┌───────────────────────────────────────┐     │
│  │  Tables:                               │     │
│  │  - Accounts                            │     │
│  │  - Transactions                        │     │
│  └───────────────────────────────────────┘     │
└─────────────────────────────────────────────────┘
```

## Atomic Transaction Flow

```
┌──────────────────────────────────────────────────────┐
│  TransferService.TransferMoneyAsync()                │
│                                                       │
│  1. BEGIN TRANSACTION                                │
│     ↓                                                 │
│  2. Validate Source Account                          │
│     ↓                                                 │
│  3. Validate Target Account                          │
│     ↓                                                 │
│  4. Check Sufficient Balance                         │
│     ↓                                                 │
│  5. Create Transaction Record (Pending)              │
│     ↓                                                 │
│  6. ════════════════════════════════                 │
│     ║  ATOMIC BLOCK (Single DB Txn) ║               │
│     ║                                ║               │
│     ║  DEBIT Source Account          ║               │
│     ║          ↓                     ║               │
│     ║  CREDIT Target Account         ║               │
│     ║          ↓                     ║               │
│     ║  Update Transaction (Success)  ║               │
│     ════════════════════════════════                 │
│     ↓                                                 │
│  7. COMMIT TRANSACTION                               │
│     ↓                                                 │
│  8. Return Success Response                          │
│                                                       │
│  ┌─────────────────────────────┐                    │
│  │  ERROR HANDLING:            │                     │
│  │  - Any exception at any step │                    │
│  │  - ROLLBACK entire transaction│                   │
│  │  - Mark transaction as Failed │                   │
│  │  - Throw exception to client  │                   │
│  └─────────────────────────────┘                    │
└──────────────────────────────────────────────────────┘
```

## Dependency Injection Setup

```csharp
Program.cs:
├── DbContext Registration
│   └── ApplicationDbContext (Scoped)
├── Repository Registration
│   ├── IAccountRepository → AccountRepository (Scoped)
│   ├── ITransactionRepository → TransactionRepository (Scoped)
│   └── IUnitOfWork → UnitOfWork (Scoped)
└── Service Registration
    └── ITransferService → TransferService (Scoped)
```

## Data Models

### Account Entity
```
Account
├── AccountId (Guid, PK)
├── AccountNumber (string, Unique)
├── AccountHolderName (string)
├── Balance (decimal)
├── Currency (string)
├── Status (string: Active/Frozen/Closed)
├── CreatedAt (DateTime)
├── UpdatedAt (DateTime)
└── RowVersion (byte[], Concurrency Control)
```

### Transaction Entity
```
Transaction
├── TransactionId (Guid, PK)
├── SourceAccountId (Guid, FK)
├── TargetAccountId (Guid, FK)
├── Amount (decimal)
├── Currency (string)
├── Status (string: Success/Failed/Pending)
├── Description (string)
├── Timestamp (DateTime)
└── Navigation Properties
    ├── SourceAccount
    └── TargetAccount
```

## ACID Properties Implementation

### Atomicity
- Database transactions via Unit of Work
- All operations in single transaction
- Automatic rollback on failure

### Consistency
- Validation before operations
- Currency matching check
- Account status verification
- Balance validation

### Isolation
- Database transaction isolation level
- Row versioning for optimistic concurrency
- Prevents dirty reads

### Durability
- Committed transactions persist
- Transaction logging
- Database recovery mechanisms

## Error Handling Strategy

```
Error Types:
├── Validation Errors (400 Bad Request)
│   ├── Invalid account IDs
│   ├── Amount <= 0
│   ├── Source = Target
│   └── Currency mismatch
├── Business Logic Errors (400 Bad Request)
│   ├── Insufficient balance
│   ├── Account not active
│   └── Account not found
└── System Errors (500 Internal Server Error)
    ├── Database connection errors
    └── Transaction commit failures
```

## Security Considerations (Future Enhancements)
- [ ] Authentication & Authorization (JWT)
- [ ] Rate limiting
- [ ] Input sanitization
- [ ] Encryption for sensitive data
- [ ] Audit logging
- [ ] Two-factor authentication for transfers
- [ ] Daily/monthly transfer limits

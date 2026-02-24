# API Usage Examples

## Prerequisites
- Application running on `https://localhost:5001` or `http://localhost:5000`
- Database migrated and seeded with sample accounts
- Use Postman, cURL, or any HTTP client

## Sample Accounts Available
```
Account 1:
  ID: 11111111-1111-1111-1111-111111111111
  Number: ACC001
  Holder: John Doe
  Balance: $10,000 USD

Account 2:
  ID: 22222222-2222-2222-2222-222222222222
  Number: ACC002
  Holder: Jane Smith
  Balance: $5,000 USD

Account 3:
  ID: 33333333-3333-3333-3333-333333333333
  Number: ACC003
  Holder: Bob Johnson
  Balance: $15,000 USD
```

---

## Example 1: Successful Money Transfer

### Request
```bash
POST https://localhost:5001/api/transfer
Content-Type: application/json

{
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "targetAccountId": "22222222-2222-2222-2222-222222222222",
  "amount": 500.00,
  "currency": "USD",
  "description": "Payment for services rendered"
}
```

### cURL Command
```bash
curl -X POST https://localhost:5001/api/transfer \
  -H "Content-Type: application/json" \
  -d '{
    "sourceAccountId": "11111111-1111-1111-1111-111111111111",
    "targetAccountId": "22222222-2222-2222-2222-222222222222",
    "amount": 500.00,
    "currency": "USD",
    "description": "Payment for services rendered"
  }'
```

### Response (200 OK)
```json
{
  "transactionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "targetAccountId": "22222222-2222-2222-2222-222222222222",
  "amount": 500.00,
  "currency": "USD",
  "status": "Success",
  "timestamp": "2026-02-24T10:30:00.0000000Z",
  "description": "Payment for services rendered",
  "sourceAccountBalance": 9500.00,
  "targetAccountBalance": 5500.00
}
```

---

## Example 2: Insufficient Balance Error

### Request
```bash
POST https://localhost:5001/api/transfer
Content-Type: application/json

{
  "sourceAccountId": "22222222-2222-2222-2222-222222222222",
  "targetAccountId": "11111111-1111-1111-1111-111111111111",
  "amount": 10000.00,
  "currency": "USD",
  "description": "Large transfer (should fail)"
}
```

### Response (400 Bad Request)
```json
{
  "error": "Insufficient balance in source account. Available: 5000.00, Required: 10000.00"
}
```

---

## Example 3: Invalid Account ID

### Request
```bash
POST https://localhost:5001/api/transfer
Content-Type: application/json

{
  "sourceAccountId": "99999999-9999-9999-9999-999999999999",
  "targetAccountId": "22222222-2222-2222-2222-222222222222",
  "amount": 100.00,
  "currency": "USD",
  "description": "Transfer from non-existent account"
}
```

### Response (400 Bad Request)
```json
{
  "error": "Source account 99999999-9999-9999-9999-999999999999 not found"
}
```

---

## Example 4: Same Source and Target Account

### Request
```bash
POST https://localhost:5001/api/transfer
Content-Type: application/json

{
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "targetAccountId": "11111111-1111-1111-1111-111111111111",
  "amount": 100.00,
  "currency": "USD",
  "description": "Transfer to same account"
}
```

### Response (400 Bad Request)
```json
{
  "error": "Source and target accounts cannot be the same"
}
```

---

## Example 5: Invalid Amount

### Request
```bash
POST https://localhost:5001/api/transfer
Content-Type: application/json

{
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "targetAccountId": "22222222-2222-2222-2222-222222222222",
  "amount": 0,
  "currency": "USD",
  "description": "Zero amount transfer"
}
```

### Response (400 Bad Request)
```json
{
  "error": "Transfer amount must be greater than zero"
}
```

---

## Example 6: Get Account Balance

### Request
```bash
GET https://localhost:5001/api/transfer/account/11111111-1111-1111-1111-111111111111/balance
```

### cURL Command
```bash
curl -X GET https://localhost:5001/api/transfer/account/11111111-1111-1111-1111-111111111111/balance
```

### Response (200 OK)
```json
{
  "accountId": "11111111-1111-1111-1111-111111111111",
  "accountNumber": "ACC001",
  "balance": 10000.00,
  "currency": "USD",
  "accountHolderName": "John Doe",
  "lastUpdated": "2026-02-24T08:00:00.0000000Z"
}
```

---

## Example 7: Get Balance for Non-Existent Account

### Request
```bash
GET https://localhost:5001/api/transfer/account/99999999-9999-9999-9999-999999999999/balance
```

### Response (404 Not Found)
```json
{
  "error": "Account 99999999-9999-9999-9999-999999999999 not found"
}
```

---

## Example 8: Multiple Sequential Transfers

### Scenario: Transfer chain (Account 1 → Account 2 → Account 3)

#### Transfer 1: John → Jane ($1000)
```bash
POST https://localhost:5001/api/transfer
{
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "targetAccountId": "22222222-2222-2222-2222-222222222222",
  "amount": 1000.00,
  "currency": "USD",
  "description": "Transfer 1: John to Jane"
}
```
**Result:** John: $9000, Jane: $6000

#### Transfer 2: Jane → Bob ($2000)
```bash
POST https://localhost:5001/api/transfer
{
  "sourceAccountId": "22222222-2222-2222-2222-222222222222",
  "targetAccountId": "33333333-3333-3333-3333-333333333333",
  "amount": 2000.00,
  "currency": "USD",
  "description": "Transfer 2: Jane to Bob"
}
```
**Result:** Jane: $4000, Bob: $17000

---

## Testing Atomic Transactions

### Test Case: Simulate Rollback
To verify atomic behavior, you can test scenarios where the transaction should rollback:

1. **Concurrent Transfers** (if implementing concurrency tests)
2. **Database Constraints Violation**
3. **Insufficient Balance Mid-Transaction**

### Expected Behavior
✅ **Success Scenario:**
- Source account debited
- Target account credited
- Transaction record created with status "Success"
- Both accounts updated atomically

❌ **Failure Scenario:**
- Any validation fails → No changes to database
- Insufficient balance → No debit, no credit
- Database error → Complete rollback
- Transaction record marked as "Failed"

---

## PowerShell Test Script

```powershell
# Test successful transfer
$transferRequest = @{
    sourceAccountId = "11111111-1111-1111-1111-111111111111"
    targetAccountId = "22222222-2222-2222-2222-222222222222"
    amount = 500.00
    currency = "USD"
    description = "Test transfer"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/transfer" `
    -Method Post `
    -ContentType "application/json" `
    -Body $transferRequest `
    -SkipCertificateCheck

# Get account balance
Invoke-RestMethod -Uri "https://localhost:5001/api/transfer/account/11111111-1111-1111-1111-111111111111/balance" `
    -Method Get `
    -SkipCertificateCheck
```

---

## Postman Collection Variables

Set these variables in Postman for easier testing:
```
baseUrl: https://localhost:5001
account1: 11111111-1111-1111-1111-111111111111
account2: 22222222-2222-2222-2222-222222222222
account3: 33333333-3333-3333-3333-333333333333
```

Then use in requests:
```
{{baseUrl}}/api/transfer
{{account1}}
```

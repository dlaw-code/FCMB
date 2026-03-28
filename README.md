# FCMB Loyalty Rewards API

A .NET 8 RESTful API that records customer transactions and applies reward rules based on customer profile, transaction behavior, and tenure.

---

## Table of Contents

- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Tech Stack](#tech-stack)
- [Database Setup](#database-setup)
- [Configuration](#configuration)
- [Running the Application](#running-the-application)
- [API Endpoints](#api-endpoints)
- [Business Rules](#business-rules)
- [Reward Logic Explained](#reward-logic-explained)
- [Sample Payloads](#sample-payloads)
- [Response Structure](#response-structure)

---

## Architecture

The solution follows **Clean Architecture (N-Tier)** with clear separation of concerns across four layers:

```
FCMB_TEST.sln
├── FCMB.Api             → Presentation Layer  (Controllers, Routes)
├── FCMB.Application     → Application Layer   (DTOs, Interfaces, Services, Business Logic)
├── FCMB.Domain          → Domain Layer        (Entities)
└── FCMB.Infrastructure  → Infrastructure Layer (Dapper, Repositories, DI Registration)
```

**Dependency flow:**

```
Api → Application → Domain
         ↑
  Infrastructure
```

- `Domain` has zero dependencies
- `Application` depends only on `Domain`
- `Infrastructure` implements interfaces defined in `Application`
- `Api` wires everything together via Dependency Injection

---

## Project Structure

```
FCMB_TEST/
├── FCMB.Api/
│   ├── Controllers/
│   │   └── TransactionController.cs
│   ├── Routes/
│   │   └── ApiRoutes.cs
│   ├── appsettings.json
│   └── Program.cs
│
├── FCMB.Application/
│   ├── DTOs/
│   │   ├── Requests/
│   │   │   ├── TransferRequest.cs
│   │   │   └── AirtimeRequest.cs
│   │   └── Responses/
│   │       ├── AddResObj.cs
│   │       ├── APIResponseStatus.cs
│   │       ├── APIResponseMessage.cs
│   │       ├── TransactionObj.cs
│   │       └── RewardResult.cs
│   ├── Interfaces/
│   │   ├── ITransactionRepository.cs
│   │   └── ITransactionService.cs
│   └── Services/
│       └── TransactionService.cs
│
├── FCMB.Domain/
│   └── Entities/
│       ├── Customer.cs
│       ├── Account.cs
│       └── Transaction.cs
│
├── FCMB.Infrastructure/
│   ├── Data/
│   │   └── DapperContext.cs
│   ├── Repositories/
│   │   └── TransactionRepository.cs
│   └── DependencyInjection.cs
│
├── Schema.sql
└── Data.sql
```

---

## Tech Stack

| Component        | Technology                        |
|------------------|-----------------------------------|
| Framework        | ASP.NET Core 8.0                  |
| Language         | C# (.NET 8)                       |
| ORM              | Dapper 2.1.35                     |
| Database         | SQL Server (localhost)            |
| DB Driver        | Microsoft.Data.SqlClient 5.2.2    |
| API Docs         | Swagger (Swashbuckle 6.6.2)       |
| Architecture     | Clean Architecture (N-Tier)       |
| Design Patterns  | Repository Pattern, DI, SOLID     |

---

## Database Setup

### Prerequisites

- SQL Server installed and running on `localhost`
- `sqlcmd` available in PATH (ships with SQL Server)

### Option 1 — Using sqlcmd (terminal)

Run the scripts in order from the solution root:

```bash
# Step 1: Create database and tables
sqlcmd -S localhost -E -i Schema.sql

# Step 2: Seed sample data
sqlcmd -S localhost -E -i Data.sql
```

### Option 2 — Using SSMS

1. Open **SQL Server Management Studio**
2. Connect to `localhost`
3. Open and execute `Schema.sql`
4. Open and execute `Data.sql`

### Database Schema

```
CustomerData (1) ──── (many) AccountData (1) ──── (many) TransactionData
```

**CustomerData**
| Column       | Type          | Description                    |
|--------------|---------------|--------------------------------|
| CustomerId   | bigint (PK)   | Unique customer identifier     |
| CustomerName | varchar(100)  | Full name                      |
| CustomerType | varchar(50)   | `BUSINESS` or `RETAIL`         |
| DateCreated  | datetime      | Customer onboarding date       |

**AccountData**
| Column          | Type         | Description                        |
|-----------------|--------------|------------------------------------|
| AccountId       | int (PK)     | Unique account identifier          |
| AccountNumber   | varchar(10)  | 10-digit account number            |
| CustomerId      | bigint (FK)  | Links to CustomerData              |
| AccountBalance  | decimal(18,2)| Current account balance            |
| AccountOpenDate | datetime     | Date account was opened            |

**TransactionData**
| Column          | Type         | Description                        |
|-----------------|--------------|------------------------------------|
| TransactionId   | int (PK)     | Unique transaction identifier      |
| AccountNumber   | varchar(10)  | Source account number              |
| Amount          | decimal(18,2)| Transaction amount                 |
| DiscountedAmount| decimal(18,2)| Amount after any discount          |
| Rate            | decimal(18,2)| Applicable rate                    |
| TransactionDate | datetime     | Date and time of transaction       |

### Seeded Data Summary

| Table           | Records |
|-----------------|---------|
| CustomerData    | 4       |
| AccountData     | 16      |
| TransactionData | 45      |

---

## Configuration

Update the connection string in `FCMB.Api/appsettings.json` to match your SQL Server instance:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DotnetPracticalInterviewAssessment;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Using SQL Server Authentication instead of Windows Auth:**

```json
"DefaultConnection": "Server=localhost;Database=DotnetPracticalInterviewAssessment;User Id=sa;Password=yourpassword;TrustServerCertificate=True;"
```

---

## Running the Application

### From Visual Studio

1. Set `FCMB.Api` as the startup project
2. Press `F5` to run

### From Terminal

```bash
cd FCMB.Api
dotnet run
```

The API will be available at:
- HTTP:  `http://localhost:5122`
- HTTPS: `https://localhost:7163`
- Swagger UI: `http://localhost:5122/swagger`

---

## API Endpoints

### Base URL

```
http://localhost:5122/api/v1
```

| Method | Endpoint                              | Description                        |
|--------|---------------------------------------|------------------------------------|
| POST   | `/transactions/transfer`              | Process a fund transfer            |
| POST   | `/transactions/airtime`               | Process an airtime purchase        |
| GET    | `/transactions/{accountNumber}`       | Get all transactions for an account|

---

## Business Rules

### Customer Types

| Type       | DB Value   | Description          |
|------------|------------|----------------------|
| Corporate  | `BUSINESS` | High-value customers |
| Individual | `RETAIL`   | Retail customers     |

### Reward Rules

#### Corporate Customers (BUSINESS)
- Earn **3 reward points** for every fund transfer **above ₦120,000**
- When monthly points reach **90**, customer earns **₦7,500 cashback** (once per month)

#### Individual Customers (RETAIL)
- Earn **2 reward points** for every fund transfer **above ₦25,000**
- After **7 qualifying transfers** in a month, the next qualifying transfer triggers **₦1,500 airtime**

#### Tenure Multiplier
- Customers with **more than 4 years** relationship (based on `DateCreated`) earn **double points**
- Multiplier applies to the **first 4 qualifying transfers** each month only
- Resets at the start of each month

#### Exclusion Rule
- **Airtime transactions** do not earn points, do not count toward thresholds, and do not trigger rewards

---

## Reward Logic Explained

### Points Calculation (per qualifying transfer)

```
Tenure > 4 years AND qualifying count this month < 4
    → points = basePoints × 2   (tenure multiplier active)
Otherwise
    → points = basePoints
```

### Corporate Cashback Flow

```
Transfer received
    └── Amount > ₦120,000?
            ├── No  → no reward
            └── Yes → calculate points (with tenure multiplier if eligible)
                        └── Total monthly points >= 90?
                                ├── No  → return points earned only
                                └── Yes → return points + ₦7,500 cashback
```

### Individual Airtime Flow

```
Transfer received
    └── Amount > ₦25,000?
            ├── No  → no reward
            └── Yes → calculate points (with tenure multiplier if eligible)
                        └── Prior qualifying transfers this month == 7?
                                ├── No  → return points earned only
                                └── Yes → return points + ₦1,500 airtime reward
```

---

## Sample Payloads

### POST `/api/v1/transactions/transfer`

**Corporate customer — reward eligible (amount above ₦120,000)**
```json
{
  "sourceAccount": "1344459312",
  "destinationAccount": "2344559772",
  "amount": 150000
}
```

**Individual customer — reward eligible (amount above ₦25,000)**
```json
{
  "sourceAccount": "2344559772",
  "destinationAccount": "1344459859",
  "amount": 30000
}
```

**Below threshold — no reward**
```json
{
  "sourceAccount": "2311159447",
  "destinationAccount": "3344659440",
  "amount": 10000
}
```

---

### POST `/api/v1/transactions/airtime`

```json
{
  "sourceAccount": "1344459859",
  "networkProvider": "MTN",
  "amount": 500,
  "phoneNumber": "08012345678"
}
```

> No reward is returned. Airtime transactions are excluded from the rewards program.

---

### GET `/api/v1/transactions/{accountNumber}`

```
GET /api/v1/transactions/1344459312
GET /api/v1/transactions/2344559772
GET /api/v1/transactions/3344659907
```

---

### Valid Test Account Numbers

| Account Number | Customer        | Type     |
|----------------|-----------------|----------|
| 1344459859     | James Babalola  | BUSINESS |
| 1344459312     | James Babalola  | BUSINESS |
| 1344459578     | James Babalola  | BUSINESS |
| 1344459411     | James Babalola  | BUSINESS |
| 2311159447     | Alfred Wisdom   | BUSINESS |
| 2311159609     | Alfred Wisdom   | BUSINESS |
| 2311159242     | Alfred Wisdom   | BUSINESS |
| 2311159703     | Alfred Wisdom   | BUSINESS |
| 2344559772     | John Ole        | RETAIL   |
| 2344559713     | John Ole        | RETAIL   |
| 2344559774     | John Ole        | RETAIL   |
| 2344559209     | John Ole        | RETAIL   |
| 3344659440     | Peter Mod       | RETAIL   |
| 3344659380     | Peter Mod       | RETAIL   |
| 3344659907     | Peter Mod       | RETAIL   |
| 3344659556     | Peter Mod       | RETAIL   |

---

## Response Structure

All endpoints return a consistent `AddResObj<T>` wrapper:

```json
{
  "response": { },
  "status": {
    "isSuccessful": true,
    "customToken": null,
    "customSetting": null,
    "message": {
      "friendlyMessage": "Successful",
      "technicalMessage": null,
      "messageId": null,
      "searchResultMessage": null,
      "shortErrorMessage": null
    }
  }
}
```

### Success — Transfer with Reward

```json
{
  "response": {
    "transactionId": 46,
    "accountNumber": "1344459312",
    "amount": 150000.00,
    "discountedAmount": 150000.00,
    "rate": 0,
    "transactionDate": "2026-03-27T10:00:00",
    "transactionType": "FundTransfer",
    "reward": {
      "pointsEarned": 6,
      "totalMonthlyPoints": 6,
      "qualifyingTransferCount": 1,
      "cashbackEarned": false,
      "cashbackAmount": 0,
      "airtimeRewardEarned": false,
      "airtimeRewardAmount": 0,
      "rewardMessage": ""
    }
  },
  "status": {
    "isSuccessful": true,
    "message": {
      "friendlyMessage": "Successful"
    }
  }
}
```

### Failure — Account Not Found

```json
{
  "response": null,
  "status": {
    "isSuccessful": false,
    "message": {
      "friendlyMessage": "Source account not found."
    }
  }
}
```

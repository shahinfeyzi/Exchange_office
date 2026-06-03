# Course: Network Application Development
## Project Title: Exchange Office Management System
### Author: Shahin Feyzi
### Student ID: [Insert Your Student ID here]

---

## 📝 Project Description

A complete, enterprise-grade currency exchange management system built with **WCF (Windows Communication Foundation)**, **WPF (Windows Presentation Foundation)**, and **SQL Server**. 

This project demonstrates a robust Service-Oriented Architecture (SOA) with a clean 3-tier layering:
1. **Frontend Client (WPF):** Fully redesigned with a premium dark slate aesthetic using the MVVM (Model-View-ViewModel) pattern, custom control templates, and interactive animations.
2. **Backend Service (WCF):** Manages all database calls, input validation, and business logic.
3. **Database Layer (SQL Server):** Utilizes the ultra-fast **Dapper (Micro-ORM)** for executing SQL queries.

## 🚀 Key Features

* **User Management:** Register, update, and manage system user accounts.
* **Balances & Top-up:** Multi-currency wallet tracking with balance top-up operations.
* **Exchange Trading Engine:** Real-time buy and sell operations against **live Polish National Bank (NBP) API exchange rates**. Includes input validation and overdraft protection.
* **System Reports & Analytics Dashboard:** Real-time visual KPIs displaying total PLN volume, total transaction counts, user statistics, and currency distribution progress bars.
* **Audit History Log:** Centralized accounting ledger tracking all transaction details with date-range filters.

---

## 📁 Repository Structure

```
/project-root
│
├── ExchangeOffice.Contracts/      # Shared interfaces, contracts, and DTOs (WCF/WPF shared)
├── ExchangeOffice.Data/           # Data Access layer containing Dapper repositories and SQL scripts
│   └── Sql/                       # Database creation and sample seed scripts
├── ExchangeOffice.Service/        # WCF Web Service implementation (Business Logic)
├── ExchangeOffice.Client/         # WPF client desktop application (Frontend Views & ViewModels)
├── ExchangeOffice.slnx            # Solution file for Visual Studio
└── README.md                      # Project documentation and submission details
```

---

## 🛠️ Setup & Running Instructions

### Prerequisites
* Visual Studio 2022 (with .NET Desktop Development and WCF workloads installed)
* SQL Server (LocalDB or SQL Server Express)
* .NET Framework 4.7.2 SDK

### 1. Database Setup
1. Open SQL Server Management Studio (SSMS) or Visual Studio SQL Server Object Explorer.
2. Connect to your SQL Server instance (e.g., `.\SQLEXPRESS`).
3. Execute the SQL scripts located inside the repository in the following order:
   1. `ExchangeOffice.Data/Sql/01_CreateSchema.sql` (Creates database and table schemas)
   2. `ExchangeOffice.Data/Sql/02_InsertSampleData.sql` (Seeds initial users and balances)

### 2. Connection String Configuration
In the following files, update the connection strings to match your SQL Server instance name (if it differs from `.\SQLEXPRESS`):
* [ExchangeOffice.Service/App.config](file:///c:/Users/shahi/Desktop/ExchangeOffice/ExchangeOffice.Service/App.config)
* [ExchangeOffice.Data/App.config](file:///c:/Users/shahi/Desktop/ExchangeOffice/ExchangeOffice.Data/App.config)

*Note: The configurations are pre-configured to trust the server certificate (`TrustServerCertificate=True`) to comply with modern SSL requirements.*

### 3. Running the Projects (Step-by-Step)
Because the WCF Service uses local HTTP ports, **Visual Studio should be launched as Administrator** if port binding access is denied.

1. **Step 1: Start the Backend WCF Service**
   - Open the solution file `ExchangeOffice.slnx` in Visual Studio.
   - Click the green **Start (F5)** button at the top menu.
   - This starts the WCF Service Host. The backend is now active at `http://localhost:8733/ExchangeOffice/Service/` and the WCF Test Client will pop up. Keep this running.
   
2. **Step 2: Start the Frontend WPF Client**
   - Go back to Visual Studio.
   - In the **Solution Explorer** (right side), right-click on the **ExchangeOffice.Client** project.
   - Go to **Debug** -> select **Start New Instance** (Yeni Nüsxəni Başlat).
   - The desktop client will open, automatically connecting to the backend!

---

## 📞 API Endpoints (WCF Contracts)

The service contract exposes the following core operations:
* `GetTestMessage()` - Connectivity check
* `RegisterUser(request)` - Create new user account
* `GetUser(userId)` / `GetAllUsers()` - Retrieve user data
* `GetBalances(userId)` / `TopUpBalance(request)` - Wallet operations
* `GetCurrentRates()` - Fetch real-time exchange rates from NBP API
* `BuyCurrency(request)` / `SellCurrency(request)` - Trade operations
* `GetAllTransactions()` - Fetch audit logs for the System Reports dashboard

# 🚢 ShipmentBridge - Logistics Management System

**ShipmentBridge** is a modern, enterprise-grade logistics solution built with **.NET 8**. The system is designed using **N-Tier Architecture** to ensure scalability, maintainability, and clear separation of concerns. It provides a complete suite for managing global shipments, carriers, and logistics analytics.

---

## 🏗️ Project Architecture (6 Modules)

The solution is divided into 6 specialized projects to ensure a professional-grade decoupled structure:

| Project | Layer | Responsibility |
| :--- | :--- | :--- |
| **UiProject (MVC)** | Presentation | Administrative dashboard, User Interface, and Client-side logic. |
| **WebAPI** | API Layer | RESTful services for external integrations and mobile apps. |
| **BusinessLayer** | Service Layer | Business logic, Service implementations, and Validation rules. |
| **DataAccessing** | Data Layer | Entity Framework Core implementation and Repository patterns. |
| **Domains** | Core Layer | Core entities, Enums, and shared models across the solution. |
| **AppResources** | Resource Layer | Centralized resource files for localization and constants. |

---



## 🚀 Key Features

* **N-Tier Architecture:** Decoupled layers for professional-grade development.
* **Secure Payments:** Integrated **PayPal Sandbox** gateway for automated shipment billing.
* **Real-time Analytics:** Interactive logistics charts powered by **Chart.js**.
* **Global Logistics:** Managed data for Countries, Cities, and Carriers.
* **API-First Design:** Fully functional Web API for third-party integrations.
* **Role-Based Security:** Secure Access Control (RBAC) for Admins and Users.
* **Clean UI:** Modern, responsive dashboard using the **Purple Admin** template.

---

## 🛠️ Tech Stack

* **Framework:** .NET 8 (ASP.NET Core MVC & Web API)
* **ORM:** Entity Framework Core
* **Database:** Microsoft SQL Server
* **Payments:** PayPal REST SDK Integration
* **Frontend:** Bootstrap 5, jQuery, Chart.js, Toastr.js
* **Patterns:** Repository Pattern, Dependency Injection

---

## ⚙️ Setup & Installation

Follow these steps to get the project running in your environment:

### 1. Database Configuration
You need to update the connection string in **two locations** to ensure the database connects correctly:

* **Config File:** Open `appsettings.json` in both **WebAPI** and **UiProject**:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=YOUR_SERVER;Database=ShipmentBridgeDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
    }
    ```
* **Context Level:** If you have a hardcoded string in the **DataAccessing** project, ensure you update the `OnConfiguring` method in your `DbContext` class:
    ```csharp
    // Located in DataAccessing -> ApplicationDbContext.cs
    optionsBuilder.UseSqlServer("Your_Connection_String_Here");
    ```

### 2. PayPal Integration Setup
To enable the payment system, configure your PayPal Sandbox credentials:
1.  Obtain your `Client ID` and `Secret` from the [PayPal Developer Dashboard](https://developer.paypal.com/).
2.  Update the `PayPal` section in `appsettings.json`:
    ```json
    "PayPal": {
      "ClientId": "YOUR_CLIENT_ID",
      "Secret": "YOUR_SECRET",
      "BaseUrl": "[https://api-m.sandbox.paypal.com](https://api-m.sandbox.paypal.com)",
      "Environment": "Sandbox"
    }
    ```

### 3. Migrations & Database Initialization
1.  Set **DataAccessing** as the **Default Project** in the Package Manager Console.
2.  Run the following command to create your database schema:
    ```bash
    Update-Database
    ```

### 4. Running the Project
1.  Right-click the **Solution** > **Set Startup Projects...**
2.  Select **Multiple Startup Projects**.
3.  Set both **WebAPI** and **UiProject** to **Start**.
4.  Press `F5` to launch.

---

## 🔒 Security Notice
> [!IMPORTANT]  
> Never commit real credentials (Database passwords, PayPal Secrets, or JWT Keys) to a public repository. Always use **Environment Variables** or a secure `appsettings.json` for production.

---

## 📄 License
This project is licensed under the MIT License - see the LICENSE file for details.
# Shipping Project - Copy

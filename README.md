# WalletFlow API 💰

A lightweight, robust RESTful API built with **ASP.NET Core Minimal APIs** and **Entity Framework Core**. 

This project was built to demonstrate modern C# backend development practices, focusing on clean architecture, separation of concerns, and developer-friendly setup. It serves as the backend engine for managing users and their personal expenses.

## ✨ Key Features

*   **Modern Architecture:** Utilizes ASP.NET Core Minimal APIs for lightweight, fast, and controller-less routing.
*   **Separation of Concerns:** Endpoints and configurations are decoupled from `Program.cs` using C# Extension Methods, keeping the application entry point clean and maintainable.
*   **Relational Database:** Entity Framework Core with SQLite, featuring a One-to-Many relationship between Users and Expenses.
*   **Zero-Friction Setup:** The database (`expenses.db`) and its tables are automatically generated and migrated upon running the application. No manual SQL scripts required.

## 🛠️ Tech Stack

*   **Language:** C#
*   **Framework:** .NET (ASP.NET Core)
*   **ORM:** Entity Framework Core
*   **Database:** SQLite
*   **API Paradigm:** Minimal APIs / REST

## 🚀 Getting Started

Running this project locally is incredibly simple. You do not need to install any external database servers.

### Prerequisites
*   [.NET SDK](https://dotnet.microsoft.com/download) (Version 10.0 or higher)

### Installation

1. Clone the repository:
   ```bash
   git clone [https://github.com/yourusername/ExpenseTracker.API.git](https://github.com/yourusername/ExpenseTracker.API.git)
   cd ExpenseTracker.API

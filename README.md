# AuthFlow

AuthFlow is a lightweight WPF desktop application built using layered architecture and Entity Framework Core. It provides a user authentication flow using a PostgreSQL database backend.

## 🔧 Technologies Used

- WPF (.NET 9)
- Entity Framework Core
- PostgreSQL
- Layered Architecture (UI, Application, Domain, Infrastructure)
- Git for version control

## 📂 Project Structure

- `AuthFlow.UI`: WPF frontend for user registration, login, and main dashboard.
- `AuthFlow.Application`: Business logic and service layer.
- `AuthFlow.Domain`: Domain models and core validation rules.
- `AuthFlow.Infrastructure`: Data access logic using EF Core and PostgreSQL.

## 🚀 Features

- User Registration with validation
- Login authentication
- Navigation to main application page after login
- Password hashing for security
- Modular code structure

## 🛠️ Setup & Run

1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/AuthFlow.git

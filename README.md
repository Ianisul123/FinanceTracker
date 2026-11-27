
# FinanceTracker

![CI](https://github.com/Ianisul123/FinanceTracker/actions/workflows/ci.yml/badge.svg)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![GitHub Actions](https://img.shields.io/badge/GitHub_Actions-2088FF?style=for-the-badge&logo=githubactions&logoColor=white)

## Overview

FinanceTracker is a full-stack personal finance management web application that helps users manage their income, expenses, savings goals, and recurring payments.

The application provides a centralized dashboard where users can monitor their financial activity, analyze spending patterns, and track their financial goals.

This project was developed individually during my second semester of the Bachelor of Science in ICT at Fontys University of Applied Sciences.

The project was later improved for my professional portfolio, with a focus on security, automated testing, containerization, and continuous integration.

## Features

### Authentication and Authorization

- User registration and login
- Secure password hashing using BCrypt
- Session-based authentication
- Role-based access for users and administrators
- Transaction ownership validation

### Transaction Management

- Add income and expense transactions
- Edit and delete transactions
- Organize transactions by category
- Filter transactions by date, category, and type
- View personal transaction history

### Financial Dashboard

- Overview of income and expenses
- Financial balance tracking
- Spending analysis by category
- Financial summaries based on transaction data

### Savings Goals

- Create personal savings goals
- Define target amounts and deadlines
- Track savings progress
- Monitor completed goals

### Recurring Expenses

- Manage recurring financial expenses
- Track recurring payment frequencies
- Monitor upcoming payment dates

### Subscription Management

- Free and Premium subscription plans
- Subscription management functionality
- Simulated payments through a mock payment service

## Technology Stack

| Category | Technologies |
| --- | --- |
| Programming Languages | C#, SQL, HTML, CSS, JavaScript |
| Backend | ASP.NET Core, .NET 8, .NET 10 |
| Frontend | Razor Pages |
| Database | Microsoft SQL Server |
| Data Access | Entity Framework Core, ADO.NET |
| Authentication | BCrypt, ASP.NET Core Sessions |
| Testing | xUnit, Moq, Coverlet |
| Containerization | Docker, Docker Compose |
| CI | GitHub Actions |
| Version Control | Git |

## Architecture

The application follows a layered architecture to separate responsibilities and improve maintainability, scalability, and testability.

```text
FinanceTracker/
|
|-- FinanceTracker/          # Presentation Layer
|-- BLL/                     # Business Logic Layer
|-- DAL/                     # Data Access Layer
|-- Model/                   # Domain Models
|-- FinanceTracker.Tests/    # Automated Unit Tests
|-- database/                # Database Initialization
|-- .github/workflows/       # Continuous Integration
|-- Dockerfile
|-- docker-compose.yml
|-- .env.example
|-- FinanceTracker.sln
```

### Presentation Layer

Responsible for the user interface, Razor Pages, request handling, and interaction with the business logic layer.

### Business Logic Layer (BLL)

Contains business rules, input validation, transaction ownership checks, and application services.

### Data Access Layer (DAL)

Handles database communication, repository implementations, SQL queries, and data persistence.

### Model Layer

Contains the domain entities and data models used throughout the application.

### Architecture Flow

```text
User
  |
  v
Presentation Layer (Razor Pages)
  |
  v
Business Logic Layer (Services)
  |
  v
Data Access Layer (Repositories)
  |
  v
Microsoft SQL Server
```

## Getting Started

### Prerequisites

- Docker Desktop
- Git (if cloning the repository)

Docker is the recommended way to run the application because it provides a consistent environment without requiring a separate SQL Server or .NET installation.

### 1. Open the project directory

```bash
cd FinanceTracker
```

### 2. Configure environment variables

Create a `.env` file using `.env.example` as a template.

On Windows PowerShell:

```powershell
Copy-Item .env.example .env
```

On Linux or macOS:

```bash
cp .env.example .env
```

Open the `.env` file and replace the example SQL Server password with your own strong password.

### 3. Start the application

```bash
docker compose up --build -d
```

Docker Compose will automatically:

1. Start the SQL Server container.
2. Wait until the database is healthy.
3. Initialize the database tables.
4. Build and start the ASP.NET Core application.

### 4. Access the application

Open your browser and navigate to:

http://localhost:8080

Create a new account to start using FinanceTracker.

### 5. Stop the application

```bash
docker compose down
```

Database data is preserved in a persistent Docker volume.

## Docker Environment

The application uses three Docker Compose services:

| Service | Responsibility |
| --- | --- |
| sqlserver | Microsoft SQL Server database |
| db-init | Automatic database initialization |
| web | ASP.NET Core web application |

The database initialization script is located at:

```text
database/init.sql
```

The web application and database are exposed only on the local machine by default.

## Automated Testing

The project includes 55 automated unit tests using xUnit and Moq.

The tests cover areas such as:

- Business logic validation
- Transaction management
- Transaction ownership validation
- Expense filtering
- Dashboard calculations
- Savings goal functionality

### Run the tests

For local testing, install the .NET 8 and .NET 10 SDKs.

```bash
dotnet test FinanceTracker.sln
```

### Generate a code coverage report

```bash
dotnet test FinanceTracker.sln --collect:"XPlat Code Coverage"
```

Code coverage reports are generated in the test project's `TestResults` directory.

## Continuous Integration

The project includes a GitHub Actions CI workflow configured to automatically:

- Restore NuGet dependencies
- Build the solution in Release configuration
- Execute automated unit tests
- Generate and upload code coverage reports
- Build the Docker image

The workflow is triggered by pushes and pull requests targeting the main branch and can also be triggered manually.

The workflow configuration is located at:

```text
.github/workflows/ci.yml
```

## Security

The application includes several security measures:

- BCrypt password hashing
- Session-based authentication
- Transaction ownership validation at the service and repository levels
- Parameterized SQL queries for transaction operations
- Environment-based database configuration
- Separation of local credentials from version-controlled files

The Docker environment is intended for local development and portfolio demonstrations, not production deployment.


## Screenshots

### Financial Dashboard
Overview of income, expenses, balance, and spending analytics.

![Dashboard](docs/screenshots/dashboard.png)

### Transaction Management
Manage, edit, delete, and filter financial transactions.

![Transactions](docs/screenshots/transactions.png)

### Savings Goals
Create financial goals and track savings progress.

![Savings Goals](docs/screenshots/savings-goals.png)

### Recurring Expenses
Manage recurring payments and upcoming expenses.

![Recurring Expenses](docs/screenshots/recurring-expenses.png)

### Subscription Management
Manage Free and Premium subscription plans.

![Subscription](docs/screenshots/subscription.png)

### Authentication
User login and access to personal financial data.

![Login](docs/screenshots/login.png)


## My Contributions

As this was an individual project, I was responsible for:

- Designing the application architecture
- Developing the frontend using Razor Pages
- Implementing backend services and business logic
- Designing and implementing database access
- Implementing authentication and authorization
- Developing financial management features
- Writing automated unit tests
- Improving transaction-level security
- Containerizing the application with Docker
- Configuring continuous integration with GitHub Actions

## Future Improvements

- Increase automated test coverage
- Add database integration tests
- Improve recurring expense management
- Expand financial analytics
- Integrate a real payment provider
- Improve production security and deployment configuration

## Author

**Ianis Buturca**

Bachelor of Science in ICT

Fontys University of Applied Sciences

- GitHub: https://github.com/Ianisul123

## Project Status

Completed academic project, improved and maintained as part of my software development portfolio.

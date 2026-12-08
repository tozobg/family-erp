<h1 align="center">FERP – Family ERP</h1>

<p align="center">
  Plan • Manage • Grow Together
</p>

<p align="center">
  <img src="docs/ferp_logo.png" alt="FERP - Family ERP Logo" width="420">
</p>

# Family ERP (FERP)

**Family ERP** is an ASP.NET Core MVC web application designed to help families organize and manage their shared and personal finances.

The application provides a centralized environment for managing family financial accounts, income and expenses, and transaction categories. Users can create families, select their active family workspace, and manage financial information according to their membership and access rights.

The project focuses on layered architecture, separation of concerns, secure authentication, role-based authorization, server-side validation, and automated testing.

---

## Key Features

### Family Management

- Create and manage family workspaces.
- View families associated with the authenticated user.
- Select an active family workspace.
- Store the currently selected family in ASP.NET Core Session.
- Assign the creator as the initial Family Administrator.

### Financial Management

- Create personal financial accounts within a family.
- Organize transactions using income and expense categories.
- Record financial transactions with descriptions, dates, amounts, and associated accounts.
- Apply family membership and account ownership rules when accessing transactions.

### Transaction Management

- View family transactions.
- Search transactions by description, category, or financial account.
- Filter transactions by type.
- Navigate transaction results using pagination.
- Enforce access restrictions based on family membership and member type.

### Authentication and Authorization

- ASP.NET Core Identity integration.
- Custom `ApplicationUser` based on `IdentityUser<Guid>`.
- Role-based authorization with `User` and `Administrator` roles.
- Authenticator-based Two-Factor Authentication support.
- Recovery codes and remembered-device functionality.
- Separate administrative area protected by the `Administrator` role.

### Administrative Area

- Dedicated MVC Area for administrative functionality.
- Administrator-only dashboard.
- Centralized authorization and antiforgery protection through a shared base controller.

### Application Infrastructure

- Entity Framework Core with Microsoft SQL Server.
- Dependency Injection.
- Repository and Unit of Work patterns.
- Centralized business logic in service classes.
- Custom error pages for HTTP 404 and 500 responses.
- Database and application-level validation.

---

## Screenshots & UI Preview

Screenshots will be added to illustrate the application's main pages and user interface.

Suggested screenshots:

- Application dashboard.
- Family selection and creation.
- Financial accounts.
- Categories.
- Transaction list and filtering.
- Transaction creation.
- Administrative dashboard.
- Database structure.

Screenshots are stored in:

`docs/screenshots/`

---

## Architecture & Project Structure

The solution follows a layered architecture that separates the web interface, business logic, domain models, and data access.

### Solution Projects

| Project                   | Responsibility                                                                                            |
| ------------------------- | --------------------------------------------------------------------------------------------------------- |
| `FERP`                    | ASP.NET Core MVC application, controllers, Razor Views, Areas, Identity UI, and application configuration |
| `FERP.Core`               | Business services, interfaces, input/output DTOs, and business logic                                      |
| `FERP.Data`               | Entity Framework Core DbContext, configurations, repositories, Unit of Work, migrations, and data seeding |
| `FERP.Models`             | Domain entities, enumerations, and custom Identity user                                                   |
| `FERP.ViewModels`         | View models used by the MVC presentation layer                                                            |
| `FERP.Data.Common`        | Shared validation utilities and validation messages                                                       |
| `FERP.Web.Infrastructure` | Web application infrastructure and configuration extensions                                               |
| `FERP.ServicesTests`      | Automated unit tests for business services                                                                |

### Architectural Principles

- Separation of concerns between application layers.
- Dependency Injection for service and repository dependencies.
- Business rules implemented in the service layer rather than MVC controllers.
- Repository pattern for data access abstraction.
- Unit of Work pattern for coordinating persistence operations.
- DTOs for transferring data between application layers.
- Centralized Entity Framework Core configurations using `IEntityTypeConfiguration<T>`.
- Server-side authorization and family membership checks for sensitive operations.

---

## Database Design

The application uses Microsoft SQL Server and Entity Framework Core.

The domain model includes the following main entities:

- `Family`
- `FamilyMember`
- `FamilySettings`
- `FinancialAccount`
- `Category`
- `Transaction`
- `Transfer`
- `RecurringTransaction`
- `RecurringTransactionSkip`

ASP.NET Core Identity entities are also included for user authentication and role management.

Entity relationships, database constraints, indexes, business rules, and architectural decisions are documented separately.

**Detailed documentation:** [`docs/DATABASE-DESIGN.md`](docs/DATABASE-DESIGN.md)

Some domain structures, including recurring transaction skip records, are present in the database model but are not yet fully implemented as application workflows.

---

## Security & Validation

Security and validation are applied across the application layers.

### Authentication and Authorization

- ASP.NET Core Identity handles user authentication.
- Role-based authorization separates regular users from administrators.
- The Admin Area requires the `Administrator` role.
- Authenticator-based Two-Factor Authentication is supported.

### Request Protection

- Antiforgery validation is applied to MVC controllers through shared base controllers.
- Razor Pages use ASP.NET Core Identity's built-in security mechanisms.
- Session cookies are configured as HTTP-only.
- Sensitive operations verify the current user's family membership and permissions.

### Data Validation

- Data Annotations provide input validation.
- `DtoValidator` performs server-side DTO validation.
- Business services validate business rules, ownership, permissions, and entity relationships.
- Entity Framework Core configurations define database relationships and constraints.
- Razor validation helpers support client-side validation where configured.

### Error Handling

- Custom HTTP 404 Not Found page.
- Custom HTTP 500 error page.
- Centralized exception handling in the application pipeline.
- Request identifiers are included in error information to support troubleshooting.

---

## Data Seeding

The application includes an Identity seeding mechanism that runs during application startup.

The seeding process:

1. Creates the `User` and `Administrator` roles if they do not already exist.
2. Creates an initial administrator account using configured credentials.
3. Assigns both roles to the initial administrator.
4. Creates an initial family for the administrator if they do not already have one.

The seeding process is designed to be idempotent, avoiding duplicate roles and initial records when the application starts repeatedly.

Administrator credentials are configured through application secrets rather than hardcoded in source code.

---

## Installation & Setup

### Prerequisites

Make sure the following tools are installed:

- .NET 10 SDK
- Microsoft SQL Server (Express, Developer, or another compatible edition)
- Visual Studio 2022 or later, or another compatible .NET IDE
- Entity Framework Core CLI tools (`dotnet-ef`)

### 1. Clone the Repository

Open a terminal and execute:

```bash
git clone https://github.com/tozobg/family-erp.git
cd family-erp
```

### 2. Restore NuGet Packages

From the repository root directory, run:

```bash
dotnet restore FERP.slnx
```

This restores all NuGet dependencies required by the solution.

### 3. Configure User Secrets

Navigate to the ASP.NET Core web application project:

```bash
cd FERP/FERP
```

Initialize User Secrets:

```bash
dotnet user-secrets init
```

Configure the database connection string and the initial administrator account:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING"
dotnet user-secrets set "UserSeed:AdminAccount:Email" "admin@example.com"
dotnet user-secrets set "UserSeed:AdminAccount:Password" "YOUR_STRONG_PASSWORD"
```

**Example connection strings:**

Windows Authentication:

```text
Server=.;Database=FERP;Trusted_Connection=True;TrustServerCertificate=True;
```

SQL Server Authentication:

```text
Server=.;Database=FERP;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=True;
```

Replace the placeholders with your actual SQL Server connection details and administrator credentials.

**Important:** User Secrets are used to keep sensitive configuration values outside the source code. Never commit passwords or other sensitive credentials to the repository.

### 4. Apply Database Migrations

Make sure the Entity Framework Core CLI tools are installed. If necessary, install them using:

```bash
dotnet tool install --global dotnet-ef
```

From the `FERP/FERP` directory, apply the database migrations:

```bash
dotnet ef database update --project ../FERP.Data --startup-project .
```

This creates the database and applies all existing migrations.

**Visual Studio – Package Manager Console alternative:**

If you prefer using the Package Manager Console:

1. Open `FERP/FERP.slnx` in Visual Studio.
2. In Solution Explorer, right-click the `FERP` project and select **Set as Startup Project**.
3. Open **Tools → NuGet Package Manager → Package Manager Console**.
4. Set the **Default project** dropdown (at the top of the console) to `FERP.Data`.
5. Execute:

```powershell
Update-Database
```

**Important:** Make sure `FERP` is selected as the Startup Project and `FERP.Data` is selected as the Default Project before running the migration command.

### 5. Run the Application

From the `FERP/FERP` directory, start the application:

```bash
dotnet run
```

Alternatively, open `FERP/FERP.slnx` in Visual Studio, make sure `FERP` is selected as the Startup Project, and run the application.

After the application starts, open the URL displayed in the terminal or browser launch window.

The initial administrator account, family, financial account, default categories, and demo transactions are created automatically during application startup.

---

## Unit Tests & Code Coverage

The project includes automated unit tests for its business services, using:

- NUnit
- Moq
- Microsoft.NET.Test.Sdk
- Coverlet

The tests cover service functionality, validation, authorization rules, and business logic.

### Test Results

- **36 tests passed**
- **84.63% overall line coverage**
- **75.00% overall branch coverage**
- **94.31% line coverage in `FERP.Core`**

The business services and validation utilities achieve **93.90% combined line coverage**.

### Running Tests

From the repository root:

```bash
dotnet test FERP/FERP.slnx
```

To collect code coverage:

```bash
dotnet test FERP/FERP.slnx --collect:"XPlat Code Coverage"
```

The project exceeds the assignment's minimum requirement of 65% business logic coverage.

---

## Demo Videos

Short demonstration videos will be provided to showcase the application.

Planned demonstrations:

- Application setup, database configuration, and migrations.
- Main application functionality and navigation.
- Authentication and Two-Factor Authentication.

**Video collection:** [Family ERP Demonstrations](https://drive.google.com/drive/folders/1Yv8YmMbwZAwT96b6_on1UCBsq2rqBvlE?usp=sharing)

---

## Future Improvements

Potential improvements for future development include:

- Completing recurring transaction management and automation.
- Implementing transaction transfer workflows.
- Implementing family invitation and membership approval workflows.
- Expanding the dashboard with financial summaries and statistics.
- Adding monthly financial overviews.
- Improving notification handling and user feedback.
- Expanding administrative functionality.

---

## License

This project was developed as an individual assignment for the **SoftUni ASP.NET Advanced course – October 2026**.

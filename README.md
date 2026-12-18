# Cereal API

A RESTful API built with **C# and ASP.NET Core (.NET 10)** for managing breakfast cereal products. The solution includes a PostgreSQL database, a React frontend, a separate backend test project, and a GitHub Actions CI workflow.

The API supports cereal CRUD operations, filtering, sorting, CSV import, image retrieval, database-backed user authentication, and role-based authorization using JSON Web Tokens (JWT).

## Table of Contents

1. [Project Description](#1-project-description)
2. [Technologies and Dependencies](#2-technologies-and-dependencies)
3. [Project Structure](#3-project-structure)
4. [Installation and Setup](#4-installation-and-setup)
5. [Database Setup](#5-database-setup)
6. [Configuration and Authentication](#6-configuration-and-authentication)
7. [API Endpoints](#7-api-endpoints)
8. [CSV Import and Images](#8-csv-import-and-images)
9. [Testing](#9-testing)
10. [GitHub Actions and Continuous Integration](#10-github-actions-and-continuous-integration)

---

## 1. Project Description

The Cereal API is a backend application for managing breakfast cereal product data.

The project is based on a dataset containing 77 cereal products. Each product contains information such as its name, manufacturer, nutritional values, weight, serving size, and rating.

The solution consists of three main projects:

- `CerealBackend` – the ASP.NET Core Web API and database-related files.
- `CerealFrontend` – the React application built with Vite and TypeScript.
- `Cereal-API-Test` – the automated backend test project.

The API provides functionality to:

- Retrieve all cereal products and retrieve a specific cereal by ID.
- Create, update, and delete cereal products.
- Filter and sort cereal products.
- Import cereal data from a CSV file.
- Retrieve cereal product images.
- Authenticate users and authorize requests based on user roles.
- Create, retrieve, update, and delete user accounts as an administrator.

The backend follows a layered architecture, separating controllers, services, repositories, parsers, models, and database access.

PostgreSQL is accessed through Npgsql and handwritten, parameterized SQL queries. Entity Framework migrations are not used.

---

## 2. Technologies and Dependencies

| Technology | Purpose |
|---|---|
| C# | Main backend programming language |
| .NET 10 | Backend application framework |
| ASP.NET Core Web API | REST API implementation |
| PostgreSQL | Relational database |
| Npgsql | PostgreSQL database connectivity |
| CsvHelper | CSV parsing |
| JWT Bearer Authentication | Authentication and authorization |
| PasswordHasher | Secure password hashing |
| Swagger / OpenAPI | API documentation and testing |
| MSTest | Automated backend testing |
| Moq | Mocking dependencies in unit tests |
| Microsoft.AspNetCore.Mvc.Testing | Hosting the API for integration tests |
| React | Frontend library |
| Vite | Frontend development server and build tool |
| TypeScript | Frontend programming language |
| Node.js and npm | Frontend tooling and package management |
| GitHub Actions | Continuous integration |

### Main backend NuGet packages

The backend uses packages including:

- `Npgsql`
- `CsvHelper`
- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `Microsoft.AspNetCore.OpenApi`
- `Swashbuckle.AspNetCore`

The test project uses packages including:

- `MSTest.Sdk`
- `Moq`
- `Microsoft.AspNetCore.Mvc.Testing`

Frontend dependencies are defined in `CerealFrontend/package.json`.

---

## 3. Project Structure

The repository contains the following main projects and supporting files:

```text
Cereal-API/
│
├── .github/
│   └── workflows/
│       └── github-actions-CI.yml
│
├── CerealBackend/
│   └── Cereal-API/
│       ├── src/
│       │   ├── controllers/
│       │   │   ├── AuthController.cs
│       │   │   ├── CerealController.cs
│       │   │   └── UserController.cs
│       │   │
│       │   ├── database/
│       │   │   ├── DatabaseConnection.cs
│       │   │   └── DatabaseSetup.sql
│       │   │
│       │   ├── models/
│       │   │   ├── DTO/
│       │   │   ├── Cereal.cs
│       │   │   ├── CerealFilter.cs
│       │   │   ├── LoginRequest.cs
│       │   │   └── User.cs
│       │   │
│       │   ├── parsers/
│       │   │   └── CerealParser.cs
│       │   │
│       │   ├── repositories/
│       │   │   ├── Interfaces/
│       │   │   ├── CerealRepository.cs
│       │   │   └── UserRepository.cs
│       │   │
│       │   └── services/
│       │       ├── Interfaces/
│       │       ├── CerealService.cs
│       │       ├── CerealImportService.cs
│       │       ├── CerealImageService.cs
│       │       └── UserService.cs
│       │
│       ├── wwwroot/
│       │   └── Cereal Pictures/
│       ├── cereal.csv
│       ├── Program.cs
│       └── Cereal-API.csproj
│
├── CerealFrontend/
│   ├── public/
│   ├── src/
│   ├── .gitignore
│   ├── eslint.config.js
│   ├── index.html
│   ├── package.json
│   ├── package-lock.json
│   ├── tsconfig.json
│   └── vite.config.ts
│
├── Cereal-API-Test/
│   ├── Tests/
│   │   ├── Integration/
│   │   │   ├── CerealApiFactory.cs
│   │   │   ├── CerealAuthorizationTests.cs
│   │   │   ├── CerealImportAuthorizationTests.cs
|   |   |   ├── JwtTestHelper.cs
│   │   │   └── UserAuthorizationTests.cs
│   │   ├── Repositories/
│   │   │   ├── RepositoryTestBase.cs
│   │   │   ├── CerealRepositoryTests.cs
│   │   │   └── UserRepositoryTests.cs
|   |   ├── AuthControllerTests.cs
|   |   ├── CerealControllerTests.cs
|   |   ├── CerealImageServiceTests.cs
|   |   ├── CerealImportServiceTests.cs
|   |   ├── CerealParserTests.cs
|   |   ├── CerealServiceTests.cs
|   |   ├── UserControllerTests.cs
│   │   └── UserServiceTests.cs
│   ├── MSTestSettings.cs
│   └── Cereal-API-Test.csproj
│
├── README.md
└── .gitignore
```

*Note: This is a simplified overview. Some interfaces, DTOs, test classes, and frontend files are omitted.*

### Backend architecture

- **Controllers** handle HTTP requests, apply endpoint authorization, and return HTTP responses.
- **Services** contain application logic and coordinate operations between controllers and repositories.
- **Repositories** perform database operations using parameterized SQL queries through Npgsql.
- **Models and DTOs** represent application data and define the data returned to or received from API clients.
- **Parsers** read and convert CSV data into `Cereal` objects.
- **Database** contains the database connection functionality and SQL setup script.

### Frontend

The frontend is built with React, Vite, and TypeScript. It provides the user-facing application for interacting with the API. Its dependencies and available scripts are defined in `CerealFrontend/package.json`.

### Test project

The separate `Cereal-API-Test` project contains unit tests, repository integration tests, and API integration tests. It uses MSTest and Moq, and references the backend project.

---

## 4. Installation and Setup

### Prerequisites

Install the following:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL](https://www.postgresql.org/download/)
- [Node.js](https://nodejs.org/)
- [Git](https://git-scm.com/)

An IDE such as Visual Studio or Visual Studio Code is recommended.

### Clone the repository

```bash
git clone https://github.com/MBVeilis/Cereal-API.git
cd Cereal-API
```

### Backend setup

Navigate to the backend directory:

```bash
cd CerealBackend
```

Restore NuGet packages and build the solution:

```bash
dotnet restore
dotnet build
```

Configure the required User Secrets as described in [Configuration and Authentication](#6-configuration-and-authentication).

Make sure PostgreSQL is running and the database has been created as described in [Database Setup](#5-database-setup).

Run the API:

```bash
dotnet run
```

When running in development mode, Swagger UI can be used to explore and test the API. The URL is normally:

```text
/swagger
```

### Frontend setup

Open a separate terminal and navigate to the frontend directory from the repository root:

```bash
cd CerealFrontend
npm ci
npm run dev
```

Vite displays the local development URL in the terminal, typically:

```text
http://localhost:5173
```

### Database health check

The API provides a database health endpoint:

```http
GET /api/health/database
```

It checks whether the application can connect to PostgreSQL.

---

## 5. Database Setup

The application uses PostgreSQL. The development database is named:

```text
CerealDatabase
```

### Create the database

Create the database in PostgreSQL:

```sql
CREATE DATABASE "CerealDatabase";
```

Connect to the database and execute the setup script:

```text
CerealBackend/Cereal-API/src/database/DatabaseSetup.sql
```

The SQL script creates the tables required by the application, including:

- `cereals` – stores cereal product data.
- `users` – stores user accounts, password hashes, roles, and timestamps.

The `users` table stores password hashes rather than plain-text passwords. User records also include a role, a creation timestamp, and an optional update timestamp.

### Database access

Database access is handled through the `DatabaseConnection` class.

Repositories use Npgsql and handwritten SQL statements with parameters to interact with PostgreSQL. This provides direct control over database queries without relying on Entity Framework migrations.

The database connection string is read from configuration using:

```text
ConnectionStrings:CerealDatabase
```

For local development, store the connection string in User Secrets rather than committing credentials to source control.

---

## 6. Configuration and Authentication

The API uses JWT Bearer Authentication and role-based authorization.

### Configuration with User Secrets

The backend requires a database connection string and JWT configuration.

| Key | Description |
|---|---|
| `ConnectionStrings:CerealDatabase` | PostgreSQL connection string |
| `Jwt:Key` | Base64-encoded JWT signing key |
| `Jwt:Issuer` | Token issuer |
| `Jwt:Audience` | Intended token audience |
| `Jwt:ExpiresInMinutes` | Token lifetime in minutes |

Example commands:

```bash
dotnet user-secrets set "ConnectionStrings:CerealDatabase" "Host=localhost;Port=5432;Database=CerealDatabase;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD"
dotnet user-secrets set "Jwt:Key" "YOUR_BASE64_ENCODED_KEY"
dotnet user-secrets set "Jwt:Issuer" "CerealApi"
dotnet user-secrets set "Jwt:Audience" "CerealApiClient"
dotnet user-secrets set "Jwt:ExpiresInMinutes" "60"
```

Use a securely generated signing key. Do not commit credentials, passwords, or signing keys to source control.

### User accounts and password security

User accounts are stored in the PostgreSQL `users` table. Passwords are hashed using ASP.NET Core's `PasswordHasher<User>`; the API does not store or return plain-text passwords.

The first administrator account is created through the application's one-time initial-admin setup process. After an administrator exists, administrators can manage user accounts through the user-management endpoints.

### Roles and permissions

The API uses three roles:

| Role | Permissions |
|---|---|
| `Admin` | Read cereal data, create/update/delete cereals, import CSV data, and manage users |
| `Editor` | Read cereal data and create/update/delete cereals |
| `User` | Read cereal data |

Cereal reads and image retrieval are public and do not require a JWT. Endpoints that modify data require an appropriate role.

### Authentication flow

1. A client sends a username and password to `POST /api/auth/login`.
2. The API checks the credentials against the stored user account.
3. If the credentials are valid, the API generates a JWT containing the user's identity and role claims.
4. The client receives the access token.
5. The client sends the token in the `Authorization` header when calling protected endpoints.

Example authorization header:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

Invalid or missing credentials result in `401 Unauthorized`. An authenticated user without the required role receives `403 Forbidden`.

---

## 7. API Endpoints

### Health check

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/health/database` | Public |

Checks whether the API can connect to PostgreSQL.

### Authentication

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/auth/login` | Public |

Authenticates a user and returns a JWT access token.

Example request:

```http
POST /api/auth/login
Content-Type: application/json
```

```json
{
  "username": "YOUR_USERNAME",
  "password": "YOUR_PASSWORD"
}
```

### Retrieve cereals

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/cereals` | Public |

Returns cereal products. The endpoint supports filtering and sorting through query parameters.

Example:

```http
GET /api/cereals?type=C&fat=1&fatOperator=eq
```

Numeric filters support the following comparison operators:

| Operator | Meaning |
|---|---|
| `eq` | Equal to |
| `neq` | Not equal to |
| `gt` | Greater than |
| `lt` | Less than |
| `gte` | Greater than or equal to |
| `lte` | Less than or equal to |

Example numeric filter:

```http
GET /api/cereals?protein=2&proteinOperator=gt
```

The API also supports filtering by manufacturer and cereal type, as well as minimum and maximum rating.

Sorting uses the `sortBy` and `sortDirection` query parameters. The sort direction accepts `ASC` or `DESC`.

Supported sorting fields include:

- `name`, `mfr`, `type`
- `calories`, `protein`, `fat`, `sodium`
- `fiber`, `carbo`, `sugars`, `potass`, `vitamins`
- `shelf`, `weight`, `cups`, `rating`

Example:

```http
GET /api/cereals?sortBy=rating&sortDirection=DESC
```

### Retrieve a cereal by ID

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/cereals/{id}` | Public |

Returns a specific cereal product. If the cereal does not exist, the API returns `404 Not Found`.

### Create or update a cereal

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/cereals` | `Admin`, `Editor` |

The endpoint supports both creating and updating cereal products:

- If the cereal has no ID (`Id = 0`), a new product is created.
- If the cereal has an existing positive ID, that product is updated.
- If a positive ID does not exist, the API returns `400 Bad Request`.
- A negative ID is rejected.

Example request:

```http
POST /api/cereals
Authorization: Bearer YOUR_ACCESS_TOKEN
Content-Type: application/json
```

```json
{
  "id": 0,
  "name": "Example Cereal",
  "mfr": "K",
  "type": "C",
  "calories": 100,
  "protein": 3,
  "fat": 2,
  "sodium": 150,
  "fiber": 2.5,
  "carbo": 10,
  "sugars": 5,
  "potass": 100,
  "vitamins": 25,
  "shelf": 2,
  "weight": 1.0,
  "cups": 0.75,
  "rating": 50.0
}
```

Possible responses include:

| Status code | Description |
|---|---|
| `201 Created` | Cereal successfully created |
| `200 OK` | Cereal successfully updated |
| `400 Bad Request` | Invalid ID or unknown update ID |
| `401 Unauthorized` | Missing or invalid JWT |
| `403 Forbidden` | User does not have the required role |

### Import cereals from CSV

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/cereals/import` | `Admin` |

Imports cereal products from `cereal.csv`. The import is manual and must be triggered through this endpoint.

The import is only allowed when the `cereals` table is empty. If the table already contains data, the import is cancelled to prevent duplicate imports.

Possible responses include:

| Status code | Description |
|---|---|
| `200 OK` | Import completed |
| `401 Unauthorized` | Missing or invalid JWT |
| `403 Forbidden` | User does not have the required role |
| `409 Conflict` | Database already contains cereal data |

### Retrieve a cereal image

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/cereals/{id}/image` | Public |

Returns the image associated with a cereal product. The image service uses the cereal's manufacturer code to determine which image should be returned.

If the cereal or its image cannot be found, the API returns `404 Not Found`.

### Delete a cereal

| Method | Endpoint | Access |
|---|---|---|
| DELETE | `/api/cereals/{id}` | `Admin`, `Editor` |

Deletes a cereal product by ID.

Possible responses:

| Status code | Description |
|---|---|
| `204 No Content` | Cereal successfully deleted |
| `401 Unauthorized` | Missing or invalid JWT |
| `403 Forbidden` | User does not have the required role |
| `404 Not Found` | Cereal does not exist |

### User management

All user-management endpoints require the `Admin` role.

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/users` | `Admin` |
| GET | `/api/users/{id}` | `Admin` |
| POST | `/api/users` | `Admin` |
| PUT | `/api/users/{id}` | `Admin` |
| DELETE | `/api/users/{id}` | `Admin` |

Administrators can list users, retrieve an individual user, create accounts, update user information and roles, and delete users.

Password hashes are not included in user API responses. The API also protects important administrator safeguards, including preventing an administrator from deleting their own account and preventing the removal or demotion of the last administrator.

---

## 8. CSV Import and Images

### CSV parsing

The application uses CsvHelper to parse cereal data from `cereal.csv`.

The dataset contains 77 cereal products and uses semicolons (`;`) as delimiters. The CSV contains a header row followed by a row describing the data types of each column. The parser skips the data-type row before converting the remaining records into `Cereal` objects.

The parser uses invariant culture to correctly handle decimal values.

The CSV file must be available in the application's content root directory:

```text
cereal.csv
```

### Import process

CSV import is handled by `CerealImportService`:

1. The client sends an authenticated request to `/api/cereals/import`.
2. The import service locates `cereal.csv`.
3. `CerealParser` converts the CSV records into `Cereal` objects.
4. The repository checks whether the `cereals` table is empty.
5. If the table is empty, the records are inserted into PostgreSQL.
6. If the table already contains data, the import is cancelled.

The repository uses a database transaction and an exclusive table lock during import to help prevent concurrent imports from inserting duplicate datasets.

### Product images

Images are handled by `CerealImageService`, which maps manufacturer codes to image paths.

The controller exposes images through:

```http
GET /api/cereals/{id}/image
```

Images are served as physical files from the backend's `wwwroot/Cereal Pictures` directory.

---

## 9. Testing

The separate `Cereal-API-Test` project contains automated backend tests using MSTest and Moq.

The test suite includes:

- **Unit tests** for parsers, services, and controllers. Dependencies are mocked where appropriate.
- **Repository integration tests** that execute database operations against PostgreSQL.
- **API integration tests** that host the API using `WebApplicationFactory` and verify HTTP responses and role-based authorization.

### Test database

Repository and API integration tests use a separate PostgreSQL database:

```text
CerealDatabase_Test
```

Create this database separately from the development database and apply the database setup script:

```text
CerealBackend/Cereal-API/src/database/DatabaseSetup.sql
```

The test project has its own User Secrets configuration and uses the connection string key:

```text
ConnectionStrings:CerealDatabase
```

The connection string must point to `CerealDatabase_Test`. The repository test setup checks the database name before running destructive cleanup operations. Tests clear relevant test data and reset identity sequences as part of their setup.

**Important:** Never configure the test project to use the development or production database. Integration tests perform cleanup operations against the test database.

### Run the tests

From the repository root:

```bash
dotnet test
```

Or run the test project directly:

```bash
dotnet test CerealBackend/Cereal-API-Test/Cereal-API-Test.csproj
```

The integration tests require the test PostgreSQL database to be available and correctly configured.

---

## 10. GitHub Actions and Continuous Integration

The repository uses GitHub Actions to automatically build and validate the backend and frontend.

The workflow is located at:

```text
.github/workflows/github-actions-CI.yml
```

It runs automatically when changes are pushed to the repository or a pull request is created.

### Workflow overview

The CI workflow contains two jobs:

| Job | Purpose |
|---|---|
| Backend | Restore dependencies, build the .NET application, prepare PostgreSQL, and run backend tests |
| Frontend | Install npm dependencies, run ESLint, and build the React application |

Both jobs run on GitHub-hosted Ubuntu runners.

### Backend CI

The backend job:

1. Checks out the repository.
2. Sets up the .NET 10 SDK.
3. Restores NuGet dependencies.
4. Builds the backend in Release configuration.
5. Starts a temporary PostgreSQL service.
6. Creates and prepares `CerealDatabase_Test` using the SQL setup script.
7. Runs the backend test project against the temporary database.

The temporary database is isolated from local development data and is removed when the GitHub Actions job finishes.

### Frontend CI

The frontend job:

1. Checks out the repository.
2. Sets up Node.js.
3. Installs dependencies using `npm ci`.
4. Runs ESLint using `npm run lint`.
5. Builds the frontend using `npm run build`.

### View workflow results

1. Open the repository on GitHub.
2. Navigate to the **Actions** tab.
3. Select the latest `CI` workflow run.
4. Open the backend or frontend job to inspect its steps and logs.

A successful workflow indicates that the backend builds, the backend tests pass, and the frontend passes its lint and build checks.

### Why use continuous integration?

Continuous integration helps detect problems before changes are merged. It automatically validates backend builds and tests, checks database functionality using PostgreSQL, and verifies frontend code quality and build output.

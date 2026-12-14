# Cereal API

A RESTful API built with **C# and ASP.NET Core (.NET 10)** for managing breakfast cereal products. The solution includes a PostgreSQL database, a React frontend project, automated tests, and a GitHub Actions CI workflow.

The API provides CRUD operations, filtering, sorting, CSV import, image retrieval, and JWT-based authentication.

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

The Cereal API is a backend application designed to manage breakfast cereal product data.

The project is based on a dataset containing 77 cereal products. Each product contains information such as its name, manufacturer, nutritional values, weight, serving size, and rating.

The solution consists of a backend API, a frontend project, and a separate test project.

The API provides functionality to:

- Retrieve all cereal products.
- Retrieve a specific cereal by ID.
- Create new cereal products.
- Update existing cereal products.
- Delete cereal products.
- Filter and sort cereal products.
- Import cereal data from a CSV file.
- Retrieve product images.
- Authenticate users using JSON Web Tokens (JWT).

The backend follows a layered architecture, separating controllers, services, repositories, parsers, models, and database access.

The database is accessed using Npgsql and handwritten, parameterized SQL queries rather than Entity Framework migrations.

The frontend is initialized using React, Vite, and TypeScript and is intended to provide a user interface for interacting with the API.

---

## 2. Technologies and Dependencies

The project uses the following technologies:

| Technology | Purpose |
|---|---|
| C# | Main backend programming language |
| .NET 10 | Backend application framework |
| ASP.NET Core Web API | REST API implementation |
| PostgreSQL | Relational database |
| Npgsql | PostgreSQL database connectivity |
| CsvHelper | CSV parsing |
| JWT Bearer Authentication | API authentication and authorization |
| Swagger / OpenAPI | API documentation and testing |
| MSTest | Automated backend testing |
| Moq | Mocking dependencies in unit tests |
| React | Frontend library |
| Vite | Frontend development server and build tool |
| TypeScript | Frontend programming language |
| Node.js and npm | Frontend tooling and package management |
| GitHub Actions | Continuous integration and automated builds |

### Main backend NuGet packages

The backend uses packages including:

- `Npgsql`
- `CsvHelper`
- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `Microsoft.AspNetCore.OpenApi`
- `Swashbuckle.AspNetCore`

The test project uses:

- `MSTest.Sdk`
- `Moq`

### Frontend dependencies

The frontend uses the standard React, Vite, and TypeScript tooling, together with the dependencies defined in `CerealFrontend/package.json`.

---

## 3. Project Structure

The repository contains three main projects:

- `CerealBackend` – the ASP.NET Core Web API and its database-related files.
- `CerealFrontend` – the React application built with Vite and TypeScript.
- `Cereal-API-Test` – the automated backend test project.

The repository also contains a GitHub Actions workflow used for continuous integration.

### Repository overview

```text
Cereal-API/
│
├── .github/
│   └── workflows/
│       └── github-actions-CI.yml
│
├── CerealBackend/
│   │
│   └── Cereal-API/
│       │
│       ├── Database/
│       │   └── DatabaseSetup.sql
│       │
│       ├── Cereal Pictures/
│       │
│       ├── src/
│       │   ├── controllers/
│       │   │   ├── AuthController.cs
│       │   │   └── CerealController.cs
│       │   │
│       │   ├── database/
│       │   │   └── DatabaseConnection.cs
│       │   │
│       │   ├── models/
│       │   │   ├── Cereal.cs
│       │   │   ├── CerealFilter.cs
│       │   │   └── LoginRequest.cs
│       │   │
│       │   ├── parsers/
│       │   │   └── CerealParser.cs
│       │   │
│       │   ├── repositories/
│       │   │   ├── Interfaces/
│       │   │   │   └── ICerealRepository.cs
│       │   │   └── CerealRepository.cs
│       │   │
│       │   └── services/
│       │       ├── Interfaces/
│       │       ├── CerealService.cs
│       │       ├── CerealImportService.cs
│       │       └── CerealImageService.cs
│       │
│       ├── cereal.csv
│       ├── Program.cs
│       └── Cereal-API.csproj
│
├── CerealFrontend/
│   ├── public/
│   ├── src/
│   ├── index.html
│   ├── package.json
│   ├── package-lock.json
│   ├── tsconfig.json
│   └── vite.config.ts
│
├── Cereal-API-Test/
│   ├── Tests/
│   │   └── Repositories/
│   │   |   ├── RepositoryTestBase.cs
│   │   |   └── CerealRepositoryTests.cs
|   |   |
|   |   ├── AuthControllerTests.cs
|   |   ├── CerealControllerTests.cs
|   |   ├── CerealImageServiceTests.cs
|   |   ├── CerealImportServiceTests.cs
|   |   ├── CerealParserTests.cs
|   |   └── CerealServiceTests.cs
|   |
|   ├── cereal.csv   
│   ├── MSTestSettings.cs
│   └── Cereal-API-Test.csproj
│
├── README.md
└── .gitignore
```

*Note: This is a simplified overview of the main project structure. Some additional files, interfaces, configuration files, and frontend scaffold files may be omitted.*

### Backend architecture

**Controllers**

Handle incoming HTTP requests, validate input, and return appropriate HTTP responses.

**Services**

Contain application logic and coordinate operations between controllers and repositories.

**Repositories**

Handle database operations using parameterized SQL queries through Npgsql.

**Models**

Represent cereal products, filtering parameters, and login requests.

**Parsers**

Read and convert CSV data into Cereal objects.

**Database**

Contains database connection functionality and SQL setup scripts.

### Frontend structure

The frontend is initialized using React, Vite, and TypeScript.

The `src` directory is intended to contain the React components, application logic, and styling.

The frontend has not yet been implemented with API functionality. It is currently a starting point for future development.

### Test project

The separate `Cereal-API-Test` project contains unit tests and PostgreSQL repository integration tests.

It references the backend project and uses MSTest and Moq.

### GitHub Actions

The `.github/workflows` directory contains the CI workflow.

The workflow automatically builds and tests the backend and checks the frontend whenever changes are pushed or a pull request is created.

---

## 4. Installation and Setup

### Prerequisites

Before running the project, make sure the following are installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL](https://www.postgresql.org/download/)
- [Node.js](https://nodejs.org/)
- [Git](https://git-scm.com/)

An IDE such as Visual Studio or Visual Studio Code is recommended.

### Clone the repository

```bash
git clone https://github.com/MBVeilis/Cereal-API.git
```

Navigate to the repository:

```bash
cd Cereal-API
```

### Backend setup

Navigate to the backend project directory:

```bash
cd CerealBackend
```

Restore NuGet packages:

```bash
dotnet restore
```

Configure User Secrets as described in [Configuration and Authentication](#6-configuration-and-authentication).

Build the backend:

```bash
dotnet build
```

Run the API:

```bash
dotnet run
```

When running in development mode, Swagger UI can be used to explore and test the API:

```text
/swagger
```

### Frontend setup

Open a separate terminal and navigate to the frontend directory:

```bash
cd CerealFrontend
```

Install the npm dependencies:

```bash
npm ci
```

Start the Vite development server:

```bash
npm run dev
```

Vite will display the local development URL in the terminal, typically:

```text
http://localhost:5173
```

The frontend is currently an initial React/Vite/TypeScript setup and does not yet contain API integration.

### Backend database health check

The API also provides a database health endpoint:

```http
GET /api/health/database
```

This endpoint checks whether the application can connect to PostgreSQL.

---

## 5. Database Setup

The application uses PostgreSQL with a database named:

```text
CerealDatabase
```

The main table is named `cereals`.

### Create the database

Create the database in PostgreSQL:

```sql
CREATE DATABASE "CerealDatabase";
```

Connect to the newly created database and execute the SQL script located at:

```text
Database/DatabaseSetup.sql
```

### Database schema

The setup script creates the `cereals` table:

```sql
CREATE TABLE IF NOT EXISTS cereals
(
    id INTEGER GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,

    name VARCHAR(255) NOT NULL,
    mfr VARCHAR(10) NOT NULL,
    type VARCHAR(10) NOT NULL,

    calories INTEGER NOT NULL,
    protein INTEGER NOT NULL,
    fat INTEGER NOT NULL,
    sodium INTEGER NOT NULL,

    fiber NUMERIC(12, 6) NOT NULL,
    carbo NUMERIC(12, 6) NOT NULL,

    sugars INTEGER NOT NULL,
    potass INTEGER NOT NULL,
    vitamins INTEGER NOT NULL,
    shelf INTEGER NOT NULL,

    weight NUMERIC(12, 6) NOT NULL,
    cups NUMERIC(12, 6) NOT NULL,
    rating NUMERIC(12, 6) NOT NULL
);
```

### Database access

Database access is handled through the `DatabaseConnection` class.

The repository uses Npgsql and handwritten SQL statements with parameters to interact with PostgreSQL.

This approach avoids relying on Entity Framework migrations and gives direct control over database queries.

The database connection string is retrieved from User Secrets using:

```text
ConnectionStrings:CerealDatabase
```

---

## 6. Configuration and Authentication

The API uses JWT Bearer Authentication to protect endpoints that modify cereal data.

### JWT configuration

The following settings must be configured using User Secrets:

| Key | Description |
|---|---|
| `Jwt:Key` | Secret signing key, stored as Base64 |
| `Jwt:Issuer` | Token issuer |
| `Jwt:Audience` | Intended token audience |
| `Jwt:ExpiresInMinutes` | Token lifetime in minutes |
| `Jwt:Username` | Login username |
| `Jwt:Password` | Login password |

Example commands:

```bash
dotnet user-secrets set "Jwt:Key" "YOUR_BASE64_ENCODED_KEY"
dotnet user-secrets set "Jwt:Issuer" "CerealApi"
dotnet user-secrets set "Jwt:Audience" "CerealApiClient"
dotnet user-secrets set "Jwt:ExpiresInMinutes" "60"
dotnet user-secrets set "Jwt:Username" "YOUR_USERNAME"
dotnet user-secrets set "Jwt:Password" "YOUR_PASSWORD"
```

Use a securely generated signing key and a strong password. Do not commit credentials or signing keys to source control.

### Authentication flow

1. The client sends a username and password to the login endpoint.
2. The API validates the credentials.
3. If the credentials are valid, the API generates a JWT.
4. The client receives an access token.
5. The client includes the token in the `Authorization` header when calling protected endpoints.

Example authorization header:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

If the credentials are invalid, the API returns `401 Unauthorized`.

---

## 7. API Endpoints

The following endpoints are available.

### Health check

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/health/database` | Public |

Checks whether the API can connect to the PostgreSQL database.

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

A successful response contains an access token and its token type.

### Retrieve cereals

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/cereals` | Public |

Returns cereal products.

The endpoint supports filtering and sorting through query parameters.

Example:

```http
GET /api/cereals?type=C&fat=1&fatOperator=eq
```

Filtering supports numeric comparison operators:

| Operator | Meaning |
|---|---|
| `eq` | Equal to |
| `neq` | Not equal to |
| `gt` | Greater than |
| `lt` | Less than |
| `gte` | Greater than or equal to |
| `lte` | Less than or equal to |

Numeric filters use the corresponding operator parameter, for example:

```text
protein=2&proteinOperator=gt
```

The API also supports filtering by manufacturer and cereal type, as well as minimum and maximum rating.

Sorting is supported through:

```text
sortBy
sortDirection
```

The sort direction accepts `ASC` or `DESC`.

Supported sorting fields include:

- `name`
- `mfr`
- `type`
- `calories`
- `protein`
- `fat`
- `sodium`
- `fiber`
- `carbo`
- `sugars`
- `potass`
- `vitamins`
- `shelf`
- `weight`
- `cups`
- `rating`

Example:

```http
GET /api/cereals?sortBy=rating&sortDirection=DESC
```

### Retrieve a cereal by ID

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/cereals/{id}` | Public |

Returns a specific cereal product.

Example:

```http
GET /api/cereals/1
```

If the cereal exists, the API returns the product. Otherwise, it returns `404 Not Found`.

### Create or update a cereal

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/cereals` | JWT required |

This endpoint supports both creating and updating cereal products.

- If the cereal has no ID (`Id = 0`), a new product is created.
- If the cereal has an existing positive ID, the existing product is updated.
- If a positive ID does not exist, the API returns `400 Bad Request`.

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
| 201 Created | Cereal successfully created |
| 200 OK | Cereal successfully updated |
| 400 Bad Request | Invalid input or unknown update ID |
| 401 Unauthorized | Missing or invalid JWT |

### Import cereals from CSV

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/cereals/import` | JWT required |

Imports cereal products from the CSV dataset.

The import is manual and must be triggered through this endpoint.

The import is only allowed when the `cereals` table is empty. If the table already contains data, the import is cancelled to prevent accidental duplication or overwriting.

Example:

```http
POST /api/cereals/import
Authorization: Bearer YOUR_ACCESS_TOKEN
```

Possible responses include:

| Status code | Description |
|---|---|
| 200 OK | Import completed |
| 401 Unauthorized | Missing or invalid JWT |
| 409 Conflict | Database already contains cereal data |

### Retrieve a cereal image

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/cereals/{id}/image` | Public |

Returns the image associated with a cereal product.

The image service uses the cereal's manufacturer information to determine which image should be returned.

Example:

```http
GET /api/cereals/1/image
```

If the cereal or its image cannot be found, the API returns an appropriate error response.

### Delete a cereal

| Method | Endpoint | Access |
|---|---|---|
| DELETE | `/api/cereals/{id}` | JWT required |

Deletes a cereal product by ID.

Example:

```http
DELETE /api/cereals/1
Authorization: Bearer YOUR_ACCESS_TOKEN
```

Possible responses:

| Status code | Description |
|---|---|
| 204 No Content | Cereal successfully deleted |
| 401 Unauthorized | Missing or invalid JWT |
| 404 Not Found | Cereal does not exist |

---

## 8. CSV Import and Images

### CSV parsing

The application uses CsvHelper to parse cereal data from `cereal.csv`.

The dataset contains 77 cereal products and uses semicolons (`;`) as delimiters.

The CSV contains a header row followed by a row describing the data types of each column. The parser skips the data-type row before converting the remaining records into `Cereal` objects.

The parser uses invariant culture to correctly handle decimal values.

The CSV file must be available as:

```text
cereal.csv
```

in the application's content root directory.

### Import process

CSV import is handled by the `CerealImportService`.

The process is:

1. The client sends an authenticated request to `/api/cereals/import`.
2. The import service locates `cereal.csv`.
3. The `CerealParser` converts the CSV records into `Cereal` objects.
4. The repository checks whether the database table is empty.
5. If the table is empty, the records are inserted into PostgreSQL.
6. If the table already contains data, the import is cancelled.

The repository uses a database transaction and an exclusive table lock during import to help prevent concurrent imports from inserting duplicate datasets.

### Product images

The application also supports retrieving cereal product images.

Images are handled by the `CerealImageService`, which maps manufacturer codes to image paths.

The controller exposes these images through:

```text
GET /api/cereals/{id}/image
```

The image endpoint uses the cereal's manufacturer to determine which image to return.

Images are served as physical files from the application's web root.

---

## 9. Testing

The project contains a separate test project:

```text
Cereal-API-Test
```

The test project uses MSTest and Moq.

Both unit tests and repository integration tests are included.

### Test coverage

| Test class | Number of tests | Purpose |
|---|---:|---|
| `CerealParserTests` | 3 | CSV parsing and data validation |
| `CerealImageServiceTests` | 3 | Manufacturer image mapping |
| `CerealServiceTests` | 8 | Service-layer CRUD operations |
| `CerealImportServiceTests` | 4 | CSV import service behavior |
| `CerealControllerTests` | 15 | Controller responses and endpoint logic |
| `AuthControllerTests` | 4 | Login and JWT generation |
| `CerealRepositoryTests` | 13 | PostgreSQL repository integration tests |
| **Total** | **50** | |

### Unit tests

Unit tests use mocked dependencies where appropriate.

They verify that individual components behave correctly without requiring every test to access the database.

### Repository integration tests

The repository integration tests use a separate PostgreSQL database:

```text
CerealDatabase_Test
```

This database must be created separately from the main `CerealDatabase`.

The test project has its own User Secrets configuration and uses the connection string key:

```text
ConnectionStrings:CerealDatabase
```

The connection string must point to `CerealDatabase_Test`.

The integration test setup checks the database name before executing tests. It also clears the test table before each test and resets the identity sequence.

**Important:** Never configure the test project to use the production or development database. The repository tests execute destructive cleanup operations against the test table.

### Run the tests

From the repository root, run:

```bash
dotnet test
```

Alternatively, run the test project directly:

```bash
dotnet test Cereal-API-Test/Cereal-API-Test.csproj
```

The expected result is 50 passing tests.

---

## 10. GitHub Actions and Continuous Integration

The repository uses **GitHub Actions** to automatically build and validate the backend and frontend.

The workflow is located at:

```text
.github/workflows/github-actions-CI.yml
```

It is triggered automatically whenever code is pushed to the repository or a pull request is created.

### Workflow overview

The CI workflow contains two separate jobs:

| Job | Purpose |
|---|---|
| Backend | Restore dependencies, build the .NET application, and run backend tests |
| Frontend | Install npm dependencies, run ESLint, and build the React application |

Both jobs run on GitHub-hosted Ubuntu runners.

### Backend CI

The backend job performs the following steps:

1. Checks out the repository.
2. Sets up the .NET 10 SDK.
3. Restores NuGet dependencies.
4. Builds the backend in Release configuration.
5. Runs the backend test project.

The backend job also starts a temporary PostgreSQL service using a Docker image.

This database is used by the repository integration tests, which require a real PostgreSQL database.

The workflow:

- Creates a temporary database named `CerealDatabase_Test`.
- Configures a connection string through an environment variable.
- Creates the required database table using `DatabaseSetup.sql`.
- Runs the backend tests against the temporary database.

The database is isolated from the local development database and is removed when the GitHub Actions job finishes.

This makes it possible to run the integration tests automatically without requiring a separately hosted database.

### Frontend CI

The frontend job performs the following steps:

1. Checks out the repository.
2. Sets up Node.js.
3. Installs npm dependencies using `npm ci`.
4. Runs ESLint using `npm run lint`.
5. Builds the frontend using `npm run build`.

Frontend tests are not currently enabled because frontend functionality and tests have not yet been implemented.

The workflow can be extended with frontend tests when they are added.

### How to use GitHub Actions

No manual command is required to start the CI workflow.

Whenever changes are pushed to GitHub:

```bash
git add .
git commit -m "Describe your changes"
git push
```

GitHub Actions automatically starts the workflow.

To view the results:

1. Open the repository on GitHub.
2. Navigate to the **Actions** tab.
3. Select the latest `CI` workflow run.
4. Open either the backend or frontend job to inspect the individual steps and their results.

A successful workflow indicates that the backend builds, the backend tests pass, and the frontend passes its lint and build checks.

If a workflow fails, GitHub Actions provides logs for the failing step. These logs can be used to identify and resolve build errors, test failures, or configuration problems.

### Why use continuous integration?

Continuous integration helps ensure that changes do not unintentionally break existing functionality.

It provides several benefits:

- Automatically verifies backend builds.
- Runs the automated test suite after changes.
- Tests database functionality using a temporary PostgreSQL instance.
- Checks frontend code quality through ESLint.
- Ensures that the frontend can be built successfully.
- Helps identify problems before changes are merged into the main branch.

The CI workflow provides an automated validation process for the project whenever new changes are introduced.

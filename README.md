# Employee Management System — Week 1 and Week 2

This solution carries the Week 1 C# console practice app into the Week 2 employee REST API. The console app still uses in-memory data; the API uses SQLite persistence.

## Week 1 learning plan

| Day | Learn and practice |
|---|---|
| 1 | C# types, control flow, methods, strings, arrays, nullable values, exceptions; process employee records; solve **Concatenation of Array**. |
| 2 | Classes, encapsulation, inheritance, polymorphism, interfaces, records, structs, SOLID; solve **Number of Steps to Reduce a Number to Zero**. |
| 3 | Collections, generics, lambdas, LINQ, deferred execution; filter, project, sort, group, and search employees; solve **Contains Duplicate**. |
| 4 | `Task`, `async`/`await`, cancellation, SDK, CLI, NuGet, project structure; solve **Best Time to Buy and Sell Stock**. |
| 5 | Refactor, debug, explain design decisions; solve **Valid Anagram** and complete the Gate 1 walkthrough. |

For each coding problem, explain the approach and edge cases, state time and space complexity, and test at least two cases.

## Project layout

```text
src/
  EmployeeManagement.Domain/         Models, interfaces, enums, and value types
  EmployeeManagement.Infrastructure/ In-memory repositories and sample data
  EmployeeManagement.Services/       Employee operations and LINQ practice
  EmployeeManagement.ConsoleApp/     Interactive menu and automated demo
  EmployeeManagement.Api/            Week 2 controllers, HTTP contracts, auth, and middleware
tests/
  EmployeeManagement.Tests/          Week 1 and Week 3 unit/API tests
docs/
  week1-verification.txt             Week 1 build and demo evidence
  week3-*.md                         Week 3 performance, review, and demo guides
  week3-verification.txt             Week 3 build and test evidence
```

The API uses the same domain and service layers, with EF Core SQLite repositories and migrations in Infrastructure.

## Domain model and object-oriented design

```mermaid
classDiagram
    BaseEntity <|-- Employee
    BaseEntity <|-- Department
    Employee <|-- Manager
    Employee *-- Address
    Employee *-- Compensation
    IRepository <|-- IEmployeeRepository
    IRepository <|-- IDepartmentRepository
    IEmployeeRepository <|.. InMemoryEmployeeRepository
    IDepartmentRepository <|.. InMemoryDepartmentRepository
    InMemoryRepository~Employee~ <|-- InMemoryEmployeeRepository
    InMemoryRepository~Department~ <|-- InMemoryDepartmentRepository
```

| SOLID principle | Example in this Week 1 app |
|---|---|
| Single responsibility | `Employee` models one employee; repositories store data; services coordinate operations. |
| Open/closed | `Manager` extends `Employee` and overrides its display label. |
| Liskov substitution | A `Manager` can be used anywhere an `Employee` is accepted. |
| Interface segregation | Employee and department repository interfaces expose the operations their callers need. |
| Dependency inversion | Services depend on repository interfaces; in-memory repositories implement them. |

`Address` is a record reference type and `Compensation` is a readonly record struct value type. The examples use constructor validation and nullable `Address?` to practice basic C# type and null-safety concepts.

## LINQ exercises

All methods accept in-memory employee collections and return materialized results. Let `n` be employee count, `k` result count, and `u` distinct department count.

| # | Method | Input → output | Main operators | Time | Space |
|---:|---|---|---|---:|---:|
| 1 | `FilterByDepartment` | Employees + department ID → matching employees | `Where`, `ToList` | O(n) | O(k) |
| 2 | `ProjectDisplayLabels` | Employees → display-label strings | `Select`, `ToList` | O(n) | O(n) |
| 3 | `SortByName` | Employees → surname/first-name order | `OrderBy`, `ThenBy` | O(n log n) | O(n) |
| 4 | `CountByDepartment` | Employees → department count dictionary | `GroupBy`, `ToDictionary` | O(n) | O(n) |
| 5 | `SearchByName` | Employees + search text → matches | `Where`, `Contains` | O(n) | O(k) |
| 6 | `GetDistinctDepartmentIds` | Employees → sorted unique department IDs | `Select`, `Distinct`, `OrderBy` | O(n + u log u) | O(u) |
| 7 | `HasEmployeesInDepartment` | Employees + department ID → Boolean | `Any` | O(n) worst case | O(1) |
| 8 | `AllHaveEmailDomain` | Employees + domain → Boolean | `All`, `EndsWith` | O(n) worst case | O(1) |

`Any` and `All` stop as soon as their result is known. `AllHaveEmailDomain` follows LINQ semantics: an empty sequence returns `true`.

## Sample console inputs and outputs

Run the interactive app, enter the listed option, and follow any prompt.

**1. List employees**

Input: `1`

```text
Employees sorted by name:
- Pam Beesly (Staff), pam@example.com, salary ₹ 68,000
- Manager: Sarah Connor, sarah@example.com, salary ₹ 1,45,000
- Bob Jones (Staff), bob@example.com, salary ₹ 92,000
- Alice Smith (Staff), alice@example.com, salary ₹ 1,20,000
```

**2. Search by name**

Inputs: `2`, then `Smith`

```text
Search results for 'Smith':
- Alice Smith (Staff)
```

**3. Count employees by department**

Input: `3`

```text
Employees per department:
- Engineering: 3
- People: 1
```

## Run, build, and test

Install the .NET 8 SDK and run these commands from the repository root:

```powershell
dotnet restore .\EmployeeManagement.sln
dotnet build .\EmployeeManagement.sln
dotnet run --project .\src\EmployeeManagement.ConsoleApp
dotnet run --project .\src\EmployeeManagement.ConsoleApp -- --demo
dotnet test .\EmployeeManagement.sln
```

The interactive menu supports listing and searching employees, counting employees by department, running the eight LINQ exercises, processing employees asynchronously, and displaying the five coding exercises.

The captured build and demo output is in [`docs/week1-verification.txt`](docs/week1-verification.txt).

## Week 1 coding exercises

| Day | Exercise |
|---:|---|
| 1 | LeetCode 1929 — Concatenation of Array |
| 2 | LeetCode 1342 — Number of Steps to Reduce a Number to Zero |
| 3 | LeetCode 217 — Contains Duplicate |
| 4 | LeetCode 121 — Best Time to Buy and Sell Stock |
| 5 | LeetCode 242 — Valid Anagram |

Solutions are in `LeetCodeWeek1.cs`; tests include normal and edge cases.

## Day 5 checkpoint walkthrough

- **Class:** `Employee` validates constructor inputs and holds name, department, role, and compensation. `Manager` inherits it and overrides `GetDisplayLabel()`.
- **LINQ:** `CountByDepartment` groups employees by `DepartmentId`, then converts each group into a dictionary entry containing its count.
- **Async:** `EmployeeService.ProcessEmployeesAsync` awaits a cancellable delay for each employee, reports progress, and propagates `OperationCanceledException` when cancellation is requested.
- **Debug exercise:** Change `StringComparison.OrdinalIgnoreCase` to `StringComparison.Ordinal` in `SearchByName`, run `dotnet test --filter FullyQualifiedName~LinqExercises_SearchIsCaseInsensitive`, observe the lowercase-search failure, then restore the case-insensitive comparison.

The code and test suite provide review evidence; the learner still needs to complete the live knowledge check and explain the walkthrough.

## Week 2 — REST API, layers, persistence, and authorization

The Week 2 API is a controller-based ASP.NET Core application. Dependencies flow from API to Services and Infrastructure, while both use Domain contracts and entities. Controllers own HTTP concerns and DTO validation; services coordinate domain operations; EF Core repositories persist data in SQLite.

```mermaid
flowchart LR
    Client --> Controller[API controllers and DTOs]
    Controller --> EmployeeService[Employee services]
    EmployeeService --> EmployeeRepoContract[Domain employee repository interface]
    DepartmentService[Department service] --> DepartmentRepoContract[Domain department repository interface]
    DepartmentService --> EmployeeRepoContract
    EmployeeRepo[EF employee repository] -. implements .-> EmployeeRepoContract
    DepartmentRepo[EF department repository] -. implements .-> DepartmentRepoContract
    EmployeeRepo --> DbContext[EF Core DbContext]
    DepartmentRepo --> DbContext
    DbContext --> SQLite[(SQLite)]
```

```mermaid
flowchart LR
    Client --> Logging[Request logging]
    Logging --> Errors[Exception handler]
    Errors --> Authentication --> Authorization --> Controller[API controller]
    Controller --> Service[Application service]
    Service --> Repository[Infrastructure repository]
    Repository --> Database[(SQLite)]
```

The first two pipeline stages wrap the endpoint so logs include the final HTTP status.

| Lifetime | Week 2 registration | Why it fits |
|---|---|---|
| Transient | `IEmployeeResponseMapper` | Stateless API response mapping; a new lightweight mapper can be created when requested. |
| Scoped | `EmployeeManagementDbContext`, repositories, employee and department services | One unit of work per HTTP request; these services use the scoped database context. |
| Singleton | `TimeProvider.System` | Stateless system clock shared safely across requests; used to set JWT expiry. |

### Run the API

Use .NET 8 SDK. Create a development-only signing key in User Secrets; it is not stored in this repository:

```powershell
$keyBytes = New-Object byte[] 32
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($keyBytes)
$jwtKey = [Convert]::ToBase64String($keyBytes)
dotnet user-secrets set "Jwt:SigningKey" $jwtKey --project .\src\EmployeeManagement.Api
Remove-Variable jwtKey, keyBytes, rng
dotnet run --project .\src\EmployeeManagement.Api
```

On startup, EF Core applies the checked-in SQLite migrations and seeds Engineering and People departments. The local `employee-management.db` file is ignored by Git. In Development, Swagger UI is available at `http://localhost:5080/swagger`.

Default settings are in `appsettings.json`; `appsettings.Development.json` raises API and EF Core logging for local learning. Production uses the default settings and must receive its signing key from a secret provider or environment variable. Employee list/filter/page queries use `AsNoTracking()` and apply search, department filtering, ordering, count, and page limits in SQLite. Update and delete load tracked entities so EF Core can persist changes. Development EF logs show generated database commands without enabling sensitive-value logging.

To create and apply later schema changes, install the matching EF tool and run:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.32
dotnet ef migrations add DescribeYourChange --project .\src\EmployeeManagement.Infrastructure --startup-project .\src\EmployeeManagement.Api --output-dir Data\Migrations
dotnet ef database update --project .\src\EmployeeManagement.Infrastructure --startup-project .\src\EmployeeManagement.Api
```

### Endpoints and HTTP behavior

| Endpoint | Behavior | Access |
|---|---|---|
| `GET /api/employees?page=1&pageSize=20` | Filter by `search` and/or `departmentId`; returns a page and total count | Public |
| `GET /api/employees/{id}` | Get one employee | Public |
| `GET /api/departments` | List seeded departments | Public |
| `POST /api/employees` | Create an employee; validates fields, department, and unique email | Admin role |
| `PUT /api/employees/{id}` | Update an employee; role changes are rejected | Admin role |
| `DELETE /api/employees/{id}` | Delete an employee | Admin role |
| `GET /api/employees/management-summary` | Protected management summary | Admin role |

The API returns `201 Created` for a successful create, `204 No Content` for update/delete, `400` validation Problem Details, `401` when a protected route has no valid token, `403` when the token lacks the Admin role, `404` for missing records, and `409` for a duplicate email. `EmployeeManagement.Api.http` contains a walkthrough for these responses, including an unauthenticated request, a forbidden Employee token, and successful Admin operations. Swagger documents the Bearer scheme and request/response models.

| Status | Example |
|---:|---|
| `200` | List, filter, or retrieve employees/departments |
| `201` | Employee created; response includes its URL and representation |
| `204` | Employee updated or deleted |
| `400` | Invalid DTO, page arguments, role, or department reference; returned as validation Problem Details |
| `401` | Protected operation called without a valid bearer token |
| `403` | Valid Employee token used for an Admin-only operation |
| `404` | Employee ID does not exist |
| `409` | Email already belongs to another employee |

Example validation response:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": ["The Email field is not a valid e-mail address."]
  }
}
```

Request logging middleware records method, path, status, and duration without logging request bodies. Repositories and services are scoped because they use the request-scoped EF `DbContext`. DTO validation is automatic through `[ApiController]`; domain and service errors are converted to consistent Problem Details by the exception handler.

`POST /api/auth/dev-token` issues short-lived Employee or Admin tokens only in Development to exercise `401` and `403` behavior. It is disabled in other environments. Set `Jwt:SigningKey` through User Secrets or the `Jwt__SigningKey` environment variable, use at least 32 random bytes, and never commit the key.

## Week 3 — Testing, performance, and production readiness

Week 3 continues this repository and API. The test project now includes service unit tests and `WebApplicationFactory` API integration tests backed by isolated in-memory SQLite databases. They cover authentication policy results, DTO validation, CRUD, duplicate email, stable paging for tied names, not-found Problem Details, and database health.

Run the full verification from the repository root:

```powershell
dotnet restore .\EmployeeManagement.sln
dotnet build .\EmployeeManagement.sln -c Release
dotnet test .\EmployeeManagement.sln -c Release
```

The API exposes `GET /health`, which checks database connectivity without returning connection details. Request logging records method, path, final status, and elapsed time; Development settings enable EF command logging without sensitive parameter values. The `dotnet build` and `dotnet test` commands above are the documented local build/test pipeline.

Operational risks to disclose: this training API uses a local SQLite file; contains-name search can scan rows; total-count pagination makes an additional query; and the demo token issuer is Development-only. Page size is capped at 100. See [the data-access review](docs/week3-data-access-review.md) and [final assessment guide](docs/week3-final-assessment.md) for the details and demonstration notes.

Week 3 uses the syllabus-approved EF Core versus Dapper comparison rather than introducing an unneeded Dapper package or claiming an unmeasured benchmark. See [the data-access review](docs/week3-data-access-review.md) for trade-offs, current query behavior, and the contains-search performance risk. [The code-review record](docs/week3-code-review.md) documents three findings, fixes, regression tests, and the injected pagination-ordering exercise. [The final-assessment guide](docs/week3-final-assessment.md) lists known limitations, build/test steps, the five-minute walkthrough, and a scorecard to complete during the live Gate 3 review.

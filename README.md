# Week 1 C# Practice App

A small employee console app for practicing C# and .NET fundamentals. It uses in-memory data only and has no database or hosted service dependency.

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
tests/
  EmployeeManagement.Tests/          Week 1 unit tests
docs/
  week1-verification.txt             Build and demo run evidence
```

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

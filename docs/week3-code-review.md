# Week 3 — Code review and regression exercise

These findings were checked against the Week 2 implementation. Each finding below is resolved in this Week 3 branch and has a named test or observable behavior.

## Findings

### 1. Medium — tied names did not define a unique page order

**Location:** `EfEmployeeRepository.GetPageAsync`

**Finding:** Ordering only by last name and first name leaves equal-name rows tied. A row can move between pages when the database chooses a different order for ties, causing duplicates or skipped results across pages.

**Resolution:** Added employee ID as the final ordering key in the EF and in-memory page queries.

**Regression test:** `EmployeeApi_PaginatesEqualNamesInStableIdOrder` creates employees with identical names and asserts that every one-row page follows the same stable ID order.

**Defect exercise result:** Removing the ID tie-breaker made the test fail with an order mismatch. Restoring it made the test pass.

### 2. Medium — API behavior was only covered by manual HTTP examples

**Location:** `tests/EmployeeManagement.Tests/WeekThreeApiIntegrationTests.cs`

**Finding:** The `.http` walkthrough was useful for a person, but it did not automatically protect authentication policies, model validation, database-backed CRUD, or Problem Details behavior from regressions.

**Resolution:** Added WebApplicationFactory integration coverage using an isolated in-memory SQLite database for auth roles, create/read/update/delete, validation, duplicate email, not-found errors, paging, and health status.

**Regression tests:** `AdminPolicy_ReturnsUnauthorizedForbiddenAndSuccessForTheSameRoute`, `EmployeeApi_ValidatesCreatesFindsUpdatesAndDeletesEmployees`, `EmployeeApi_PaginatesEqualNamesInStableIdOrder`, and `MissingEmployee_ReturnsNotFoundProblemDetails_AndHealthReportsDatabaseReady`.

The four API tests protect authorization status codes, DTO/error behavior and CRUD persistence, stable search pagination, and not-found/health responses. Service unit tests protect duplicate-email rejection, update conflicts without mutation, and delete results for present versus absent employees.

### 3. Medium — the API had no database readiness endpoint

**Location:** `src/EmployeeManagement.Api/Program.cs`

**Finding:** Operators could not check through HTTP whether the API could reach its SQLite database.

**Resolution:** Added `/health`, which returns `Healthy` only when the database is reachable and does not expose connection details.

**Regression test:** `MissingEmployee_ReturnsNotFoundProblemDetails_AndHealthReportsDatabaseReady` checks the database health response.

## Injected-defect exercise

Temporarily remove `.ThenBy(x => x.Id)` from the page query in `EfEmployeeRepository.GetPageAsync`, then run:

```powershell
dotnet test .\EmployeeManagement.sln --filter FullyQualifiedName~EmployeeApi_PaginatesEqualNamesInStableIdOrder
```

With tied names, the regression test should fail if rows do not follow the asserted ID order. Restore the ID tie-breaker and rerun the command; the test should pass. Do not leave the deliberate defect in the branch.

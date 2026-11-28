# Week 3 — Data access and performance review

## EF Core and Dapper comparison

| Area | EF Core in this API | Dapper alternative |
|---|---|---|
| Querying | LINQ expressions are translated to parameterized SQL; the repository keeps filtering, ordering, count, and paging in SQLite. | SQL is written explicitly and values are passed as parameters; the caller owns query shape and row mapping. |
| Updates | Change tracking is useful for the current update/delete service flow. Read-only list queries use `AsNoTracking()`. | Reads return mapped objects without EF tracking; updates require explicit SQL and transaction handling. |
| Schema | The current project uses EF migrations and model configuration. | Dapper does not replace schema tooling; migrations would remain a separate concern. |
| Fit here | Best fit for the small CRUD API and its entity relationships. | Could fit a measured, read-heavy report where a hand-tuned query is justified. |

No benchmark was run, so this comparison makes no claim that one library is faster for this workload. The current implementation stays on EF Core and avoids adding another data-access dependency without evidence that it is needed.

## Query behavior and performance risk

`EfEmployeeRepository.GetPageAsync` runs a filtered `CountAsync`, then a second query for the requested page. The page query sorts by last name, first name, and the unique employee ID before applying `Skip`/`Take`. This gives stable page boundaries when names tie. Read-only queries use `AsNoTracking()`; updates and deletes load tracked entities.

The name search is a contains search (`LIKE '%term%'`). A leading wildcard prevents a normal B-tree index from efficiently finding the matching name, so this query can scan the filtered rows as the employee table grows. The department foreign-key index helps department filtering, but it does not solve the contains-search scan.

Before changing the query, inspect the SQL and timings in Development logs using representative data. If measurements show the scan is material, consider SQLite full-text search or a prefix-search requirement. Keep the count query only if clients need `TotalCount`/`TotalPages`; otherwise a continuation-token page can avoid the extra count round trip.

The EF query uses provider parameters rather than concatenating user input into SQL, so the search term does not create SQL injection. `%` and `_` still have `LIKE` wildcard meaning in a search term.

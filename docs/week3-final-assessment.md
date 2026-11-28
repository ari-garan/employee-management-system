# Week 3 — Final assessment guide

## Build and test evidence

Run these commands from the repository root:

```powershell
dotnet restore .\EmployeeManagement.sln
dotnet build .\EmployeeManagement.sln -c Release
dotnet test .\EmployeeManagement.sln -c Release
dotnet run --project .\src\EmployeeManagement.Api
```

Use `src/EmployeeManagement.Api/EmployeeManagement.Api.http` to demonstrate successful and failing requests. In Development, verify Swagger at `/swagger` and the database readiness endpoint at `/health`. Week 3 test evidence is captured in `docs/week3-verification.txt` after the final build/test run.

## Five-minute architecture walkthrough

1. **0:00–1:00 — Boundaries:** Show the API controllers/DTOs, Services, Domain contracts, Infrastructure repositories, and SQLite context.
2. **1:00–2:00 — Request flow:** Trace a create request through DTO validation, the employee service, repository, and SQLite migration-backed schema.
3. **2:00–3:00 — Correctness and security:** Demonstrate 400 validation, 401 unauthenticated, 403 insufficient role, and Admin success; explain that token issuing is Development-only.
4. **3:00–4:00 — Quality:** Run the API integration tests and `/health`; explain the stable pagination ordering and the contains-search scan risk.
5. **4:00–5:00 — Trade-offs:** Compare EF Core and Dapper, state known limitations, and describe one regression test and the defect it protects against.

## Known limitations to disclose

- SQLite is suitable for this training application; production deployment needs a selected production database and operational backup/concurrency plan.
- Name search uses a contains pattern and can scan rows as the dataset grows. The query comparison documents options; no performance benchmark has been run.
- The Development token endpoint is a demonstration helper, not a production identity provider. Production must use the organization's authentication service and secret store.
- The API caps page size at 100 and reports total counts, which requires a separate count query for each page request.

## Gate 3 scorecard — complete during the live assessment

| Criterion | Weight | Score | Evidence/notes |
|---|---:|---:|---|
| C# fundamentals | 20 | — | |
| API and architecture | 25 | — | |
| Data and security | 15 | — | |
| Testing and debugging | 15 | — | |
| Interview readiness | 20 | — | |
| Delivery and documentation | 5 | — | |
| **Total** | **100** | **—** | |

The syllabus suggests a 70/100 pass with no critical security or correctness gaps. Complete the scorecard only during the learner/mentor assessment; this document does not claim that the live gate has been passed.

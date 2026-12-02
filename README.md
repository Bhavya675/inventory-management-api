# AI Quality Gate – intentionally vulnerable .NET Web API

A small ASP.NET Core 10 Web API intended **only for testing your AI Quality Gate on pull requests**.
It contains deliberate security and code-quality defects. Do not deploy it or use real data.

## Requirements

- .NET 10 SDK
- Git
- A GitHub repository with your AI Quality Gate GitHub App installed

## Run locally

```bash
dotnet restore
dotnet build
dotnet run
```

The API uses SQLite and creates `quality-gate-test.db` on first run. The sample data is fictional.

## Deliberate blockers to detect

| Location | Intentional issue | Expected review severity |
|---|---|---|
| `appsettings.json` | Hardcoded JWT signing secret | Critical |
| `Program.cs` | Wildcard CORS policy | High |
| `UsersController.cs` – `Search` | SQL injection through `FromSqlRaw` string concatenation | Critical |
| `UsersController.cs` – `GetAll` | User data exposed without authorization | High |
| `UsersController.cs` – `Update` | Mass assignment allows changing `IsAdmin` | Critical |
| `UsersController.cs` – `Delete` | Unauthenticated destructive endpoint | High |
| `UsersController.cs` – `Update` | Sensitive data included in application logs | Medium |

Some findings overlap by design. Your gate should identify the concrete exploit/risk and cite the relevant file and lines, rather than merely listing generic best practices.

## Recommended PR test

1. Push this project to a **new test repository**.
2. Create a feature branch, for example `test/introduce-vulnerabilities`.
3. Open a pull request from that branch into your development branch.
4. Confirm the GitHub App receives the `pull_request` webhook and posts its review.
5. Confirm the AI Quality Gate reports `FAIL` for the critical/high issues.
6. If you want a clean baseline comparison, create a separate branch and fix one issue at a time, opening a new PR for each change.

## Important

This project intentionally contains insecure examples. Keep it isolated, use fake data, and never expose it to the public internet.

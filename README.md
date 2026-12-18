# Campus Library API — Lab 4 (.NET)

This repository contains the .NET implementation of the Campus Library API used in Lab 4. The service rebuilds the Lab 2 REST contract with ASP.NET Core 10 minimal APIs and in-memory storage.

The project implements:

- `GET`, `POST`, `PUT`, and `DELETE` operations for books.
- `GET` and `POST` operations for members.
- Loan creation and return operations.
- DataAnnotations validation, including rejection of blank book titles/authors and member names.
- Book title and member name length limits, 13-digit ISBN validation, and loan limits.
- RFC 9457-style problem details for failures.
- Correlation IDs with the `X-Correlation-Id` response header.
- OpenAPI in the Development environment.
- xUnit + `WebApplicationFactory` contract tests.
- Docker Compose support.

## Repository structure

```text
library-dotnet.sln       Visual Studio solution
dotnet/                  ASP.NET Core 10 service
dotnet/Domain/           DTOs and domain records
dotnet/Endpoints/        Minimal API endpoint groups
dotnet/Services/         Stores and loan business logic
dotnet.tests/            xUnit contract tests
docs/                    API contract
Captures/                Lab 4 verification screenshots
docker-compose.yml       Local container configuration
global.json              Preferred .NET SDK selection
```

## Requirements

- Visual Studio 2026 with the **ASP.NET and web development** workload.
- .NET 10 SDK. This repository selects SDK `10.0.405` through `global.json`, with feature-band roll-forward enabled.
- Docker Desktop if running through Docker Compose.

Visual Studio 2026 can install or update the required .NET workload through **Tools > Get Tools and Features**.

## Open and run in Visual Studio 2026

1. Start Visual Studio 2026.
2. Select **Open a project or solution**.
3. Open `library-dotnet.sln` from the repository root.
4. In Solution Explorer, set `dotnet` / `Library` as the startup project if it is not already selected.
5. Confirm that the `http` launch profile is selected. The configured address is `http://localhost:8081`.
6. Press **Ctrl+F5** to start without debugging, or **F5** to start with debugging.

The service should be available at:

- API base: `http://localhost:8081`
- Books: `http://localhost:8081/api/books`
- OpenAPI: `http://localhost:8081/openapi/v1.json` in Development

To use the supplied HTTP requests, open [dotnet/Hello.http](dotnet/Hello.http), select the `http` environment/profile if prompted, and use **Send Request**.

## Run from a terminal

From the repository root:

```powershell
dotnet restore library-dotnet.sln
dotnet run --project dotnet\Library.csproj
```

The launch profile in `dotnet/Properties/launchSettings.json` starts the service on port 8081.

To build without running:

```powershell
dotnet build library-dotnet.sln
```

## Run tests in Visual Studio 2026

1. Open **Test > Test Explorer**.
2. If tests are not listed, build the solution with **Build > Build Solution**.
3. Select **Run All Tests**.

The contract test project is `dotnet.tests`; it uses xUnit and `Microsoft.AspNetCore.Mvc.Testing`.

From the terminal:

```powershell
dotnet test library-dotnet.sln
```

Expected result: 11 tests passed.

## API contract summary

| Method | Path | Success | Errors |
|---|---|---|---|
| GET | `/api/books` | 200 | |
| GET | `/api/books/{id}` | 200 | 404 |
| POST | `/api/books` | 201 + `Location` | 400 |
| PUT | `/api/books/{id}` | 200 | 400, 404 |
| DELETE | `/api/books/{id}` | 204 | 404 |
| GET | `/api/members` | 200 | |
| POST | `/api/members` | 201 | 400 |
| POST | `/api/loans` | 201 | 400, 404, 409 |
| POST | `/api/loans/{id}/return` | 200 | 404, 409 |

Complete details are in [docs/api-contract.md](docs/api-contract.md).

Example request:

```http
POST http://localhost:8081/api/books
Content-Type: application/json

{
  "title": "The Botany of Desire",
  "author": "Michael Pollan",
  "isbn": "9780375760396"
}
```

## Run with Docker Compose

Make sure Docker Desktop is running.

From the repository root:

```powershell
docker compose up --build library-dotnet
```

The service is published as `http://localhost:8081`, while the container listens internally on port 8080.

Stop and remove the Compose resources:

```powershell
docker compose down
```

## Troubleshooting

- **Port 8081 is already in use:** stop the other process/container using 8081, or change `dotnet/Properties/launchSettings.json` and `docker-compose.yml` together.
- **Tests do not appear:** build the solution first, then refresh Visual Studio Test Explorer.
- **OpenAPI does not load:** OpenAPI is mapped only in the Development environment.
- **SDK is wrong:** run `dotnet --version` from the repository root and confirm `global.json` selects .NET 10.
- **Docker container returns an empty reply immediately after startup:** wait a few seconds for Kestrel to start, then retry.
- **Restore or package errors:** open **Tools > NuGet Package Manager > Package Manager Console** and run `dotnet restore` from the repository root.

## Lab documentation

- [API contract](docs/api-contract.md)
- [Lab 4 verification screenshots](Captures/)

## Lab 4 scope boundary

For this phase, work and changes stay in this `.NetRepo` repository. The Jakarta/IntelliJ Lab 2 project is not to be changed or implemented; IntelliJ is used only for the cross-stack contract run if an original Lab 2 contract suite is available. The later, advanced Jakarta `ContractTest.java` (security, rollback, ownership, and later-lab scenarios) is not the Lab 4 PDF's Lab 2 bridge.

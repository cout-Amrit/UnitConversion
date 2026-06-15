# Unit Conversion API

A RESTful API built with ASP.NET Core (.NET 10.0) for converting values between different units of measurement.

## Features

- Length conversions
- Weight conversions
- Temperature conversions
- Swagger UI support
- Global exception handling
- Extensible architecture
- Unit tests
- Designed for future expansion to hundreds of units and conversion categories

---

## Architecture

The solution follows Clean Architecture principles.

See:

- [Architecture](docs/ARCHITECTURE.md)
- [Design Decisions](docs/DESIGN_DECISIONS.md)

---

## Design Patterns Used

- Strategy Pattern
- Repository Pattern
- Dependency Injection
- Middleware Pattern

---

## Folder Structure

```text
src
├── UnitConversion.Api
├── UnitConversion.Application
├── UnitConversion.Domain
└── UnitConversion.Infrastructure

tests
└── UnitConversion.Tests
```

---

## Supported Units

See:

- [Supported Units](docs/SUPPORTED_UNITS.md)

---

## Test Cases

See:

- [Test Cases](docs/TEST_CASES.md)

---

## Error Handling

See:

- [Error Handling](docs/ERROR_HANDLING.md)

---

## Running Locally

### Clone repository

```bash
git clone <repository-url>
```

### Restore dependencies

```bash
dotnet restore
```

### Build

```bash
dotnet build
```

### Run API

```bash
dotnet run --project src/UnitConversion.Api
```

### Quick example (curl)

With the API running locally, you can test a conversion with `curl` (replace `<port>` with the port printed by `dotnet run`):

```bash
curl -X POST "http://localhost:<port>/api/v1/conversions" \
  -H "Content-Type: application/json" \
  -d '{"value":100,"fromUnit":"meter","toUnit":"feet"}'
```

Note: the exact port may vary; use the port printed by `dotnet run` or the Swagger UI.

---

## Swagger

Once the application starts:

```
https://localhost:<port>/swagger
```

The Swagger UI can be used to validate all API functionality.

---

## Future Enhancements

- Database-backed unit definitions
- Additional conversion categories
- Caching
- API versioning

---

## Trade-offs

Unit metadata is currently stored in-memory for simplicity and to satisfy the requirements of the assignment.

## Additional Documentation

- [Architecture](docs/ARCHITECTURE.md)
- [Design Decisions](docs/DESIGN_DECISIONS.md)
- [Supported Units](docs/SUPPORTED_UNITS.md)
- [Test Cases](docs/TEST_CASES.md)
- [Error Handling](docs/ERROR_HANDLING.md)
- [Future Extensibility](docs/FUTURE_EXTENSIBILITY.md)
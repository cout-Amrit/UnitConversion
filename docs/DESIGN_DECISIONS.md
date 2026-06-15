# Design Decisions

## Strategy Pattern

### Why?

Different conversion categories have different conversion rules.

For example:

- Length conversions are factor-based.
- Weight conversions are factor-based.
- Temperature conversions require formulas.

To isolate category-specific logic, separate converter strategies are used.

### Where is it used?

Interface:

```text
UnitConversion.Application/Interfaces/IUnitConverter.cs
```

Implementations:

```text
UnitConversion.Infrastructure/Converters/LengthConverter.cs
UnitConversion.Infrastructure/Converters/WeightConverter.cs
UnitConversion.Infrastructure/Converters/TemperatureConverter.cs
```

### Benefits

- Open for extension.
- New categories can be added without changing existing converters.

Example:

```text
AreaConverter
VolumeConverter
SpeedConverter
PressureConverter
```

---

## Repository Pattern

### Why?

Business logic should not depend on where unit definitions are stored.

Current implementation stores unit metadata in memory.

Future implementations could use:

- SQL databases
- JSON files
- External APIs

### Where is it used?

Interface:

```text
UnitConversion.Application/Interfaces/IUnitDefinitionRepository.cs
```

Current implementation:

```text
UnitConversion.Infrastructure/Repositories/InMemoryUnitDefinitionRepository.cs
```

### Benefits

Storage implementation can change without affecting converters or services.

---

## Dependency Injection

### Why?

Avoid manual object creation and improve testability.

### Where is it used?

Registrations:

```text
UnitConversion.Infrastructure/DependencyInjection/ServiceCollectionExtensions.cs
```

Examples:

```csharp
services.AddSingleton<IUnitDefinitionRepository,
    InMemoryUnitDefinitionRepository>();

services.AddScoped<IConversionService,
    ConversionService>();
```

### Benefits

- Loose coupling
- Easier unit testing
- Easier replacement of implementations

---

## Middleware Pattern

### Why?

Centralize exception handling.

### Where is it used?

```text
UnitConversion.Api/Middlewares/GlobalExceptionMiddleware.cs
```

Registered in:

```text
Program.cs
```

### Benefits

Consistent error responses and separation of concerns.

---

## Clean Architecture

Projects are separated by responsibility.

```text
API
 ↓
Application
 ↓
Domain
 ↓
Infrastructure
```

### Benefits

- Maintainability
- Testability
- Clear separation of concerns
# Request Flow

```text
Client
   ↓
ConversionsController
   ↓
ConversionService
   ↓
IUnitConverter
   ↓
LengthConverter / WeightConverter / TemperatureConverter
   ↓
IUnitDefinitionRepository
   ↓
InMemoryUnitDefinitionRepository
```

---

# Layer Responsibilities

## API Layer

Contains:

- Controllers
- Middleware
- Program.cs

Responsible for:

- Receiving requests
- Returning responses

---

## Application Layer

Contains:

- DTOs
- Interfaces
- Services
- Validators

Responsible for:

- Business logic orchestration

---

## Domain Layer

Contains:

- Entities
- Enums
- Exceptions

Responsible for:

- Core business concepts

---

## Infrastructure Layer

Contains:

- Repository implementations
- Converter implementations

Responsible for:

- Technical implementations
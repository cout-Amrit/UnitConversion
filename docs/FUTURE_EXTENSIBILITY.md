# Future Extensibility

One of the design goals of this solution is to support future expansion to hundreds of units and conversion categories.

## Current Categories

- Length
- Weight
- Temperature

## Adding New Categories

Examples:

- Area
- Volume
- Speed
- Pressure
- Energy
- Time

To add a new category:

### Step 1

Create a new converter:

```text
AreaConverter.cs
```

which implements:

```text
IUnitConverter
```

### Step 2

Register the converter in:

```text
ServiceCollectionExtensions.cs
```

### Step 3

Add unit definitions to:

```text
InMemoryUnitDefinitionRepository.cs
```

No existing converter needs to be modified.

This follows the Open/Closed Principle and keeps the system maintainable.

## Future Repository Implementations

Current:

```text
InMemoryUnitDefinitionRepository
```

Future possibilities:

- SqlUnitDefinitionRepository
- JsonUnitDefinitionRepository
- ExternalApiUnitDefinitionRepository

Since the application depends on:

```text
IUnitDefinitionRepository
```

changing storage implementation does not affect business logic.
# Test Cases

All test cases show the JSON request body and the expected converted value. Unit names are case-insensitive. Converted results are rounded to 4 decimal places in API responses.

Conversion response shape (example):

```json
{
  "OriginalValue": 100,
  "FromUnit": "meter",
  "ToUnit": "feet",
  "ConvertedValue": 328.084
}
```

---

## Length

### Meter → Feet

Request:

```json
{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "feet"
}
```

Expected:

328.084

---

### Kilometer → Meter

Request:

```json
{
  "value": 1,
  "fromUnit": "kilometer",
  "toUnit": "meter"
}
```

Expected:

1000

---

## Weight

### Kilogram → Pound

Request:

```json
{
  "value": 1,
  "fromUnit": "kilogram",
  "toUnit": "pound"
}
```

Expected:

2.2046

---

### Gram → Kilogram

Request:

```json
{
  "value": 500,
  "fromUnit": "gram",
  "toUnit": "kilogram"
}
```

Expected:

0.5

---

## Temperature

### Celsius → Fahrenheit

Request:

```json
{
  "value": 0,
  "fromUnit": "celsius",
  "toUnit": "fahrenheit"
}
```

Expected:

32

---

### Fahrenheit → Celsius

Request:

```json
{
  "value": 32,
  "fromUnit": "fahrenheit",
  "toUnit": "celsius"
}
```

Expected:

0

---

### Kelvin → Fahrenheit

Request:

```json
{
  "value": 273.15,
  "fromUnit": "kelvin",
  "toUnit": "fahrenheit"
}
```

Expected:

32

---

## Same Unit

Request:

```json
{
  "value": 50,
  "fromUnit": "meter",
  "toUnit": "meter"
}
```

Expected:

50
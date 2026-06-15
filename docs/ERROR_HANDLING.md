# Error Handling

The API uses global exception middleware.

## Invalid Unit

Example:

```json
{
  "value": 100,
  "fromUnit": "abc",
  "toUnit": "meter"
}
```

Response:

```json
{
  "message": "Unit 'abc' is not supported."
}
```

---

## Cross Category Conversion

Example:

```json
{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "kilogram"
}
```

Response:

```json
{
  "message": "Conversion from 'meter' to 'kilogram' is not possible."
}
```
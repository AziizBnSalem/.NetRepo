# Campus Library API contract (Labs 2–6)

This document describes the HTTP contract implemented by the .NET Campus Library API. The service currently stores data in memory, so resources are not persisted across application restarts.

## Endpoints

| Method | Path | Success | Errors |
|---|---|---|---|
| GET | `/api/books` | `200 OK` with a book list | — |
| GET | `/api/books/{id}` | `200 OK` with a book | `404 Not Found` |
| POST | `/api/books` | `201 Created` with the book and a `Location` header | `400 Bad Request` |
| PUT | `/api/books/{id}` | `200 OK` with the updated book | `400 Bad Request`, `404 Not Found` |
| DELETE | `/api/books/{id}` | `204 No Content` | `404 Not Found` |
| GET | `/api/members` | `200 OK` with a member list | — |
| POST | `/api/members` | `201 Created` with the member and a `Location` header | `400 Bad Request` |
| POST | `/api/loans` | `201 Created` with the loan and a `Location` header | `400 Bad Request`, `404 Not Found`, `409 Conflict` |
| POST | `/api/loans/{id}/return` | `200 OK` with the updated loan | `404 Not Found`, `409 Conflict` |

`Location` points to the newly created resource, for example `/api/books/1`, `/api/members/1`, or `/api/loans/1`.

## JSON shapes

Property names are camelCase.

```json
{
  "id": 1,
  "title": "The Botany of Desire",
  "author": "Michael Pollan",
  "isbn": "9780375760396",
  "available": true
}
```

```json
{
  "id": 1,
  "name": "Ada Lovelace",
  "email": "ada@campus.edu"
}
```

```json
{
  "id": 1,
  "bookId": 1,
  "memberId": 1,
  "loanedAt": "2026-12-18T10:15:30.123Z",
  "returnedAt": null
}
```

`loanedAt` and non-null `returnedAt` values are UTC ISO-8601 timestamps. `returnedAt` is `null` while the loan is active.

## Validation and business rules

- Book `title` and `author` must not be blank. The title is limited to 200 characters.
- Book `isbn` must contain exactly 13 digits.
- Member `name` must not be blank and is limited to 100 characters; `email` must be a valid email address.
- Loan `bookId` and `memberId` must be positive IDs.
- A book can have at most one active loan; attempting another loan for that book returns `409 Conflict`.
- A member may have at most 3 active loans; attempting a fourth returns `409 Conflict`.
- Returning a loan that has already been returned returns `409 Conflict`.
- A loan request referencing a book or member that does not exist returns `404 Not Found`.

## Error responses

API error responses use `application/problem+json` with an RFC 9457 problem details body. The body includes `type`, `title`, and `status`; it may also include `detail` and `instance`. Validation failures include an `errors` object mapping field names to validation messages, for example:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": ["Title cannot be blank"]
  }
}
```

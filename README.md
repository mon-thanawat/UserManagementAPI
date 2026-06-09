# UserManagementAPI

This project combines all 3 activities for the TechHive Solutions User Management API.

## Project Summary

The API supports user management for HR and IT departments. It includes CRUD operations, validation, debugging improvements, and middleware for logging, authentication, and error handling.

## Activity 1: Writing and Enhancing API Code with Copilot

Implemented CRUD endpoints:

- `GET /api/users` - Retrieve all users
- `GET /api/users/{id}` - Retrieve user by ID
- `POST /api/users` - Add a new user
- `PUT /api/users/{id}` - Update an existing user
- `DELETE /api/users/{id}` - Delete a user

Copilot helped by:

1. Generating boilerplate ASP.NET Core Web API setup.
2. Creating the User model.
3. Generating the UsersController CRUD methods.
4. Suggesting Swagger configuration.

## Activity 2: Debugging API Code with Copilot

Bugs identified:

1. Missing validation for user input.
2. Non-existent users needed proper `404 Not Found` responses.
3. PUT requests could contain mismatched route and body IDs.
4. API needed better error handling.

Fixes applied:

1. Added Data Annotations such as `Required`, `EmailAddress`, and `StringLength`.
2. Added `NotFound` responses for missing users.
3. Added ID mismatch validation in PUT.
4. Added safer response messages.
5. Added a test error endpoint for middleware testing.

Copilot helped by:

1. Suggesting validation attributes.
2. Identifying missing error handling logic.
3. Improving controller response patterns.
4. Helping test invalid inputs and non-existent IDs.

## Activity 3: Managing Middleware with Copilot

Middleware added:

1. `ErrorHandlingMiddleware`
   - Catches unhandled exceptions.
   - Returns JSON response: `{ "error": "Internal server error." }`

2. `TokenAuthenticationMiddleware`
   - Validates the `Authorization` header.
   - Requires this token:

   ```text
   Authorization: Bearer techhive-secret-token
   ```

3. `RequestLoggingMiddleware`
   - Logs HTTP method.
   - Logs request path.
   - Logs response status code.

Middleware pipeline order:

```text
ErrorHandlingMiddleware -> TokenAuthenticationMiddleware -> RequestLoggingMiddleware -> Controllers
```

Copilot helped by:

1. Generating middleware class templates.
2. Suggesting the correct middleware pipeline order.
3. Creating token validation logic.
4. Standardizing JSON error responses.
5. Improving security and reliability.

## How to Run

```bash
dotnet restore
dotnet run
```

Or:

```bash
dotnet watch run
```

Swagger opens at the root URL:

```text
https://localhost:7069
```

or

```text
http://localhost:5069
```

## Authentication Token for Testing

In Swagger, click **Authorize** and enter:

```text
Bearer techhive-secret-token
```

In Postman, add this header:

```text
Authorization: Bearer techhive-secret-token
```

## Test Cases

### Valid GET request

```http
GET /api/users
Authorization: Bearer techhive-secret-token
```

Expected result:

```text
200 OK
```

### Missing token

```http
GET /api/users
```

Expected result:

```text
401 Unauthorized
```

### Invalid email

```json
{
  "name": "Test User",
  "email": "invalid-email",
  "department": "IT",
  "isActive": true
}
```

Expected result:

```text
400 Bad Request
```

### Non-existent user

```http
GET /api/users/999
Authorization: Bearer techhive-secret-token
```

Expected result:

```text
404 Not Found
```

### Trigger error middleware

```http
GET /api/users/test-error
Authorization: Bearer techhive-secret-token
```

Expected result:

```json
{
  "error": "Internal server error."
}
```

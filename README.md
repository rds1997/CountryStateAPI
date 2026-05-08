# CountryStateAPI

POC project built using:

- .NET 8 Web API
- Entity Framework Core
- Code First Approach
- Fluent Configuration
- CQRS Pattern
- MediatR
- JWT Authentication
- Fluent Validation
- Swagger
- Unit Testing (xUnit + Moq + FluentAssertions)

---

# Project Structure

- CountryStateAPI.Entity
- CountryStateAPI.Repository
- CountryStateAPI.Business
- CountryStateAPI.Controller
- CountryStateAPI.Repository.UnitTestCase
- CountryStateAPI.Business.UnitTestCase
- CountryStateAPI.Controller.UnitTestCase

---

# Features

## Country APIs
- Create Country
- Get All Countries

## State APIs
- Create State
- Get All States

## Authentication
- JWT Token Generation
- Protected APIs using Authorize attribute

---

# Technologies Used

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- MediatR
- FluentValidation
- Swagger
- xUnit
- Moq
- FluentAssertions

---

# How to Run

1. Update connection string in appsettings.json
2. Run migration commands

```powershell
Add-Migration InitialCreate
Update-Database
```

3. Run project
4. Open Swagger

---

# Sample Login

```json
{
  "username": "admin",
  "password": "admin"
}
```

---

# Author

Ramandeep Singh
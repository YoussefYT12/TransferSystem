# Transfer Management System (C# / .NET 8)

This is a backend system for managing transfer events between stations, built with **Clean Architecture** and **CQRS** pattern.

## 🚀 Features
- **Idempotent Ingestion:** Prevents duplicate processing of the same `event_id`.
- **Thread-Safe Storage:** Uses `ConcurrentDictionary` for high-performance, in-memory data management.
- **Data Validation:** Implemented using **FluentValidation** to ensure data integrity (e.g., non-negative amounts).
- **Unit Testing:** Comprehensive tests covering core business logic and concurrency.
- **Dockerized:** Ready to run in any environment using Docker Compose.

## 🛠️ Tech Stack
- **Framework:** .NET 8 (Web API)
- **Patterns:** CQRS with **MediatR**, Repository Pattern.
- **Validation:** FluentValidation.
- **Testing:** xUnit & FluentAssertions.
- **DevOps:** Docker & Docker Compose.

##  How to Run

### Option 1: Using Docker (Recommended)
From the root directory, run:
```bash
docker-compose up --build
The API will be available at: http://localhost:5169/swagger

### Option 2: Using .NET CLI
1. Navigate to the API folder: cd TransferSystem.Api
2. Run the project: dotnet run.


## 🧪 Running Tests

To execute the unit tests, run the following command:
dotnet test


## 📂 Project Structure

. Domain: Entities.
. Application: Commands, Queries, and Validators , Repository Interfaces.
. Infrastructure: In-memory implementation of repositories.
. Api: Controllers and Middleware configuration.
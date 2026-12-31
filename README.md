
# Shipment Management API

## 1. Project Overview

Shipment Management API is an ASP.NET Core Web API
application developed for a Shipping and Logistics ERP system.

The application manages shipment creation, retrieval,
searching, filtering, pagination, sorting, shipment status
updates, status history and management summary.

## 2. Technologies Used

- C#
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- LINQ
- Swagger / OpenAPI
- xUnit
- Moq

## 3. Project Architecture

The application follows a layered architecture.

- Controllers: Handle HTTP requests and responses.
- Services: Contain business logic and validations.
- Repositories: Handle database operations.
- Models: Define database entities.
- DTOs: Define API request and response objects.
- Middleware: Handle global exceptions.
- Tests: Verify important business scenarios.

## 4. Prerequisites

Install the following:

- Visual Studio 2022
- .NET 8 SDK
- SQL Server / SQL Server LocalDB
- SQL Server Management Studio
- Swagger support

## 5. Database Configuration

Update the connection string in appsettings.json.

Example for SQL Server LocalDB:

Server=(localdb)\MSSQLLocalDB;
Database=ShipmentManagementDB;
Trusted_Connection=True;
TrustServerCertificate=True;

## 6. Database Setup

Open Package Manager Console.

Select ShipmentManagementAPI as the Default Project.

Run:

Add-Migration InitialCreate
Update-Database

If the database migration already exists, do not
create the same migration again.

## 7. Run the Application

Restore packages:

dotnet restore

Build the application:

dotnet build

Run the API:

dotnet run --project ShipmentManagementAPI

Open Swagger using the HTTPS URL displayed in the terminal.

## 8. API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | /api/Shipments | Create shipment |
| GET | /api/Shipments/{id} | Get shipment by ID |
| GET | /api/Shipments/search | Search and filter shipments |
| PUT | /api/Shipments/{id}/status | Update shipment status |
| GET | /api/Shipments/{id}/history | Get shipment status history |
| GET | /api/Shipments/summary | Get management summary |

## 9. Business Validations

- Customer name, origin and destination are mandatory.
- Estimated revenue and cost cannot be negative.
- Arrival date must be later than departure date.
- Shipment number is generated uniquely.
- Invalid status transitions are rejected.
- Closed and Cancelled shipments cannot return to active states.
- Shipment status changes are recorded in status history.

## 10. Unit Testing

The project uses xUnit and Moq.

Run tests:

dotnet test

Important scenarios:

- Successful shipment creation.
- Invalid shipment dates.
- Invalid shipment status transition.
- Management summary calculation.

## 11. Assumptions and Limitations

- Branch and employee IDs are stored as identifiers;
  external employee and branch master-data integration
  is not implemented.
- Authentication and authorization are not implemented.
- Shipment number generation is handled by the application.
- Production deployment and monitoring are outside
  the current assessment scope.
- Management reporting currently uses database queries.

## 12. AI Tools Disclosure

ChatGPT was used as an AI-assisted development tool
for implementation guidance, code suggestions,
debugging support and documentation preparation.

All generated code should be reviewed and tested
before submission.
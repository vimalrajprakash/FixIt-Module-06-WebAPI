# FixIt – Module 6: ASP.NET Core & REST API Development

## Project Name
FixIt – Service Hub

## Use Case
Service Directory REST API

## Objective
Develop a RESTful Web API using ASP.NET Core to manage service information through HTTP endpoints and in-memory data storage.

## Technologies Used
- C#
- .NET
- ASP.NET Core Web API
- REST API
- Swagger / OpenAPI
- JSON
- Git and GitHub

## Service Model

| Property | Data Type |
|---|---|
| Id | int |
| Name | string |
| Category | string |

## API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | /api/services | Retrieve all services |
| GET | /api/services/{id} | Retrieve a service by ID |
| POST | /api/services | Add a new service |
| DELETE | /api/services/{id} | Delete a service |

## Features Implemented
- RESTful API architecture
- Controller-based routing
- In-memory static collection
- Service retrieval
- Service creation
- Service deletion
- Duplicate ID validation
- Request validation
- HTTP status code handling
- Swagger API documentation and testing

## Sample Services
- AC Repair
- TV Repair
- Pipe Leakage Repair
- Wiring Repair
- Bike Servicing

## Project Structure
- Controllers/ServicesController.cs
- Models/Service.cs
- Program.cs
- FixIt.Module6.csproj
- README.md

## How to Run

1. Install the .NET SDK.
2. Open the project directory in a terminal.
3. Execute `dotnet restore`.
4. Execute `dotnet build`.
5. Execute `dotnet run --urls http://localhost:5050`.
6. Open http://localhost:5050/swagger/index.html in a browser.
7. Test the GET, POST and DELETE endpoints.

## HTTP Status Codes
- 200 OK
- 201 Created
- 400 Bad Request
- 404 Not Found
- 409 Conflict

## Data Storage
This assignment uses a static List of Service objects. Data remains available while the application is running. Changes are reset when the application restarts.

## Conclusion
This module demonstrates the implementation of REST API endpoints using ASP.NET Core Web API for the FixIt Service Hub project.

The application is an educational prototype. Persistent database storage, authentication and production-level concurrency handling are outside the scope of this assignment.

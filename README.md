# Employee Management Web API

## Project Overview
This project is an ASP.NET Core Web API developed to manage employee records. It provides CRUD operations to insert, retrieve, update, and delete employee data using SQL Server.

## Technologies Used

- ASP.NET Core Web API (.NET 8.0)
- C#
- SQL Server
- ADO.NET
- Swagger
- Postman

## API Endpoints

| HTTP Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/Values` | Retrieve all employees |
| `GET` | `/api/Values/{id}` | Retrieve employee by ID |
| `POST` | `/api/Values` | Insert a new employee |
| `PUT` | `/api/Values/{id}` | Update employee details |
| `DELETE` | `/api/Values/{id}` | Delete an employee |

## Setup Instructions

1. Clone or download this repository.
2. Open the project in Visual Studio.
3. Run `Database/database.sql` in SQL Server.
4. Update the database connection string in `appsettings.json`.
5. Build and run the project.
6. Open Swagger to explore and test the API endpoints.

## API Testing

The API endpoints have been tested using:
- Postman
- Swagger UI
## Swagger UI Screenshot
![Swagger UI Screenshot](Screenshot%202026-12-08%20151103.png)


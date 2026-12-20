# DevicesSystem API

A REST API for registering and managing devices, built with ASP.NET Core and SQL Server.

## Technologies

- .NET 10
- Entity Framework Core
- SQL Server 2022
- Docker Compose

## Run with Docker Compose

Prerequisites: Docker Desktop with Docker Compose.

1. Set the `DB_PASSWORD` variable in the `.env` file at the project root.
2. From the project root, run:

   ```bash
   docker compose up --build
   ```

3. The API is available at `http://localhost:8080`.
4. To stop the services, run `docker compose down`.

SQL Server is exposed on port `1433`, and its data is persisted in the Docker volume `devices_sql_data`.

## Run the API locally

Prerequisites: .NET 10 SDK and an accessible SQL Server instance.

Configure the `ConnectionStrings:connection` connection string for your environment. Prefer User Secrets or an environment variable (`ConnectionStrings__connection`) and do not commit passwords to source control. For example, from the project root, run:

```bash
dotnet user-secrets set "ConnectionStrings:connection" "Server=localhost,1433;Database=DevicesDb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;" --project src/DevicesSystem.Api
dotnet run --project src/DevicesSystem.Api
```

In the Development environment, OpenAPI documentation is available at `/openapi/v1.json`, and the Scalar UI is available at `/scalar`.

## Endpoints

The base route is `/Devices`.

| Method   | Route           | Description                                                  |
| -------- | --------------- | ------------------------------------------------------------ |
| `POST`   | `/Devices`      | Registers a device.                                          |
| `GET`    | `/Devices`      | Lists devices; accepts optional `brand` and `state` filters. |
| `GET`    | `/Devices/{id}` | Fetches a device by ID.                                      |
| `PATCH`  | `/Devices/{id}` | Partially updates a device.                                  |
| `DELETE` | `/Devices/{id}` | Deletes a device unless it is in use.                        |

## Project dependencies

The solution is organized into layers. The API depends on the Application and Infrastructure projects to expose endpoints and access data.
Application contains the services and depends on Domain and the Exception project.
Infrastructure implements SQL Server access and depends on Domain.
Domain contains the entities and business rules while keeping external dependencies to a minimum.

The main flow is API → Application → Domain. Infrastructure provides the persistence implementations to the application
through dependency injection.

An `appsettings.Development.json` file has been added to facilitate local testing. This file may contain environment-specific settings and sensitive information, so it must not be committed to version control.

dotnet ef migrations add InitialMigration --project src/DevicesSystem.Infrastructure --startup-project src/DevicesSystem.Api

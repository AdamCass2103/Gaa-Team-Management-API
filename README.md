# GAA Team Management API

**Student Name:** Adam Cassidy  
**Module:** Service Oriented Architecture (SOA)  
**Project:** Design & Implement a Web Service  

## Project Overview
This project is a RESTful Web API built using ASP.NET Core (.NET 10). It is designed to manage a GAA team, allowing managers to manage squads, record player statistics, and track matches. 

The project follows a **Design-First** approach and adheres to **Service Oriented Architecture (SOA)** principles, implementing a clean separation of concerns, DTOs, Repository Interfaces, and JWT Authentication.

## Technologies Used
*   **Framework:** ASP.NET Core Web API (.NET 10)
*   **Database (Local):** MySQL (via XAMPP)
*   **Database (Cloud):** SQLite (for production deployment)
*   **ORM:** Entity Framework Core (using `MySql.EntityFrameworkCore`)
*   **Authentication:** JWT (JSON Web Tokens)
*   **Testing:** xUnit, Postman, Scalar UI
*   **Hosting:** MonsterASP.NET

## Architecture & Design Patterns
This project implements several modern software engineering principles:
1.  **CRUD Operations:** Full Create, Read, Update, Delete functionality across 4 entities.
2.  **DTOs (Data Transfer Objects):** Database entities are never returned to the client. DTOs (e.g., `TeamDto`, `PlayerDto`) are used to prevent circular references and expose only the necessary data.
3.  **Repository Pattern (Interfaces):** The data access layer is abstracted using interfaces (e.g., `ITeamRepository`). This decouples the controllers from Entity Framework, making the application easily testable.
4.  **Identity Management:** Role-based access control (RBAC) using JWT. Endpoints are protected; only authenticated users can modify data, while the public can view it.
5.  **Persistent Storage:** Uses a 4-table relational structure (Teams, Players, Matches, PlayerStats) with One-to-Many relationships.

## API Endpoints (Summary)
*   **Auth:** `POST /api/Auth/register`, `POST /api/Auth/login`
*   **Teams:** `GET`, `POST`, `PUT`, `DELETE` (`/api/Teams`)
*   **Players:** `GET`, `POST`, `PUT`, `DELETE` (`/api/Players`)
*   **Matches:** `GET`, `POST`, `PUT`, `DELETE` (`/api/Matches`)
*   **Player Stats:** `GET`, `POST`, `PUT`, `DELETE` (`/api/PlayerStats`)

## Extra Features (20% Mark)
To demonstrate that the API can be consumed by external services, a **fully functional frontend client** was built and included.
*   The frontend is served statically via `wwwroot/index.html`.
*   It uses JavaScript (Fetch API) to communicate with the backend.
*   Users can log in, view their dashboard, and manage Teams, Players, Matches, and Stats via a user-friendly interface.

## How to Run Locally
1.  Ensure **XAMPP** is running and MySQL is started.
2.  In `appsettings.json`, ensure the connection string points to your local database:
    `"Default": "Server=localhost;Port=3306;Database=gaa_team_db;User=root;Password=;"`
3.  Open the solution in Visual Studio.
4.  Run the application (F5).
5.  Navigate to `https://localhost:7200/scalar/v1` for the API documentation, or `https://localhost:7200/` for the frontend client.

## Live Cloud Deployment
*   The API is deployed live on MonsterASP.NET using SQLite as a production database.
*   **Live URL:** [http://adam-gaa-api.runasp.net](http://adam-gaa-api.runasp.net)
*   **Live API Documentation:** [http://adam-gaa-api.runasp.net/scalar/v1](http://adam-gaa-api.runasp.net/scalar/v1)

## Testing
*   **Unit Tests:** xUnit tests were written for the Repository layer using an in-memory database to ensure business logic is sound without needing a real database.
*   **API Testing:** A full Postman collection was created to test Authentication, Security (401 Unauthorized), and all CRUD routes locally and on the cloud.

## References & Third-Party Tutorials
The following resources were extremely helpful during development:
*   [Microsoft Docs: ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/)
*   [Microsoft Docs: Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
*   [Microsoft Docs: JWT Authentication in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
*   [Scalar Documentation](https://scalar.com/)
*   StackOverflow: Resolving EF Core circular reference errors (`ReferenceHandler.IgnoreCycles`).
*   StackOverflow: Fixing 'Cannot track entity' errors by using DTOs and `.AsNoTracking()`.
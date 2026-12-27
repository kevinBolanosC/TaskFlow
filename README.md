# TaskFlow

TaskFlow is a full-stack task and project management application built with ASP.NET Core and .NET 10.
The project provides a RESTful API for managing projects and tasks, along with a responsive web interface developed using HTML, CSS, and vanilla JavaScript.
TaskFlow was developed to strengthen backend development skills, focusing on REST API design, layered architecture, database management, authentication, security, and automated testing.

## Features

  ### Project Management
  
    -	Create, view, update, and delete projects.
    -	Associate tasks with projects.
    -	View task completion statistics and project progress.
    -	Prevent deletion of projects containing associated tasks.
    -	Paginated project listings.
    
  ### Task Management
  
    -	Create, view, update, and delete tasks.
    -	Mark tasks as completed or pending.
    -	Manage tasks associated with projects or independently.
    -	Paginated task listings.
    
  ### Authentication and Security
  
    -	User registration and authentication using ASP.NET Core Identity.
    -	Cookie-based authentication for the web interface.
    -	Protected pages and API endpoints.
    -	User-specific data access and authorization.
    -	Cross-Site Request Forgery (CSRF) protection.
    -	Secure cookie configuration and session expiration.
    
  ### User Interface
  
    -	Responsive layouts for desktop and mobile devices.
    -	Reusable JavaScript components.
    -	Interactive forms with client-side validation.
    -	Server-side validation and error handling.
    -	Confirmation dialogs for destructive operations.


## Architecture

  Controllers: Handle HTTP requests, responses, and authorization.
  
  Services: Implement application logic and business rules.
  
  Repositories: Encapsulate database access operations.
  
  DTOs: Define request and response models for API communication.
  
  Data: Contains the Entity Framework Core database context and configuration.
  
  Frontend: Provides the user interface and reusable JavaScript modules for API communication and interaction.



## Getting Started

  ### Prerequisites
  
  To run the application locally, you will need:
  
    - .NET 10 SDK
    - SQL Server or SQL Server Express LocalDB
    - Entity Framework Core CLI tools
    - Git
  
  The default configuration uses SQL Server LocalDB on Windows.
  
  ### 1. Clone the Repository
  
  ```bash
  git clone https://github.com/kevinBolanosC/TaskFlow.git
  cd TaskFlow
  ```
  
  ### 2. Restore Dependencies
  
  ```bash
  dotnet restore
  ```
  
  ### 3. Configure the Database
  
  The default connection string is defined in:
  
  `TaskFlow API/appsettings.json`
  
  The application uses SQL Server LocalDB by default.
  
  Update the connection string if your SQL Server configuration differs.
  
  For environments requiring credentials, use .NET User Secrets or environment variables instead of committing sensitive information.
  
  ### 4. Apply Database Migrations
  
  ```bash
  dotnet ef database update --project "TaskFlow API" --startup-project "TaskFlow API"
  ```
  
  ### 5. Run the Application
  
  ```bash
  dotnet run --project "TaskFlow API" --launch-profile https
  ```
  
  Open your browser and navigate to:
  
  https://localhost:7021
  
  ### 6. Run the Tests
  
  ```bash
  dotnet test
  ```


## Testing

  TaskFlow includes automated integration tests using xUnit and ASP.NET Core's WebApplicationFactory.
  Tests use SQLite as an isolated test database.
  
  The test suite covers:
  
    -	Project and task CRUD operations.
    -	Request validation and error responses.
    -	Authentication requirements.
    -	User-specific resource access.
    -	Business rules and conflict handling.
    -	CSRF protection.
    
  Run the tests from the repository root:  dotnet test


## Project Status

  TaskFlow is a personal portfolio project developed for learning and demonstrating backend development practices.
  The application currently supports project and task management, authentication, authorization, database persistence, automated integration tests, and a responsive web interface.

## Screenshots

  ### Project Management
  
  Create and manage projects, organize tasks, and track completion progress.
  
   <img width="1276" height="698" alt="projects" src="https://github.com/user-attachments/assets/5c3beea2-2a48-4520-ad9d-0eef579782fa" />

  ### Project Details
  
  Manage tasks within projects and track their completion status.

  <img width="1277" height="695" alt="project" src="https://github.com/user-attachments/assets/d0867b7e-0d4c-48d1-a678-2d4bdb90377b" />

  ### Task Management
  
  Create, update, complete, and delete independent tasks.

  <img width="1279" height="695" alt="tasks" src="https://github.com/user-attachments/assets/a14b9389-ae65-4919-b61d-a1f84b4610af" />

  ### Responsive Design

  TaskFlow provides a responsive interface for desktop and mobile devices.

  <p align="center">
    <img width="287" height="629" alt="mobile" src="https://github.com/user-attachments/assets/e17f2013-ed91-4574-8b36-baa17b784718" />
    <img width="289" height="631" alt="mobile-form" src="https://github.com/user-attachments/assets/4984f5b9-58da-4dbf-9c88-fde10c54b65c" />
  </p>

  
Author

Kevin Bolaños Castro

Software Engineer | C# & .NET Backend Development

GitHub: kevinBolanosC

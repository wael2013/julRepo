# Employee Management System (EMS)

A 3-tier C# Console Application for managing employees and departments, supporting both SQLite and JSON storage.

## Benefits of 3-Tier Architecture

The 3-tier architecture (Presentation, Business, Data) offers several key benefits:

1.  **Maintainability**: Since the application is divided into logical layers, changes in one layer have minimal impact on others. For example, updating the UI doesn't require changes to the database logic.
2.  **Scalability**: Each tier can be scaled or modified independently. You could replace the Console UI with a Web UI without touching the Business or Data layers.
3.  **Flexibility (Decoupling)**: As demonstrated in this project, we can easily switch between different data storage implementations (SQLite and JSON) because the Business layer depends on interfaces rather than concrete implementations.
4.  **Reusability**: Business logic is centralized in the Business tier and can be reused by different presentation layers (e.g., Mobile app, Web app, CLI).
5.  **Easier Testing**: Each layer can be tested independently. You can unit test business rules without needing a real database.

## How to Run

1.  Ensure you have the .NET SDK installed.
2.  Navigate to the root directory.
3.  Run the application using:
    ```bash
    dotnet run --project EMS.Presentation
    ```

## Features

-   **Full CRUD**: Create, Read, Update, and Delete for both Employees and Departments.
-   **Dual Storage**: Switch between SQLite (via EF Core) and a single JSON file at runtime.
-   **Validation**: Business tier ensures valid emails and positive salaries.
-   **Seed Data**: Option to prepopulate storage if empty.

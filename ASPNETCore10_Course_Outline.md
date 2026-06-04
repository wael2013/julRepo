# ASP.NET Core 10 Course Outline: Building an Employee Management System (EMS)

## Course Overview
- **Duration**: 7 Days
- **Daily Schedule**: 3 Hours Lecture, 3 Hours Lab
- **Target Audience**: Developers familiar with C# and Entity Framework Core 10.
- **Goal**: Develop a comprehensive Employee Management System (EMS) using both ASP.NET Core Web API and MVC.
- **Security**: JWT for Web API, ASP.NET Core Identity for MVC.
- **Deployment**: Docker.

---

## Day 1: Web API Fundamentals & Project Foundation
### Lecture (3 Hours)
- **Introduction to ASP.NET Core 10**: Evolution, Minimal APIs vs. Controller-based APIs, and the "Everything is Middleware" concept.
- **Dependency Injection (DI)**: Lifetimes (Transient, Scoped, Singleton) and Service Registration.
- **Project Structure**: Layered architecture (Data, Business, API).
- **EF Core 10 Integration**: Reviewing DBContext, Migrations, and Repository Pattern within an API context.

### Lab (3 Hours)
- Create the solution structure for the **Employee Management System**.
- Implement the `EMS.Data` layer with `Department` and `Employee` models.
- Build the first Web API Controller for `Departments` (GET, POST).
- Test endpoints using Swagger/OpenAPI.

---

## Day 2: Advanced Web API & Data Management
### Lecture (3 Hours)
- **DTOs (Data Transfer Objects)**: Why we use them and how to map them (Manual vs. AutoMapper).
- **Action Results**: `IActionResult`, `ActionResult<T>`, and proper Status Codes.
- **Validation**: FluentValidation or Data Annotations in API.
- **Global Error Handling**: Custom Middleware for exceptions and `ProblemDetails`.

### Lab (3 Hours)
- Implement `Employee` CRUD operations.
- Introduce DTOs to separate domain models from API contracts.
- Add search, filtering, and pagination to the Employee list endpoint.
- Implement a global exception handler.

---

## Day 3: Securing Web APIs with JWT
### Lecture (3 Hours)
- **Authentication vs. Authorization**: Definitions and workflows.
- **JWT (JSON Web Tokens)**: Structure (Header, Payload, Signature), pros/cons.
- **Implementing JWT**: Configuring `AddAuthentication` and `AddJwtBearer`.
- **Claims-Based Authorization**: Using Roles and Policies to protect endpoints.

### Lab (3 Hours)
- Create an `AccountController` for user registration and login.
- Implement Token generation logic.
- Secure existing Employee/Department endpoints using the `[Authorize]` attribute.
- Test secured endpoints using Postman/Swagger by passing Bearer tokens.

---

## Day 4: ASP.NET Core MVC Fundamentals
### Lecture (3 Hours)
- **MVC Pattern in 2025**: The role of MVC in modern development.
- **Razor Syntax**: Expressions, Loops, and Conditionals.
- **Controllers & Actions**: Routing, Passing data to Views (ViewData, ViewBag, ViewModel).
- **Layouts & Partial Views**: Building a consistent UI.

### Lab (3 Hours)
- Create the `EMS.Web` (MVC) project.
- Set up the main Layout with Bootstrap navigation.
- Implement the `Department` listing and details pages using Razor Views.
- Connect the MVC project to the existing `EMS.Data` layer.

---

## Day 5: MVC Forms, Validation, and Tag Helpers
### Lecture (3 Hours)
- **Tag Helpers**: `asp-for`, `asp-action`, `asp-validation-summary`, etc.
- **Form Handling**: GET vs. POST, Model Binding.
- **Validation**: Server-side vs. Client-side validation (jQuery Validation Unobtrusive).
- **Rich UI**: Using Partial Views for reusable components.

### Lab (3 Hours)
- Build the "Create" and "Edit" forms for Employees.
- Implement client-side and server-side validation for employee salaries and emails.
- Add a "Delete" confirmation flow using Modals or separate views.

---

## Day 6: MVC Security & Identity
### Lecture (3 Hours)
- **ASP.NET Core Identity**: User management, Password hashing, and Store providers.
- **Cookie Authentication**: How Identity differs from JWT.
- **Scaffolding Identity**: Customizing Login/Register pages.
- **Authorization in Views**: Hiding/Showing UI elements based on User Roles.

### Lab (3 Hours)
- Add ASP.NET Core Identity to the MVC project.
- Implement Login, Register, and Logout functionality.
- Restrict "Edit" and "Delete" actions to users with the "Admin" role.
- Seed the database with default Admin and User accounts.

---

## Day 7: Docker Deployment & Final Project
### Lecture (3 Hours)
- **Dockerizing .NET Apps**: Writing Dockerfiles for API and MVC.
- **Docker Compose**: Orchestrating multiple containers (App + SQL Server).
- **Best Practices**: Environment variables, Secret management, and Multi-stage builds.
- **Course Recap**: Architecture review and next steps.

### Lab (3 Hours)
- Create a `Dockerfile` for both the Web API and MVC projects.
- Write a `docker-compose.yml` to run the entire EMS stack.
- **Final Project Completion**: Ensure all features (Search, Security, CRUD) are polished and working across both platforms.
- Deploy the system to a local Docker environment.

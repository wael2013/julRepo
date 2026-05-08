# Project Architecture

The following diagram illustrates the 3-tier hierarchy of the Employee Management System:

```text
+---------------------------------------+
|          EMS.Presentation             |  (UI Tier)
|  - Console Menu                       |
|  - User Input/Output                  |
|  - Storage Switching Logic            |
+-------------------|-------------------+
                    |
                    v
+---------------------------------------+
|          EMS.Business                 |  (Business Logic Tier)
|  - EmployeeService                    |
|  - DepartmentService                  |
|  - Validation Logic                   |
+-------------------|-------------------+
                    |
                    v
+---------------------------------------+
|          EMS.Data                     |  (Data Access Tier)
|  - Models (Employee, Department)      |
|  - IRepository Interfaces             |
|  - Sqlite Implementation (EF Core)    |
|  - JSON Implementation                |
+---------------------------------------+

Dependency Flow:
EMS.Presentation -> EMS.Business -> EMS.Data
```

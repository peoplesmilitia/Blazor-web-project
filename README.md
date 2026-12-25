# StarTED Portal — Modular Blazor Web Application

A collaborative n-tier web application built with **C#**, **Blazor**, and **Entity Framework Core**. The solution separates data access, business logic, and presentation layers across a shared class library and a Blazor frontend, allowing independent service modules to be developed and integrated cleanly.

## Team & Collaboration
Built collaboratively by **Group 1 (Cluster 1)** (team of 4) on a shared Visual Studio solution (`Group_1Projectsolution.slnx`).

| Team Member | Module | Responsibility |
| :--- | :--- | :--- |
| **Aviral** *(Me)* | **Employee Services** | `EmployeeService` CRUD operations, query/search page, and interactive components |
| Esam | Position Services | Position lookup and management services |
| Ameer | Program Services | Program catalog and management services |
| Josef | School Services | School records and management services |

## My Contributions
- Implemented **`EmployeeService`** CRUD operations in the business logic layer (BLL) and wired them to the Blazor UI.
- Built the **`EmployeeQuery`** search page for filtering and inspecting employee records.
- Contributed interactive Blazor UI components and collaborated with the team to integrate all four service modules into the shared solution.

## Architecture
The solution follows a strict n-tier pattern where the Blazor application never accesses the `DbContext` directly—all database operations flow through the **BLL** and **DAL** layers (`UI → BLL → DAL → Database`):

```text
Group_1Projectsolution.slnx
├── Group_1ProjectSystem/     # Class Library
│   ├── Entities/             # Domain entity models
│   ├── DAL/                  # Data Access Layer (EF Core DbContext)
│   └── BLL/                  # Business Logic Layer (Services)
└── Group_1.BlazorApp/        # Blazor Web Application (UI & Pages)
```

## Setup
1. Clone the repository:
   ```bash
   git clone [https://github.com/peoplesmilitia/Blazor-web-project.git](https://github.com/peoplesmilitia/Blazor-web-project.git)
   ```
2. Open `Group_1Projectsolution.slnx` in **Visual Studio**.
3. Ensure the database connection string is configured for the **StarTED** database.
4. Set `Group_1.BlazorApp` as the startup project, build the solution, and press **Start**.

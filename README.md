- Project Description: 
"Project Description Test"

- Project Architecture: 
```text
GenesisDb/
├── Controllers/                        # Generated MVC Controllers
├── Data/                               # Database context
│   └── GenesisDbContext
├── Models/
│   └── Dto/                            # Data Transfer Objects
├── Repositories/                       # Data Access Layer
├── Services/                           # Business Logic
├── ViewModels/                         # View Models
├── Views/                              # Generated Razor Views
├── Filters/                            # Filters (including GlobalExceptionFilter)
├── Specification/                      # DTO ↔ Entity Mapping
├── Utils/                              # Utility Classes
├── wwwroot/                            # Static Files
│   ├── css/                            # Stylesheets
│   ├── js/                             # JavaScript scripts
│   ├── img/                            # Images
│   └── i18n/                           # Internationalization files
└── Program.cs                          # Application Entry Point
```

- Technical Prerequisites: 
  - IDE: Visual Studio 2022 or VS Code
  - .NET 8.0
  - Database : SQL Server 2022

- Run the Application: 
  - Option 1 - Terminal:
      dotnet run
  - Option 2 - Visual Studio:
      Press F5 or Ctrl+F5
  -Option 3 - VS Code:
      Terminal → Run Task → build
      Press F5

- Access the Application:
  Open your browser and navigate to: https://localhost:7273 or http://localhost:8080


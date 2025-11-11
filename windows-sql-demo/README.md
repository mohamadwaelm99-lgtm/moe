# Windows Application + SQL Server Integration Demo

This repository contains the deliverables for the assignment covering a desktop Windows application that performs CRUD operations against SQL Server and the accompanying presentation.

## Contents

- `WindowsApp-SQLServer-Integration.pptx` – slide deck describing the solution approach.
- `SampleWinFormsCrudApp/` – .NET WinForms project demonstrating Retrieve, Insert, Update, and Delete operations.
- `database/CreateDemoDirectory.sql` – SQL script that provisions the demo database, table, seed data, and login.

## Part 1 – Presentation Summary

The PowerPoint deck explains:

- Architectural building blocks for connecting Windows desktop applications to SQL Server.
- Database preparation steps, connection string options, and data access patterns.
- UI workflow for the sample CRUD experience.
- Security, deployment considerations, troubleshooting tips, and a suggested live demo script.

## Part 2 – Application Implementation

### Prerequisites

- Windows 10/11 device with Visual Studio 2022 (17.8 or later) or the latest .NET SDK.
- SQL Server Express (local), on-prem SQL Server, or Azure SQL Database instance.

### Database Setup

1. Open SQL Server Management Studio (SSMS) or Azure Data Studio.
2. Execute the script at `database/CreateDemoDirectory.sql` to create the `DemoDirectory` database, the `dbo.Customers` table, seed data, and the `appUser` login.
3. Update the generated password or permissions as required by your security policies.

### Configure Connection String

1. Locate `SampleWinFormsCrudApp/App.config`.
2. Replace `Data Source`, `Initial Catalog`, and authentication parameters with values for your SQL Server instance.
3. If you created a SQL login, switch to `User ID`/`Password`; for Active Directory or Windows Authentication, keep `Integrated Security=True`.

### Build and Run the WinForms App

1. Open the folder in Visual Studio (`File` → `Open` → `Project/Solution` and select `SampleWinFormsCrudApp.csproj`).
2. Restore NuGet packages if prompted (`System.Configuration.ConfigurationManager`).
3. Set the project as the startup project and press `F5`.
4. Use the **Load Customers** button to retrieve data, then try **Add**, **Update**, and **Delete** with the text boxes and data grid.

### Demo Flow Checklist

- **Load** existing customers and explain data binding.
- **Insert** a new customer, highlight the change in the grid and confirm in SSMS.
- **Update** the selected customer and show the `UPDATE` success message.
- **Delete** a record and demonstrate optimistic concurrency handling.
- Use the status bar messages to reinforce successful operations.

### Troubleshooting Tips

- If you receive login failures, confirm SQL Server is reachable (firewall, TCP/IP) and the credentials are correct.
- Timeouts usually indicate firewall rules or long-running queries—verify the database is online.
- Ensure the `Customers` table exists and the schema matches the repository queries.

## Next Steps

- Customize the form with additional fields or validation as required for your project scenario.
- Add logging (e.g., `Microsoft.Extensions.Logging`) and wrap repository calls with retry logic for production use.
- Package the application with ClickOnce or MSIX once the demo is approved.

Feel free to extend or adapt the solution for your own demo or coursework submission.

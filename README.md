# Last-Mile Delivery Tracking and Visualisation System

A web-based prototype developed as an Honours research project to improve delivery visibility in last-mile logistics. The system brings customer, merchant and courier workflows into one ASP.NET Core MVC application, with map-based tracking and delivery-status updates.

> **Project context:** Honours research project applying a Design Science Research approach through iterative design and development. This repository contains the software prototype; the full academic treatise is not included.

## Problem addressed

Smaller retailers and courier operations may have limited access to affordable tools that give customers visibility of deliveries. This prototype explores how a browser-based system can support delivery creation, courier coordination, location visibility and communication between delivery stakeholders.

## Main capabilities

- **Role-based workflows:** customer, merchant and courier-facing functionality.
- **Delivery management:** merchants can create and manage delivery records and assign couriers.
- **Location tracking:** courier location is captured through browser geolocation and displayed on a tracking map.
- **Map visualisation:** Leaflet, Leaflet Routing Machine and OpenStreetMap tiles are used for map presentation and route visualisation.
- **Delivery status and history:** delivery progress and status changes are recorded.
- **Notifications:** application notification workflows support delivery creation, courier assignment, status updates and delivery changes.
- **Delivery changes:** customer delivery details can be modified subject to a two-hour-before-ETA cutoff.

The tracking page refreshes courier location data at 30-second intervals while a delivery is on route.

## Technology stack

| Area | Technology |
|---|---|
| Application | ASP.NET Core MVC, C# |
| Framework | .NET 8 |
| Data access | Entity Framework Core 8 |
| Database | Microsoft SQL Server |
| Mapping | Leaflet, Leaflet Routing Machine, OpenStreetMap |
| Front end | Razor Views, HTML, CSS, JavaScript, Bootstrap, jQuery |

## Repository structure

```text
Controllers/       MVC controllers and application endpoints
Models/            Entity models and Entity Framework context
Services/          Notification service
Views/             Razor views for the application workflows
wwwroot/           CSS, JavaScript, images and static assets
database/          Schema-only SQL script (no sample customer records)
Program.cs         Application configuration and dependency registration
```

## Getting started

### Prerequisites

- .NET 8 SDK
- SQL Server Express or another SQL Server instance
- Visual Studio 2022 with the ASP.NET and web development workload, or the .NET CLI

### 1. Create the database

Create a database named `LMD_Tracker` in SQL Server. Open `database/schema.sql` in SQL Server Management Studio and execute it. This schema-only script does not include the sample customer, courier, merchant or delivery records from the original development database.

### 2. Configure the connection string

Do not commit local connection details. Configure the connection string on your machine using .NET user secrets or an environment variable. For example, from the project directory:

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=LMD_Tracker;Trusted_Connection=True;TrustServerCertificate=True;"
```

Use the SQL Server instance name configured on your computer.

### 3. Run the application

```bash
dotnet restore
dotnet run
```

Open the local URL printed in the terminal.

> **Important:** This repository does not publish test usernames or passwords. Create your own test records in a local development database. Browser geolocation requires user permission and is generally available on `localhost` or a secure HTTPS origin. Map tiles require an internet connection.

## Research and design approach

The project was developed as an applied information-systems prototype using a Design Science Research orientation and iterative development. The work connected a logistics visibility problem to a designed and implemented software artefact. The academic treatise should be consulted for the complete research methodology, evaluation evidence and limitations.

## Screenshots and demonstration

Screenshots and a short demonstration video can be added here after checking that they contain no real customer details, phone numbers, email addresses, addresses, tracking identifiers or live location data.

## Scope and limitations

This repository documents a prototype, not a production-ready logistics platform. Deployment configuration, credentials, and the original development database have intentionally been excluded. The project has not been independently security-audited as part of this repository preparation.

## Author

**Surprise Mhlongo**  
GitHub: [@SurpriseMhlongo](https://github.com/SurpriseMhlongo)

## Academic attribution

Developed as an Honours research project. Add the final treatise citation, institution, supervisor acknowledgement and any required copyright or intellectual-property statement here, after confirming the wording permitted by the university and project requirements.

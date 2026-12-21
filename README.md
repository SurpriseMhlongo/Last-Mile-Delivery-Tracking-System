# Last-Mile Delivery Tracking System

A web-based honours project prototype exploring how independent retailers and smaller delivery operators can improve delivery visibility through browser-based tracking and coordinated delivery workflows.

## Live demonstration

**[Visit the live application](https://lastmiletrackingsystem20260810080918-d3aeafhfgrbrc5a6.southafricanorth-01.azurewebsites.net/)**

The link opens the application's Azure-hosted homepage. The application is deployed separately from this source-code repository.

[Open a sample tracking page](https://lastmiletrackingsystem20260810080918-d3aeafhfgrbrc5a6.southafricanorth-01.azurewebsites.net/Tracking/Track?number=LMD-20261221-023) (availability depends on the live deployment and sample tracking data).

## Project overview

The system was developed as part of an Information Systems honours research project using a Design Science Research approach with three iterative development cycles. It brings together customer, merchant and courier workflows in one web application.

## Intended capabilities

- Customer, merchant and courier role-based workflows.
- Courier location updates and map-based delivery visualisation.
- Delivery status visibility and notifications.
- Delivery-slot selection and modification rules, including a two-hour cutoff before the estimated delivery time.
- Browser-based access to tracking information.

## Technology

- ASP.NET Core MVC and C#
- Entity Framework Core
- SQL Server
- Leaflet.js and OpenStreetMap
- HTML, CSS, JavaScript and Bootstrap
- Microsoft Azure App Service (live demonstration hosting)

## Research and design context

The project investigates practical last-mile delivery challenges and the use of location technologies to improve delivery visibility for smaller operators. The prototype was developed and evaluated as an academic artefact; it should not be treated as a production-ready logistics platform.

## Repository status

This repository is the public project home. The live application is hosted separately on Microsoft Azure. The source-code repository is being prepared for publication; until all application source files are committed, this repository may not yet contain everything required to reproduce the live deployment.

## Academic integrity and data protection

The public repository should contain only code and documentation that may be shared. Do not publish personal information, real customer or courier records, credentials, connection strings, deployment profiles, or restricted university material. Any demonstration data should be synthetic or anonymised.

## Running the application

Local setup instructions will be completed alongside the source files. A local SQL Server configuration and appropriate sample data will be required. The live Azure demonstration is separate from local setup. No production security audit or production-readiness claim is made.

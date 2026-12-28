# Job Application Tracker

A simple full-stack tracker for job applications.

## Features

- List, add, edit, and delete applications
- Filter applications by status
- Search applications by company
- Required-field, length, and date validation
- Swagger API documentation
- SQLite for local development
- Azure SQL support for deployment

## Stack

- Angular 19 standalone components, signals, reactive forms, `@if`, and `@for`
- .NET 8 Web API
- Entity Framework Core
- SQLite locally and Azure SQL in Azure
- Azure Static Web Apps and Azure App Service
- GitHub Actions

## Local setup

### API

Prerequisites:

- .NET 8 SDK

From the repository root:

```powershell
cd api
dotnet restore
dotnet run
```

The API uses `http://localhost:5290` from the default launch profile and SQLite database `job-applications.db`.

Swagger is available at `http://localhost:5290/swagger`.

### Angular

Prerequisites:

- Node.js 20 or later
- npm

From the repository root:

```powershell
cd web
npm install
npm start
```

Open `http://localhost:4200`.

The Angular development configuration calls `http://localhost:5290/api/job-applications`.

## Tests

Run API tests:

```powershell
dotnet test api.tests/JobApplicationTracker.Api.Tests.csproj
```

Run Angular tests:

```powershell
cd web
npm test -- --watch=false --browsers=ChromeHeadless
```

Set `CHROME_BIN` to an installed Chromium or Edge executable if required.

## Deployment configuration

Azure deployment is prepared but not provisioned. No Azure subscription was available during setup.

Do not commit passwords or connection strings. Configure them as GitHub and Azure secrets/environment variables:

| Setting | Storage |
|---|---|
| Azure SQL connection string | App Service `ConnectionStrings__DefaultConnection` |
| Static Web App token | GitHub secret `AZURE_STATIC_WEB_APPS_API_TOKEN` |
| App Service publish profile | GitHub secret `AZURE_WEBAPP_PUBLISH_PROFILE` |
| App Service name | GitHub secret `AZURE_WEBAPP_NAME` |
| Front-end origin | App Service `FrontendOrigins__0` |

The API accepts SQL Server or SQLite connection strings. Set `FrontendOrigins__0` to the exact deployed Static Web App origin.

Update [environment.production.ts](web/src/environments/environment.production.ts) with the deployed App Service base URL before deployment.

GitHub Actions workflows are in [.github/workflows](.github/workflows).

## Screenshots

Screenshots should be placed in `docs/screenshots`:

- `dashboard.png`
- `add-edit-form.png`
- `validation.png`

![Job application dashboard](docs/screenshots/dashboard.png)

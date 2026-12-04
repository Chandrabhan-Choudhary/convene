# Convene — Event Management & Waitlist Platform

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React-Vite-61DAFB?logo=react&logoColor=black)
![Azure](https://img.shields.io/badge/Deployed%20on-Microsoft%20Azure-0078D4?logo=microsoftazure&logoColor=white)
![TiDB Cloud](https://img.shields.io/badge/Database-TiDB%20Cloud%20(MySQL)-4479A1?logo=mysql&logoColor=white)
![CI/CD](https://img.shields.io/badge/CI%2FCD-GitHub%20Actions-2088FF?logo=githubactions&logoColor=white)

Convene is a full-stack Event Management System built with **ASP.NET Core 9 Web API (Clean Architecture)**, **Entity Framework Core**, and **React (Vite)**. It replaces manual spreadsheet and email-based event coordination with role-based access control, automated seat capacity enforcement, and real-time FIFO waitlist promotion.

---

## Live Deployment

| Component | Platform | Live URL |
| :--- | :--- | :--- |
| **Frontend SPA** | Azure Static Web Apps (`convene-web`) | https://calm-sand-0b67a6500.8.azurestaticapps.net |
| **Backend API** | Azure App Service (`convene-api-cb`) | https://convene-api-cb-gtfkaxapf2cqh0ff.indiasouthcentral-01.azurewebsites.net |
| **Health Endpoint** | Azure App Service | https://convene-api-cb-gtfkaxapf2cqh0ff.indiasouthcentral-01.azurewebsites.net/health |

> **Note:** The backend runs on the Azure App Service Free (F1) tier. The first request after ~20 minutes of inactivity may take 10–15 seconds to cold-start before responding normally.

---

## System Architecture

```mermaid
flowchart LR
    U[User Browser] -->|HTTPS| SWA[Azure Static Web Apps<br/>React + Vite SPA]
    SWA -->|REST API + JWT<br/>CORS Enabled| API[Azure App Service<br/>ASP.NET Core 9 Web API]
    API -->|EF Core / Pomelo| DB[(TiDB Cloud<br/>MySQL Database)]
    GH[GitHub Repository] -->|Push / PR| GHA[GitHub Actions<br/>Build, Test & Deploy]
    GHA -->|Deploy API| API
    GHA -->|Deploy SPA| SWA
```

### Clean Architecture Solution Structure

```text
convene/
├── .github/workflows/          # CI/CD pipelines (PR build/test + Azure deployment)
├── src/
│   ├── Convene.Domain/         # Core entities (User, Event, Booking, Notification) & enums
│   ├── Convene.Application/    # DTOs & service interfaces (IAuthService, IEventService, IBookingService)
│   ├── Convene.Infrastructure/ # EF Core AppDbContext, MySQL config, JWT service, migrations & seeders
│   └── Convene.API/            # Controllers, JWT auth, RBAC policies, CORS, /health & ExceptionMiddleware
├── tests/
│   └── Convene.UnitTests/      # xUnit tests (EF Core InMemory) for capacity & FIFO waitlist logic
└── client/                     # React (Vite) SPA with Axios JWT interceptor & role-based UI
```

---

## Role-Based Access Control (RBAC)

| Capability | Participant | EventOrganiser | SuperAdmin |
| :--- | :---: | :---: | :---: |
| Register & Login (JWT) | Yes | Yes | Yes |
| Browse & Search Published Events | Yes | Yes | Yes |
| Book Seat / Join Automatic Waitlist | Yes | Yes | Yes |
| Cancel Booking & View Booking History | Yes | Yes | Yes |
| Create, Edit, Publish & Delete Events | No | Yes | Yes |
| Manage Event Capacity & Bookings | No | Yes | Yes |
| View Platform Admin Dashboard & Metrics | No | No | Yes |
| Manage Users & Roles | No | No | Yes |

---

## Key Features & Engineering Decisions

- **Clean Architecture:** Strict dependency flow (`API` → `Application` → `Domain`, with `Infrastructure` implementing `Application` interfaces) keeps business rules isolated and testable.
- **Automated FIFO Waitlist Engine:** When an event reaches capacity, new bookings are automatically queued with a `Waitlisted` status. When a confirmed participant cancels, the earliest waitlisted participant is automatically promoted to `Confirmed` and receives an in-app notification.
- **Security & Error Handling:** Stateless JWT authentication with role-based `[Authorize]` policies, Axios request interceptors on the frontend, and centralized `ExceptionMiddleware` for consistent error responses.
- **Database Choice (TiDB Cloud / MySQL):** Uses TiDB Cloud (MySQL-compatible) via Pomelo EF Core for reliable, free-tier cloud persistence with automatic schema migrations and default admin seeding on startup.
- **Monitoring & Configuration:** Exposes a `/health` endpoint for uptime checks. All connection strings and JWT keys are injected via Azure App Settings—no secrets are committed to source control.

---

## CI/CD Pipeline (GitHub Actions)

1. **Continuous Integration (PRs & Pushes):** Restores NuGet packages, builds the .NET solution in `Release` mode, and runs `dotnet test` (failing the workflow if any unit test fails).
2. **Backend Continuous Deployment (`main`):** Builds, publishes, and deploys `Convene.API` to Azure App Service (`convene-api-cb`).
3. **Frontend Continuous Deployment (`main`):** Builds the React app (`client/` → `dist`) with production API routing (`client/.env.production`) and deploys to Azure Static Web Apps (`convene-web`).

---

## Local Development Setup

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- MySQL 8+ (or a TiDB Cloud connection string)

### 1. Backend API
1. Update the MySQL connection string in `src/Convene.API/appsettings.json`.
2. Apply EF Core migrations and start the API:
   ```bash
   dotnet ef database update --project src/Convene.Infrastructure --startup-project src/Convene.API
   dotnet run --project src/Convene.API
   ```

### 2. Frontend SPA
1. Create `client/.env` matching the HTTP port printed by `dotnet run`:
   ```env
   VITE_API_URL=http://localhost:5169/api
   ```
2. Install dependencies and start the Vite dev server:
   ```bash
   cd client
   npm install
   npm run dev
   ```

### 3. Run Unit Tests
```bash
dotnet test
```

---

## Default Admin Credentials

- **Email:** `admin@convene.com`
- **Password:** `Admin@123`

---

## Azure Deployment Secrets

Configure these repository secrets in GitHub (**Settings → Secrets and variables → Actions**):
- `AZURE_WEBAPP_NAME`
- `AZURE_WEBAPP_PUBLISH_PROFILE`
- `AZURE_STATIC_WEB_APPS_API_TOKEN`
- `VITE_API_URL`

Configure these **Environment Variables / App Settings** in Azure App Service (`convene-api-cb`):
- `ConnectionStrings__DefaultConnection` — TiDB Cloud MySQL connection string
- **CORS Allowed Origins:** `https://calm-sand-0b67a6500.8.azurestaticapps.net`
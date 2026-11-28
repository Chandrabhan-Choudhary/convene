# Convene — Event Management & Waitlist Platform

A full-stack event management platform built with **ASP.NET Core 9**, **Entity Framework Core (MySQL)**, and **React (Vite)** following **Clean Architecture**.

## Architecture

- **`src/Convene.Domain`** — Core entities (`User`, `Event`, `Booking`, `Notification`) and enums.
- **`src/Convene.Application`** — DTOs and service interfaces (`IAuthService`, `IEventService`, `IBookingService`).
- **`src/Convene.Infrastructure`** — EF Core `AppDbContext`, MySQL configuration, JWT token generation, and service implementations.
- **`src/Convene.API`** — RESTful controllers, JWT authentication, role-based authorization, CORS, and global `ExceptionMiddleware`.
- **`tests/Convene.UnitTests`** — xUnit tests using EF Core InMemory for booking capacity and FIFO waitlist promotion.
- **`client/`** — React (Vite) SPA with Axios JWT interceptor and role-based views.

## Key Features

- **JWT Authentication & RBAC:** Supports `Participant`, `EventOrganiser`, and `SuperAdmin` roles with seeded admin credentials.
- **Event Management:** Full CRUD for organisers and admins, plus search filtering for participants.
- **Booking & Automated Waitlist Engine:** Enforces event seat capacity, places overflow bookings on a waitlist, and automatically promotes the earliest waitlisted participant upon cancellation with an in-app notification.
- **Admin Dashboard:** Real-time platform metrics (total events, published events, confirmed bookings, and waitlisted bookings).
- **CI/CD:** Automated GitHub Actions build/test pipeline on PRs and Azure deployment workflow on `main`.

## Local Setup

### Prerequisites

- .NET 9 SDK
- Node.js 20+
- MySQL 8+

### 1. Backend API

1. Update the MySQL connection string in `src/Convene.API/appsettings.json`.
2. Apply EF Core migrations and run the API:

```bash
dotnet ef database update --project src/Convene.Infrastructure --startup-project src/Convene.API
dotnet run --project src/Convene.API
```

### 2. Frontend SPA

1. Create `client/.env`:

```env
VITE_API_URL=http://localhost:5000/api
```

*(Match the HTTP port printed by `dotnet run`.)*

2. Install dependencies and start Vite:

```bash
cd client
npm install
npm run dev
```

### 3. Run Unit Tests

```bash
dotnet test
```

## Default Admin Credentials

- **Email:** `admin@convene.com`
- **Password:** `Admin@123`

## Azure Deployment Secrets

Configure these repository secrets in GitHub (**Settings → Secrets and variables → Actions**) to enable automated deployment on `main`:

- `AZURE_WEBAPP_NAME`
- `AZURE_WEBAPP_PUBLISH_PROFILE`
- `AZURE_STATIC_WEB_APPS_API_TOKEN`
- `VITE_API_URL`
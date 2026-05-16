# Dog Grooming Queue

Appointment queue system for a dog grooming business. Customers register, book grooming sessions, and see a shared dashboard of all appointments with automatic loyalty discounts.

## Tech Stack

**Backend:** ASP.NET Core 10, C#, Clean Architecture, Entity Framework Core, SQL Server  
**Frontend:** React 19, TypeScript, Vite, TanStack Query, React Router  
**Auth:** JWT + bcrypt  
**Docs:** Swagger/OpenAPI at `/swagger` (dev only)

## Project Structure

```
src/
  DogGroomingQueue.Api/            → Controllers, middleware, Program.cs
  DogGroomingQueue.Application/    → Services, DTOs, validation, exceptions
  DogGroomingQueue.Domain/         → Entities and interfaces (zero dependencies)
  DogGroomingQueue.Infrastructure/ → EF Core, repositories, SQL scripts
tests/
  DogGroomingQueue.Tests/          → Unit tests (xUnit + Moq)
frontend/                          → React SPA
scripts/                           → DB setup & seed scripts
```

## Setup

**Prerequisites:** .NET 10 SDK, Node.js 20+, SQL Server (any edition)

```powershell
# 1. Create the database
.\scripts\setup-db.ps1

# 2. Start the backend
cd src/DogGroomingQueue.Api
dotnet run --launch-profile https

# 3. Start the frontend (separate terminal)
cd frontend
npm install
npm run dev
```

Frontend runs on `http://localhost:5173`, API on `http://localhost:5029`.

### Demo Data (optional)

With the backend running:

```powershell
.\scripts\seed-demo-data.ps1
```

Creates 4 users with appointments. Dana has 4+ past appointments so her loyalty discount kicks in.

| User | Password | Notes |
|------|----------|-------|
| dana | Dana1234 | 10% loyalty discount |
| yoav | Yoav1234 | — |
| noa | Noa12345 | — |
| ofek | Ofek1234 | — |

## Tests

```bash
dotnet test        # 15 unit tests — discount logic, ownership, same-day deletion
npm run build      # frontend type-check + build (from /frontend)
```

## Design Decisions

**SQL VIEW for pricing** — `vw_AppointmentDetails` calculates the loyalty discount inline. Every consumer (list, detail popup) gets consistent pricing without duplicating logic in the app layer.

**Stored procedure for deletion** — `sp_DeleteAppointment` enforces ownership, same-day, and past-date rules at the DB level. Even if the app has a bug, the database won't allow invalid deletes.

**Clean Architecture** — Domain layer has zero external references. Business logic in Application is testable with mocked repositories. Controllers are thin (no logic, just delegation).

**TanStack Query** — Handles caching, background refetch on window focus, and automatic cache invalidation after mutations. No manual state management needed.

## Business Rules

- Users can only edit/delete their own appointments
- Can't delete appointments scheduled for today or in the past
- More than 3 past appointments → 10% loyalty discount on all future bookings
- Discount calculated on-read (SQL VIEW), no background jobs

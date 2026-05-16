# Dog Grooming Queue

Appointment management system for a dog grooming business.  
Customers can sign up, book grooming sessions, and view a shared queue with automatic loyalty pricing.

## Stack

- **Backend** — ASP.NET Core 10, C#, Entity Framework Core, SQL Server  
- **Frontend** — React 19, TypeScript, Vite  
- **Auth** — JWT tokens + bcrypt hashing  

## How to run

You'll need: .NET 10 SDK, Node.js 20+, SQL Server (any edition).

**1. Database**

```powershell
.\scripts\setup-db.ps1
```

> If you're using a named instance like `.\SQLEXPRESS`, pass it: `.\scripts\setup-db.ps1 -Server ".\SQLEXPRESS"`

**2. Backend** (new terminal)

```
cd src\DogGroomingQueue.Api
dotnet run --launch-profile https
```

API runs on `http://localhost:5029`. Swagger at `https://localhost:7226/swagger`.

**3. Frontend** (new terminal)

```
cd frontend
npm install
npm run dev
```

Opens on `http://localhost:5173`.

**4. Seed test data** (optional, backend must be running)

```powershell
.\scripts\seed-demo-data.ps1
```

Creates a few users with appointments. Log in as `dana` / `Dana1234` to see the loyalty discount in action.

## Tests

```
dotnet test
```

15 unit tests covering discount logic, ownership rules, and deletion constraints.

## Architecture

The backend follows clean architecture with 4 layers:

- **Domain** — entities and interfaces, no external dependencies  
- **Application** — business logic, validation, DTOs  
- **Infrastructure** — EF Core, repositories, SQL scripts  
- **Api** — controllers (thin), middleware, DI wiring  

Key SQL objects:
- `vw_AppointmentDetails` — a VIEW that joins tables and calculates loyalty discounts on-read  
- `sp_DeleteAppointment` — a stored procedure that enforces deletion rules at the DB level  

## Notes

- Discount kicks in after 3+ past appointments (10% off all future bookings)
- Users can only edit/delete their own appointments
- Same-day and past appointments can't be deleted
- The frontend uses TanStack Query for caching and auto-refetch

# WFC – Football Match Booking

A match-booking website for a football community. Admins create matches; players book slots,
pay through Razorpay, and join a waiting list when a match is full. Built as an ASP.NET Core
Web API with a React (Vite + TypeScript) frontend.

## Tech stack

| Layer     | Technology                                             |
|-----------|--------------------------------------------------------|
| Backend   | ASP.NET Core 8 Web API, Entity Framework Core, SQL Server |
| Frontend  | React 18, Vite, TypeScript, Tailwind CSS, shadcn/ui    |
| Auth      | JWT (admin only)                                       |
| Payments  | Razorpay                                               |
| Notifications | Email (MailKit), WhatsApp (Twilio)                 |

## Project structure

```
WFC.API/        ASP.NET Core backend (controllers, services, repositories, EF Core)
WFC.Frontend/   React + Vite frontend
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/) (npm)
- SQL Server (e.g. SQL Server Express) running locally

## Setup

### 1. Backend configuration

The real `WFC.API/appsettings.json` is **not** committed (it holds secrets). Copy the example and
fill in your own values:

```powershell
cd WFC.API
copy appsettings.example.json appsettings.json
```

Then edit `appsettings.json`:

- `ConnectionStrings:DefaultConnection` – your SQL Server instance.
- `JwtSettings:Secret` – a random string of at least 32 characters.
- `AdminSeed:Password` – the first admin password. The admin account is created on first run
  **only if** the `AdminUsers` table is empty.
- `Razorpay`, `EmailSettings`, `WhatsAppSettings` – your keys (test keys are fine for local dev).

The database and its tables are created automatically on first run (EF Core migrations run at startup).

### 2. Run the backend

```powershell
cd WFC.API
dotnet run
```

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger

### 3. Frontend configuration

```powershell
cd WFC.Frontend
copy .env.example .env
```

The default `VITE_API_BASE_URL=http://localhost:5000/api` matches the backend above.

### 4. Run the frontend

```powershell
cd WFC.Frontend
npm install
npm run dev
```

- App: http://localhost:8080

## Admin login

Use the credentials from `AdminSeed` in `appsettings.json`. **Change the password after first login**
via the change-password screen — don't ship the default.

## Deployment

See [DEPLOYMENT.md](DEPLOYMENT.md) for hosting the API, database, and frontend, and for the
production configuration checklist.

## Notes

- Passwords are hashed with BCrypt. Older SHA-256 hashes are still accepted and upgraded to BCrypt
  automatically on the next successful login.
- CORS allowed origins come from `Cors:AllowedOrigins` in `appsettings.json`.
- `appsettings.json` and `.env` are gitignored. Never commit real secrets.

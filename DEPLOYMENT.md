# Deployment Guide

This guide covers deploying the WFC app: the **backend** (ASP.NET Core API + SQL Server)
and the **frontend** (React/Vite static site). Any host works; the examples use common free-tier
options. The golden rule throughout: **secrets go in the host's configuration, never in Git.**

## Overview

```
[ Browser ] → [ Frontend static site ] → [ Backend API ] → [ SQL Server database ]
   Vercel/Netlify            Render/Azure           Azure SQL / managed SQL
```

You deploy three things: a database, the API, and the frontend. Do them in that order, because
each one needs the URL/connection details of the previous.

---

## 1. Database

The app uses SQL Server. In production you need a managed instance, for example:

- **Azure SQL Database** (has a free tier), or
- A SQL Server container on your host, or
- Any provider that gives you a SQL Server connection string.

You don't need to create tables manually — the API runs EF Core migrations automatically on
startup (`context.Database.Migrate()` in `Program.cs`).

Keep the connection string for the next step. It looks like:

```
Server=tcp:your-server.database.windows.net,1433;Database=WFCDB;User ID=...;Password=...;Encrypt=True;
```

---

## 2. Backend API

### Option A — Render (simple)

1. Push your repo to GitHub (done).
2. On Render: **New → Web Service**, connect the repo.
3. Environment: **Docker** or **.NET**. Root directory: `WFC.API`.
4. Build command: `dotnet publish -c Release -o out`
   Start command: `dotnet out/WFC.API.dll`
5. Set the configuration as **environment variables** (see below).

### Option B — Azure App Service

1. Create an App Service (Linux, .NET 8).
2. Deploy via the Azure CLI, GitHub Actions, or VS "Publish".
3. Set configuration under **Configuration → Application settings**.

### Required configuration (set as environment variables / app settings)

Never commit these. Set each as a key on the host. In .NET, nested config uses `__` (double
underscore) as the separator:

| Setting | Env var name | Notes |
|---|---|---|
| DB connection | `ConnectionStrings__DefaultConnection` | from step 1 |
| JWT secret | `JwtSettings__Secret` | random, 32+ chars |
| Admin seed user | `AdminSeed__Username` | first admin |
| Admin seed password | `AdminSeed__Password` | **strong**; change after first login |
| Razorpay key id | `Razorpay__KeyId` | live or test |
| Razorpay secret | `Razorpay__KeySecret` | |
| Razorpay webhook secret | `Razorpay__WebhookSecret` | from Razorpay dashboard |
| Allowed origins | `Cors__AllowedOrigins__0` | your deployed frontend URL (see §4) |
| Email / WhatsApp | `EmailSettings__*`, `WhatsAppSettings__*` | if you use them |

Set `ASPNETCORE_ENVIRONMENT=Production` so developer error pages and detailed error messages
stay off.

---

## 3. Frontend

### Vercel or Netlify

1. **New project**, connect the repo, set the root/base directory to `WFC.Frontend`.
2. Build command: `npm run build`   Output directory: `dist`
3. Add an environment variable:

   ```
   VITE_API_BASE_URL = https://your-api-url/api
   ```

   (Vite bakes env vars in at **build time**, so set it before the build and redeploy if it changes.)

---

## 4. Wire them together (CORS)

The API only accepts browser requests from origins listed in `Cors:AllowedOrigins`. After the
frontend is deployed, add its URL to the backend config and restart the API:

```
Cors__AllowedOrigins__0 = https://your-frontend-url
```

Without this, the browser blocks the frontend's API calls with a CORS error.

---

## 5. Razorpay webhook (optional but recommended)

In the Razorpay dashboard, add a webhook pointing to:

```
https://your-api-url/api/Payment/webhook
```

Set a webhook secret there and put the same value in `Razorpay__WebhookSecret`. The API verifies
every webhook's signature and rejects anything that doesn't match.

---

## Production checklist

- [ ] `ASPNETCORE_ENVIRONMENT=Production`
- [ ] Strong, unique `JwtSettings__Secret` (not the dev value)
- [ ] Admin password changed from the seeded default
- [ ] All secrets set as host env vars, none committed to Git
- [ ] `Cors__AllowedOrigins__0` set to the real frontend URL
- [ ] Frontend `VITE_API_BASE_URL` points to the real API
- [ ] Razorpay in **live** mode with live keys (only when going real)
- [ ] HTTPS enabled on both (most hosts do this automatically)

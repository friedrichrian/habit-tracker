# HabitTracker

A modern, Clean Architecture-based Daily Habit Tracker built with **ASP.NET Core Web API**, **Entity Framework Core (PostgreSQL)**, and **Blazor WebAssembly**.

## Tech Stack
- **Frontend**: Blazor WebAssembly (.NET 8)
- **Backend**: ASP.NET Core Web API (.NET 8)
- **Database**: PostgreSQL (via EF Core)
- **Auth**: JWT Bearer Authentication
- **Architecture**: Clean Architecture & CQRS (via MediatR)

---

## Local Development Setup

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Docker & Docker Compose](https://www.docker.com/) (for local PostgreSQL)

### 1. Start Local Database
Run the following command to start the local PostgreSQL database using Docker Compose:
```bash
docker-compose up -d
```
This starts the database at `localhost:5432` with user `postgres` and password `password`.

### 2. Apply Database Migrations
The API is configured to apply migrations automatically on startup.
However, if you want to run them manually:
```bash

dotnet tool install --global dotnet-ef --version "8.0.*"
dotnet ef database update --startup-project ../HabitTracker.API
```

### 3. Run the Backend API
```bash
cd HabitTracker.API
dotnet run
```
The API will run on `http://localhost:8080`.

### 4. Run the Frontend (Blazor WASM)
```bash
cd HabitTracker.Web
dotnet run
```
The frontend will run on `http://localhost:5000`. Open this URL in your browser.

---

## Deployment Guide

### Railway (Backend API + Database)
1. Fork or push this repository to GitHub.
2. In Railway, create a new project and select **Provision PostgreSQL**.
3. Create a new service from your GitHub repository.
4. Go to the API service settings -> **Variables** and add the variables defined in `.env.sample`.
    - `ConnectionStrings__DefaultConnection`: Use the `DATABASE_URL` Railway provides (format it to standard PostgreSQL connection string if necessary, but EF Core Npgsql accepts standard URL format).
    - `Jwt__Key`: Generate a secure random string.
5. Railway will automatically detect the `Dockerfile` in the root directory and build the multi-stage image.
6. Under Settings, set the Custom Domain or use the Railway generated domain.

### Vercel (Blazor Frontend)
1. In Vercel, create a new project and point it to the repository.
2. Set the **Framework Preset** to `Other`.
3. Set the **Build Command** to:
   ```bash
   dotnet publish HabitTracker.Web/HabitTracker.Web.csproj -c Release -o output
   ```
4. Set the **Output Directory** to `output/wwwroot`.
5. Under Environment Variables, add the API URL (see `.env.vercel.sample`):
   - `ApiBaseUrl`: Your Railway generated domain (e.g., `https://my-api.up.railway.app`)
6. Ensure the `vercel.json` exists in the repository root for correct SPA routing.
7. Deploy!

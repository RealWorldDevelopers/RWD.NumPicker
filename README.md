# RWD.NumPicker

A containerized lottery number picker and positional statistics web application built with a **.NET 10 Minimal API** backend and a **React + TypeScript** SPA frontend.

## Features

- **Common Games (Multi-State):** Mega Millions, Powerball, Millionaire for Life
- **State Sections:**
  - **Ohio (`OH`):** Ohio Pick 3, Ohio Pick 4, Ohio Pick 5
- **Auto-Pick Strategies:** Zone, Ascending, Descending, and Best Ball suggestions computed from positional frequency and overdue scoring
- **User Guide:** Built-in `/guide` page explaining scoring, strategies, and game rules

## Project Structure

- `RWD.NumPicker.slnx` — .NET 10 solution
- `src/Backend/RWD.NumPicker.Api/` — .NET 10 Minimal API & static SPA host
- `src/Backend/RWD.NumPicker.Core/` — Domain models, draw schedule, stats, and pick generation services
- `src/Backend/RWD.NumPicker.Infrastructure/` — Socrata (SODA), Ohio RSS, and Florida data providers
- `src/Frontend/` — React + Vite + TypeScript SPA
- `test/Backend/RWD.NumPicker.Tests/` — xUnit test suite
- `Dockerfile`, `docker-compose.yml` — Multi-stage self-hosted container build

## Local Development

### Prerequisites
- .NET 10 SDK (or newer)
- Node.js 24+ and npm

### Build & Test
```bash
dotnet build RWD.NumPicker.slnx
dotnet test RWD.NumPicker.slnx
cd src/Frontend && npm ci && npm run typecheck && npm run build
```

### Run Locally
In two terminals:
```bash
# Terminal 1: .NET 10 Minimal API (http://localhost:5000)
dotnet run --project src/Backend/RWD.NumPicker.Api/RWD.NumPicker.Api.csproj

# Terminal 2: Vite Dev Server (http://localhost:5173, proxies /api to :5000)
cd src/Frontend && npm run dev
```

### Docker (Self-Hosted)
```bash
cp .env.example .env
docker compose up --build -d
```
The application will be served at `http://localhost:8083`.

### Docker with HTTPS / TLS
```bash
make tls-cert
make docker-up-tls
```
The application will be served over HTTPS at `https://localhost:8084` (and HTTP at `http://localhost:8083`).

# PROJECT_CONTEXT.md — Long-Term Project Context

## 1. Project Overview
- **Project Name:** RWD.NumPicker
- **Purpose:** A self-hosted web application that retrieves lottery drawing results, computes positional ball frequency and overdue statistics, and generates suggested number picks across Common (multi-state) and State-specific sections.
- **Primary Goals:** Clean separation between .NET 10 Minimal API backend and TypeScript SPA frontend, unit-tested domain logic, and containerized self-hosted deployment.

## 2. Technical Stack & Dependencies
- **Core Languages & Frameworks:**
  - Backend: C# / .NET 10 Minimal API (`net10.0`), `xUnit` tests
  - Frontend: TypeScript, React 19, React Router 7, Vite 6
- **Database & Storage:** No local database; external data is fetched via HTTPS and cached in-memory (`IMemoryCache`, 15-minute default TTL).
- **Key Libraries / Infrastructure:**
  - `System.ServiceModel.Syndication` (`11.0.1`) for Ohio Lottery FeedBurner RSS feeds
  - Built-in `HttpClient` + `System.Text.Json` for Socrata Open Data (SODA) JSON endpoints
  - Multi-stage `Dockerfile` (`node:24-alpine` + `mcr.microsoft.com/dotnet/aspnet:10.0`) and `docker-compose.yml`
- **Static Analysis & Security Tooling:** CodeQL (`.github/workflows/codeql.yml`) configured for `csharp` and `javascript-typescript`.

## 3. Architecture & Core Patterns
- **Architecture Pattern:** Clean layered backend (`Core`, `Infrastructure`, `Api`) + TypeScript SPA (`src/Frontend`) served from `wwwroot` in production.
- **Directory Layout:**
  - `RWD.NumPicker.slnx`
  - `src/Backend/RWD.NumPicker.Core/`: Domain models, interfaces, `DrawScheduleService`, `StatsService`, `PickGeneratorService`
  - `src/Backend/RWD.NumPicker.Infrastructure/`: `DefaultGameCatalog`, `SodaGameProvider`, `OhioRssGameProvider`, `FloridaGameProvider`, `GameAnalysisService`, `NumPickerOptions`
  - `src/Backend/RWD.NumPicker.Api/`: .NET 10 Minimal API endpoints, security headers middleware, and static SPA fallback
  - `src/Frontend/`: React + Vite + TypeScript SPA (`Common`, `Ohio`, `Florida`, and `User Guide` pages)
  - `test/Backend/RWD.NumPicker.Tests/`: `xUnit` unit tests
- **Canonical Design Decisions:**
  - Azure Key Vault was removed in favor of standard `IConfiguration` / environment variables (`NumPicker__Soda__AppToken` via `.env`).
  - Florida Lottery (`Florida Lotto`, `Pick 3`, `Pick 4`, `Pick 5`) uses `FloridaGameProvider` with configurable `NumPicker:FeedOverrides` and deterministic sample fallback when no live feed URL is configured; `Cash4Life` uses NY Open Data SODA (`kwxv-fwze`).

## 4. Domain & Data Concepts
- **Core Domain Entities:** `GameDefinition`, `Drawing`, `DrawnBall`, `BallStat`, `PickSuggestion`, `GameAnalysisResponse`.
- **Business Rules:**
  - Games are categorized as `Common` (Mega Millions, Powerball, Lucky for Life) or `State` (`OH`: Pick 3; `FL`: Florida Lotto, Cash4Life, Pick 3, Pick 4, Pick 5).
  - Daily games (`Pick 3/4/5`) allow `0–9` with repeats; lotto-style games use `1–Max` with unique main balls and optional special ball.
  - Auto-pick strategies: `Zone`, `Ascending`, `Descending`, and `Best Ball`.

## 5. Constraints & Non-Goals
- **Hard Constraints:**
  - No plaintext secrets in `docker-compose.yml` or `appsettings.json`.
  - No direct commits to `master`.
- **Explicit Non-Goals:**
  - No user authentication or persistent database layer.
- **Assumptions To Verify:**
  - Whether `docker compose up --build` succeeds in the target Docker runtime environment.

## 6. Architecture & Milestone Log
- `2026-12-21`: Initialized project AI operating surface (`AGENTS.md`, `.agents/memory/PROJECT_CONTEXT.md`) and scaffolded `.github/workflows/codeql.yml` for C#.
- `2026-12-21`: Completed full refactor from ASP.NET Core 3.0 MVC (`NumPicker/`) to `RWD.NumPicker` (.NET 10 Minimal API + React TypeScript SPA under `src/Backend`, `src/Frontend`, `test/Backend`), added Florida games and User Guide, and configured single-container Docker deployment.

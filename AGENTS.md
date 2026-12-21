# AGENTS.md — RWD.NumPicker

## 1. Project Overview
`RWD.NumPicker` is a containerized lottery number picker and positional statistics application built with a **.NET 10 Minimal API** backend and a **React + TypeScript** SPA frontend.

## 2. Repository Structure & Entry Points
- **Solution:** `RWD.NumPicker.slnx`
- **Backend (`src/Backend/`):**
  - `src/Backend/RWD.NumPicker.Api/Program.cs` — .NET 10 Minimal API entry point, endpoints (`/api/health`, `/api/games`, `/api/games/{group}/{slug}/analysis`), security headers, and static SPA fallback
  - `src/Backend/RWD.NumPicker.Core/` — Domain models, `DrawScheduleService`, `StatsService`, `PickGeneratorService`, and interfaces
  - `src/Backend/RWD.NumPicker.Infrastructure/` — `DefaultGameCatalog`, `SodaGameProvider`, `OhioRssGameProvider`, `FloridaGameProvider`, `GameAnalysisService`, `NumPickerOptions`
- **Frontend (`src/Frontend/`):** React + Vite + TypeScript SPA (`src/App.tsx`, `src/pages/`, `src/api/`, `src/types/`)
- **Tests (`test/Backend/RWD.NumPicker.Tests/`):** xUnit test suite
- **Containerization:** `Dockerfile`, `docker-compose.yml`, `.env.example`, `Makefile`
- **CI / SAST:** `.github/workflows/codeql.yml` (CodeQL analysis for `csharp` and `javascript-typescript`)

## 3. Build, Run & Verification Commands
- **Backend Build & Test:** `dotnet build RWD.NumPicker.slnx && dotnet test RWD.NumPicker.slnx`
- **Frontend Typecheck & Build:** `cd src/Frontend && npm ci && npm run typecheck && npm run build`
- **Run API locally:** `dotnet run --project src/Backend/RWD.NumPicker.Api/RWD.NumPicker.Api.csproj`
- **Run Frontend dev server:** `cd src/Frontend && npm run dev`
- **Default branch:** `master` (never commit directly to `master`; use topic branches per git standards).

## 4. Mandatory Standards
All AI agents working in this repository must follow the shared `.agents/standards/` supplied by `rwd-ai-stack`:
- `.agents/standards/memory-policy.md`
- `.agents/standards/documentation-standards.md`
- `.agents/standards/code-documentation-standards.md`
- `.agents/standards/coding-standards.md`
- `.agents/standards/workflow-standards.md`
- `.agents/standards/git-and-pr-standards.md`

## 5. Project Memory
- **Long-Term Context:** Read `.agents/memory/PROJECT_CONTEXT.md` before planning or making changes. Update it only for durable architectural decisions, tech stack changes, domain rules, or milestones.
- **Session Handoff:** Read `.agents/memory/AI_HANDOFF.md` if present when resuming active multi-session work, and update it via `/handoff` or at session end when active tasks remain.
- **Safety:** Never store secrets, tokens, API keys, credentials, or machine-specific private paths in `AGENTS.md` or `.agents/memory/`.

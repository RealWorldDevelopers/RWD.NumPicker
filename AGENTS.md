# AGENTS.md — RWD.NumPicker

## 1. Project Overview
`NumPicker` is an ASP.NET Core 3.0 MVC and Razor Pages web application that fetches recent lottery drawing results and generates number picks and ball statistics.

## 2. Repository Structure & Entry Points
- **Solution:** `NumPicker.sln`
- **Web Application Project:** `NumPicker/NumPicker.csproj` (`netcoreapp3.0`)
- **Entry Points & Startup:** `NumPicker/Program.cs`, `NumPicker/Startup.cs`
- **Configuration:** `NumPicker/AppSettings.cs`, `NumPicker/appsettings.json`, `NumPicker/appsettings.Development.json`, `NumPicker/Properties/launchSettings.json`
- **Controllers:** `NumPicker/Controllers/HomeController.cs`
- **Models & ViewModels:** `NumPicker/Models/` (`Drawing.cs`, `DrawingViewModel.cs`, `BallsStats.cs`, `MegaMillionsResults.cs`, `PowerballResults.cs`, `LuckyForLifeResults.cs`, `Pick3Results.cs`, `ErrorViewModel.cs`)
- **Views & Static Assets:** `NumPicker/Views/` (`Home/`, `Shared/`), `NumPicker/wwwroot/`
- **Tests:** None currently present in the repository.
- **CI / SAST:** `.github/workflows/codeql.yml` (CodeQL analysis for C#)

## 3. Build, Run & Verification Commands
- **Build:** `dotnet build NumPicker.sln`
- **Run locally:** `dotnet run --project NumPicker/NumPicker.csproj`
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

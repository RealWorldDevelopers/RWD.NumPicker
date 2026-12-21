# PROJECT_CONTEXT.md — Long-Term Project Context

## 1. Project Overview
- **Project Name:** RWD.NumPicker (`NumPicker`)
- **Purpose:** An ASP.NET Core MVC web application that retrieves historical lottery drawing data and computes ball statistics and auto-pick number combinations.
- **Primary Goals:** Maintainability, secure HTTP header/CSP configuration, and clean separation of MVC models, controllers, and Razor views.

## 2. Technical Stack & Dependencies
- **Core Languages & Frameworks:** C#, ASP.NET Core 3.0 (`netcoreapp3.0`), MVC + Razor Pages (`NumPicker/NumPicker.csproj`)
- **Database & Storage:** No local database; external data is queried at runtime from Socrata Open Data (`CSM.SodaDotNet` `0.10.1`, `CSM.SodaDotNet.Utilities` `0.10.1`) and XML syndication feeds (`System.ServiceModel.Syndication` `4.6.0`).
- **Key Libraries / Infrastructure:**
  - `Microsoft.AspNetCore.AzureKeyVault.HostingStartup` (`2.0.4`), `Microsoft.Azure.KeyVault.Core` (`3.0.4`), `Microsoft.Azure.Services.AppAuthentication` (`1.3.1`) for Azure Key Vault configuration loading in `NumPicker/Program.cs`
  - `Newtonsoft.Json` (`13.0.1`)
  - `RWD.Toolboox.Ui.Middleware.SecurityHeaders` (`1.0.0`) and `RWD.Toolbox.Ui.Middleware.CspHeader` (`1.0.0`) in `NumPicker/Startup.cs`
  - Frontend libraries under `NumPicker/wwwroot/lib/` (Bootstrap, jQuery, jQuery Validation, jQuery Validation Unobtrusive)
  - Web Deploy publish profile under `NumPicker/Properties/PublishProfiles/`
- **Static Analysis & Security Tooling:** CodeQL (`.github/workflows/codeql.yml`) configured for `csharp` on `master`.

## 3. Architecture & Core Patterns
- **Architecture Pattern:** ASP.NET Core MVC (`Controllers/` -> `Models/` -> `Views/`).
- **Directory Layout:**
  - `NumPicker.sln`: Visual Studio solution file
  - `NumPicker/Program.cs`: Host builder with Azure Key Vault configuration provider
  - `NumPicker/Startup.cs`: DI setup (`AppSettings` bound from `ApplicationSettings`), security headers, CSP middleware, HTTPS redirection, static files, and default controller routing
  - `NumPicker/Controllers/HomeController.cs`: Route handlers and data aggregation/statistics logic
  - `NumPicker/Models/`: Strongly typed lottery result, drawing, ball stats, and view models
  - `NumPicker/Views/`: Razor views (`Home/`, `Shared/`)
  - `NumPicker/wwwroot/`: Static CSS, JS, images, and client-side libraries
- **Canonical Design Decisions:**
  - Application settings are strongly typed in `NumPicker/AppSettings.cs` and bound from the `ApplicationSettings` section in `NumPicker/appsettings.json`.
  - Security headers and Content-Security-Policy (CSP) are enforced in middleware in `NumPicker/Startup.cs`.
  - Sensitive configuration (such as `SODA:AppToken`) is not stored in `NumPicker/appsettings.json`; configuration is wired to Azure Key Vault in `NumPicker/Program.cs` and `NumPicker/Properties/launchSettings.json`.

## 4. Domain & Data Concepts
- **Core Domain Entities:**
  - `Drawing` / `DrawnBall` (`NumPicker/Models/Drawing.cs`)
  - `BallsStats` (`NumPicker/Models/BallsStats.cs`)
  - `DrawingViewModel` (`NumPicker/Models/DrawingViewModel.cs`)
  - Game-specific result models: `MegaMillionsResults`, `PowerballResults`, `LuckyForLifeResults`, `Pick3Results`
- **Business Rules:**
  - `MegaMillions` and `Powerball` query NY Open Data (`https://data.ny.gov`) via `SodaClient` for the past 1 year of drawings.
  - `LuckyForLife` and `Pick3` are configured with FeedBurner XML feed URLs in `NumPicker/appsettings.json`.
  - Ball limits and counts per game are driven by `ApplicationSettings` (`MaxBallValue`, game-specific bonus ball max, `BallCount`).

## 5. Constraints & Non-Goals
- **Hard Constraints:**
  - Targets `netcoreapp3.0` (`AspNetCoreHostingModel`: `OutOfProcess`).
  - No automated test project currently exists in `NumPicker.sln`.
- **Explicit Non-Goals:**
  - No local persistence/database layer; relies on live external feeds/APIs.
- **Assumptions To Verify:**
  - Whether `dotnet build NumPicker.sln` and CodeQL autobuild succeed cleanly on modern .NET SDKs without targeting-pack or `netcoreapp3.0` SDK installation.
  - Whether local development can run without live Azure Key Vault authentication when `SODA:AppToken` is needed.
  - Full implementation details of `LuckyForLife`, `Pick3`, and helper methods in `NumPicker/Controllers/HomeController.cs` beyond line 100.

## 6. Architecture & Milestone Log
- `2026-12-21`: Initialized project AI operating surface (`AGENTS.md`, `.agents/memory/PROJECT_CONTEXT.md`) and scaffolded `.github/workflows/codeql.yml` for C#.

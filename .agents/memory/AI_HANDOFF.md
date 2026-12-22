# AI_HANDOFF.md — Active Session Handoff

## Current Objective
Review and merge the pending PR for game catalog updates, scoring refinements, UI fixes, and self-hosted HTTPS/TLS Docker support, then continue with any additional enhancements in the next session.

## Current Status
`make docker-down` completed. All 12 backend unit tests and the frontend TypeScript/Vite build pass. Pending changes are ready to be branched, committed, pushed, and opened as a PR against `main`.

## Active Tasks
| Task | Status | Notes |
| :--- | :--- | :--- |
| Review Mega Millions & Powerball | Complete | Updated Mega Ball max (`24`); verified live SODA feeds |
| Replace Lucky for Life with Millionaire for Life | Complete | Switched to NY Open Data SODA `a4w9-a3tp` (`mill_ball`) |
| Add Ohio Pick 4 & Pick 5 + fix Evening RSS parsing | Complete | Fixed `<br />` stripping in `OhioRssGameProvider` |
| Remove retired/sample-only Florida games | Complete | Removed Cash4Life & Florida games (no free multi-draw API) |
| Refine scoring & fix UI table sort | Complete | Blended drum freq, smooth recency (`0.5` days / `0.15` hrs), `Higher = Better` sort |
| Add self-hosted HTTPS/TLS Docker setup | Complete | Added `docker-compose.tls.yml`, `tls-cert`, `docker-up-tls`; verified on `https://localhost:8084` |
| Branch, commit, push, and open PR | In Progress | Awaiting user confirmation to create branch and PR |

## Recent Progress
- Fixed `GameAnalysisPage.tsx` to sort seen balls descending (`Higher = Better`) and display 1-decimal scores.
- Updated `StatsService.cs` and `PickGeneratorService.cs` to use `!game.IsDailyDraw` for sorted-lotto bounds/strategies, blend 70/30 positional/overall frequency for lotto main balls, use smooth recency (`0.5` days / `0.15` hours capped at `90`), and break ties deterministically.
- Replaced retired Lucky for Life with **Millionaire for Life** (`a4w9-a3tp`, `mill_ball`), added **Ohio Pick 4** and **Ohio Pick 5**, fixed Evening RSS parsing in `OhioRssGameProvider.cs`, and updated the topbar to dynamic state dropdowns (`Ohio ▾`).
- Removed Florida games (`Florida Lotto`, `Cash4Life`, `Pick 3/4/5`) since no free unauthenticated multi-draw feed exists without local persistence.
- Added `docker-compose.tls.yml` (`8083:8080` HTTP, `8084:8081` HTTPS) and `make tls-cert` / `make docker-up-tls`, verified over `https://localhost:8084`, and stopped containers via `make docker-down`.

## Immediate Next Action
Confirm the branch/commit/PR plan to push and open the PR on GitHub, then merge on GitHub and start the next session on `main`.

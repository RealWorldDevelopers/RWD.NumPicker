# Contributing to RWD.NumPicker

Thank you for your interest in contributing to **RWD.NumPicker**!

## Ways to Contribute

- **Report a bug:** Open an issue on GitHub with clear reproduction steps and environment details.
- **Suggest an enhancement:** Open an issue describing the use case and proposed behavior.
- **Submit a pull request:** Fork the repository, create a branch, and open a PR for review.

All communication with maintainers happens through GitHub Issues, Pull Requests, and Security Advisories.

---

## Local Development Setup

Prerequisites:
- **.NET 10 SDK**
- **Node.js 24+** and **npm**
- **Docker Desktop** (or OrbStack / Colima) for container testing

```bash
# Start backend API in development mode (http://localhost:5000)
make dev-api

# Start Vite React frontend dev server (http://localhost:5173)
make dev-web
```

Before opening a pull request, verify all formatting, builds, and tests pass locally:

```bash
# Verify formatting, build, and unit tests for backend
dotnet format RWD.NumPicker.slnx --verify-no-changes
dotnet build RWD.NumPicker.slnx
make test

# Typecheck and build frontend
make frontend-build
```

---

## Project Conventions

1. **Clean Architecture Separation:** Keep domain models, schedule/stats/pick services, and interfaces in `src/Backend/RWD.NumPicker.Core`, feed providers and catalog in `src/Backend/RWD.NumPicker.Infrastructure`, Minimal API endpoints in `src/Backend/RWD.NumPicker.Api`, and React UI in `src/Frontend`.
2. **Documentation & Comments:** Public C# members require XML doc comments (`/// <summary>`). Write short, plain-language comments explaining *why* rather than restating code.
3. **Testing:** Add or update xUnit tests in `test/Backend/RWD.NumPicker.Tests` for backend changes.
4. **Documentation Sync:** Update `README.md` or the in-app User Guide when user-facing behavior or workflows change.

---

## Branch & Commit Guidelines

- **Never commit directly to `main`.** Always create a dedicated branch (e.g., `feat/<topic>`, `fix/<topic>`, `docs/<topic>`).
- Use [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`, `chore:`, `refactor:`, `test:`).
- Complete the checklist in [the pull request template](.github/pull_request_template.md) when opening your PR.

---

## Code of Conduct

Please review and follow our [Code of Conduct](CODE_OF_CONDUCT.md) in all project spaces.

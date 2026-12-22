# Security Policy

## Supported Versions

Security fixes are applied to the latest state on the `main` branch and included in the next release.

| Version | Supported          |
| ------- | ------------------ |
| `main`  | :white_check_mark: |
| `1.x`   | :white_check_mark: |

---

## Reporting a Vulnerability

**Please do not report security vulnerabilities through public GitHub issues.**

Instead, please report them privately using **GitHub Security Advisories** (the **Security** tab -> **Report a vulnerability** on this repository).

When submitting a report, please include:
- A clear description of the issue and potential impact
- Steps to reproduce or a minimal proof of concept
- Any suggested fix or mitigation if known

You can expect an initial response through the GitHub advisory thread.

---

## Security Scope

**RWD.NumPicker** is a self-hosted lottery number picker and positional statistics application running an ASP.NET Core (.NET 10) Minimal API + React SPA. Relevant security boundaries include:
- Outbound HTTPS feed parsing (SODA JSON endpoints and Ohio Lottery RSS feeds)
- API input validation, serialization, and security response headers (`CSP`, `X-Frame-Options`, `X-Content-Type-Options`)
- Optional `SODA_APP_TOKEN` (`NumPicker__Soda__AppToken`) secret handling via environment configuration
- Optional container TLS termination (`docker-compose.tls.yml`) and container image configuration

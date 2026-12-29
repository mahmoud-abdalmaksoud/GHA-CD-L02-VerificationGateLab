# GHA-CD-L02-VerificationGateLab

**Lesson 02:** Post-Deployment Verification — Health Probes (`/health/live`, `/health/ready`), Bounded Polling, Warm-Up Period, Metrics Baseline & Playwright E2E with `$GITHUB_STEP_SUMMARY`.

## Project Overview
This is an independent Starter Project for **Lesson 02** of the Dual-VPS Continuous Delivery Master Learning Plan (*GitHub Actions in Action* Ch. 9 §9.1.5 & §9.3.4 + *Continuous Delivery* Ch. 10 pp. 271–272).

### What Already Works (Baseline)
- `.NET 10` ASP.NET Core Web API (`src/TicketFlow.Api`) with `/api/events`, `/api/events/{id}`, `/api/reservations`, `/api/version`, and request latency tracking middleware.
- Lightweight `Angular` SPA (`src/ticketflow-web`) with runtime `/assets/config.json` injection (Build-Once compliant).
- Passing xUnit unit tests (`tests/TicketFlow.UnitTests`).
- Playwright E2E smoke test project (`tests/TicketFlow.E2E`) with automatic failure screenshot & trace capture.
- Working `ci-baseline.yml` (builds immutable GHCR images by `@sha256` digest and publishes a GitHub Release with assets).
- Working `deploy-staging` job in `cd-verify-staging.yml` that deploys to your Staging VPS via hardened SSH.

### What You Will Engineer (TODOs)
1. **Milestone 1:** Differentiated `/health/live`, `/health/ready` (checking startup delay & simulated dependency failure), and `/metrics` endpoints in `TicketFlow.Api`.
2. **Milestone 2:** Hardened `deploy/scripts/wait-for-ready.sh` (fixing the infinite `while true` anti-pattern in GHA Listing 9.9) and `deploy/scripts/check-metrics-baseline.sh` (Warm-Up + Memory/p95 Latency gate).
3. **Milestone 3:** The `verify-staging` job in `.github/workflows/cd-verify-staging.yml` running Polling → Warm-Up & Metrics → Playwright E2E → `if: always()` `$GITHUB_STEP_SUMMARY` + `if: failure()` Playwright artifact upload.

See `LAB-GUIDE.md` and `PREREQUISITES.md` to establish your baseline.

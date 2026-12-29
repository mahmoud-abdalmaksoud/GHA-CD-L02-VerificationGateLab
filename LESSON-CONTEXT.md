# LESSON-CONTEXT — Lesson 02

- **Lesson ID:** L02
- **Title:** Post-Deployment Verification: Health Probes, Smoke Tests, Metrics & Playwright E2E
- **Authoritative Sources:**
  - *GitHub Actions in Action* (2024): §9.1.5 (pp. 173–174, Listing 9.4), §9.3.4 (pp. 182–183, Listing 9.9)
  - *Continuous Delivery* (2010): Ch. 10 Tips & Tricks — Warm-Up Period & Fail Fast Smoke Tests (pp. 271–272)
- **Prerequisite Status:** Lesson 01 concepts (Release-driven CD, GHCR Digests, Build-Once Angular, SSH Staging Deploy) are **Assumed** (no L01 handoff verified).
- **Completion Criteria:**
  1. Differentiated `/health/live`, `/health/ready`, and `/metrics` endpoints working and verified.
  2. Bounded polling (`wait-for-ready.sh`) and Warm-Up + Metrics gate (`check-metrics-baseline.sh`) passing on Staging VPS.
  3. Playwright E2E running in `verify-staging` with `if: always()` `$GITHUB_STEP_SUMMARY` and `if: failure()` artifact capture.
  4. Experiments `EXP-L02-01` & `EXP-L02-02` and Controlled Failures `FAIL-L02-01..03` executed with evidence.
  5. Final Assessment >= 85% with zero critical security mistakes.

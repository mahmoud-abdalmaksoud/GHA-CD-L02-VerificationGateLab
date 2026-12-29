#!/usr/bin/env bash
# ==============================================================================
# Milestone 2 (TODO): Bounded Readiness Health Polling Script
# Replaces the unsafe infinite `while true` loop in GitHub Actions in Action
# Listing 9.9 (pp. 182-183) with a production-safe bounded retry loop.
#
# Usage:
#   ./wait-for-ready.sh <APP_BASE_URL> [MAX_ATTEMPTS] [SLEEP_SECONDS]
#
# Requirements to implement:
# 1. Validate that APP_BASE_URL is provided; default MAX_ATTEMPTS=30, SLEEP_SECONDS=2.
# 2. Target endpoint: "${APP_BASE_URL%/}/health/ready"
# 3. Loop from attempt 1..MAX_ATTEMPTS:
#    - Call curl with `--silent --show-error --max-time 5 --write-out "\n%{http_code}"`
#    - Extract HTTP status code and JSON `.status` via `jq`
#    - Succeed (exit 0) ONLY when HTTP status == 200 AND `.status == "Healthy"`
#    - Otherwise print attempt number, HTTP status, and body, then sleep
# 4. If MAX_ATTEMPTS is exhausted, print a clear diagnostic error and `exit 1`.
# ==============================================================================
set -euo pipefail

echo "TODO (Milestone 2): Implement bounded readiness polling in wait-for-ready.sh" >&2
exit 1

#!/usr/bin/env bash
# ==============================================================================
# Milestone 2 (TODO): Warm-Up Period & Metrics Baseline Gate
# Implements CD Ch.10 "Give Your Deployment a Warm-Up Period" (p. 271)
# and GHA Ch.9 §9.3.4 "Using metrics endpoints" (p. 183).
#
# Usage:
#   ./check-metrics-baseline.sh <APP_BASE_URL> [MAX_P95_MS] [MAX_MEMORY_MB]
#
# Requirements to implement:
# 1. Default MAX_P95_MS=500, MAX_MEMORY_MB=300.
# 2. Send 5 warm-up GET requests to "${APP_BASE_URL%/}/api/events" (printing each request time via curl `-w "%{time_total}"`).
# 3. Query "${APP_BASE_URL%/}/metrics" using `curl -fsS --max-time 5`.
# 4. Extract `p95LatencyMs`, `workingSetMb`, `errorRatePercent`, `totalRequests` with `jq`.
# 5. Print a clean metrics table (and append to $GITHUB_STEP_SUMMARY if set).
# 6. Fail (`exit 1`) if `p95LatencyMs > MAX_P95_MS` OR `workingSetMb > MAX_MEMORY_MB` OR `errorRatePercent > 0`.
# ==============================================================================
set -euo pipefail

echo "TODO (Milestone 2): Implement warm-up & metrics baseline checks in check-metrics-baseline.sh" >&2
exit 1

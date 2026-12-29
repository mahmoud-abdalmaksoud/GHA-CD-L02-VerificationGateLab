#!/usr/bin/env bash
# ==============================================================================
# Warm-Up Period & Metrics Baseline Gate (Lesson 02 Milestone 2)
# Implements CD Ch.10 "Give Your Deployment a Warm-Up Period" (p. 271)
# and GHA Ch.9 §9.3.4 "Using metrics endpoints" (p. 183).
#
# Usage:
#   ./check-metrics-baseline.sh <APP_BASE_URL> [MAX_P95_MS] [MAX_MEMORY_MB]
# ==============================================================================
set -euo pipefail

if [ $# -lt 1 ] || [ -z "${1}" ]; then
  echo "Usage: $0 <APP_BASE_URL> [MAX_P95_MS] [MAX_MEMORY_MB]" >&2
  exit 1
fi

APP_BASE_URL="${1%/}"
MAX_P95_MS="${2:-500}"
MAX_MEMORY_MB="${3:-300}"
WARMUP_URL="${APP_BASE_URL}/api/events"
METRICS_URL="${APP_BASE_URL}/metrics"

echo "Running 5 warm-up requests against ${WARMUP_URL}..."
WARMUP_SUMMARY=""
for i in 1 2 3 4 5; do
  TIME_TOTAL="$(curl -fsS --max-time 5 -o /dev/null -w '%{time_total}' "$WARMUP_URL")"
  LINE="  Warm-up #${i}: ${TIME_TOTAL}s"
  echo "$LINE"
  WARMUP_SUMMARY="${WARMUP_SUMMARY}- Warm-up #${i}: \`${TIME_TOTAL}s\`"$'\n'
done

echo "Fetching metrics baseline from ${METRICS_URL}..."
METRICS_JSON="$(curl -fsS --max-time 5 "$METRICS_URL")"

P95_MS="$(printf '%s' "$METRICS_JSON" | jq -r '.p95LatencyMs')"
WORKING_SET_MB="$(printf '%s' "$METRICS_JSON" | jq -r '.workingSetMb')"
ERROR_RATE="$(printf '%s' "$METRICS_JSON" | jq -r '.errorRatePercent')"
TOTAL_REQUESTS="$(printf '%s' "$METRICS_JSON" | jq -r '.totalRequests')"

FAILED=0
FAIL_REASONS=""

P95_OK="$(awk -v v="$P95_MS" -v max="$MAX_P95_MS" 'BEGIN { print (v > max) ? 0 : 1 }')"
MEM_OK="$(awk -v v="$WORKING_SET_MB" -v max="$MAX_MEMORY_MB" 'BEGIN { print (v > max) ? 0 : 1 }')"
ERR_OK="$(awk -v v="$ERROR_RATE" 'BEGIN { print (v > 0) ? 0 : 1 }')"

P95_STATUS="PASS"
MEM_STATUS="PASS"
ERR_STATUS="PASS"

if [ "$P95_OK" -eq 0 ]; then
  P95_STATUS="FAIL"
  FAILED=1
  FAIL_REASONS="${FAIL_REASONS}p95LatencyMs (${P95_MS} ms) > MAX_P95_MS (${MAX_P95_MS} ms); "
fi

if [ "$MEM_OK" -eq 0 ]; then
  MEM_STATUS="FAIL"
  FAILED=1
  FAIL_REASONS="${FAIL_REASONS}workingSetMb (${WORKING_SET_MB} MB) > MAX_MEMORY_MB (${MAX_MEMORY_MB} MB); "
fi

if [ "$ERR_OK" -eq 0 ]; then
  ERR_STATUS="FAIL"
  FAILED=1
  FAIL_REASONS="${FAIL_REASONS}errorRatePercent (${ERROR_RATE}%) > 0%; "
fi

REPORT="$(cat <<EOF
### Warm-Up & Metrics Baseline Gate
${WARMUP_SUMMARY}
| Metric | Actual | Threshold | Status |
|---|---|---|---|
| \`p95LatencyMs\` | \`${P95_MS} ms\` | \`<= ${MAX_P95_MS} ms\` | ${P95_STATUS} |
| \`workingSetMb\` | \`${WORKING_SET_MB} MB\` | \`<= ${MAX_MEMORY_MB} MB\` | ${MEM_STATUS} |
| \`errorRatePercent\` | \`${ERROR_RATE}%\` | \`== 0%\` | ${ERR_STATUS} |
| \`totalRequests\` | \`${TOTAL_REQUESTS}\` | \`informational\` | INFO |
EOF
)"

echo ""
echo "$REPORT"
echo ""

if [ -n "${GITHUB_STEP_SUMMARY:-}" ]; then
  printf '%s\n\n' "$REPORT" >> "$GITHUB_STEP_SUMMARY"
fi

if [ "$FAILED" -ne 0 ]; then
  echo "ERROR: Metrics baseline gate FAILED: ${FAIL_REASONS}" >&2
  exit 1
fi

echo "Metrics baseline gate PASSED."
exit 0

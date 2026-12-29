#!/usr/bin/env bash
# ==============================================================================
# Bounded Readiness Health Polling Script (Lesson 02 Milestone 2)
# Replaces the unsafe infinite `while true` loop in GitHub Actions in Action
# Listing 9.9 (pp. 182-183) with a production-safe bounded retry loop.
#
# Usage:
#   ./wait-for-ready.sh <APP_BASE_URL> [MAX_ATTEMPTS] [SLEEP_SECONDS]
# ==============================================================================
set -euo pipefail

if [ $# -lt 1 ] || [ -z "${1}" ]; then
  echo "Usage: $0 <APP_BASE_URL> [MAX_ATTEMPTS] [SLEEP_SECONDS]" >&2
  exit 1
fi

APP_BASE_URL="${1%/}"
MAX_ATTEMPTS="${2:-30}"
SLEEP_SECONDS="${3:-2}"
URL="${APP_BASE_URL}/health/ready"

LAST_HTTP_CODE="000"
LAST_BODY=""

echo "Polling readiness endpoint: ${URL} (max_attempts=${MAX_ATTEMPTS}, sleep=${SLEEP_SECONDS}s)"

for ((attempt = 1; attempt <= MAX_ATTEMPTS; attempt++)); do
  RESPONSE="$(curl --silent --show-error --max-time 5 --write-out $'\n%{http_code}' "$URL" 2>&1 || true)"
  LAST_HTTP_CODE="$(printf '%s' "$RESPONSE" | tail -n1)"
  LAST_BODY="$(printf '%s' "$RESPONSE" | sed '$d')"

  HEALTH_STATUS=""
  if command -v jq >/dev/null 2>&1; then
    HEALTH_STATUS="$(printf '%s' "$LAST_BODY" | jq -r '.status // empty' 2>/dev/null || true)"
  fi

  if [ "$LAST_HTTP_CODE" = "200" ] && [ "$HEALTH_STATUS" = "Healthy" ]; then
    echo "Attempt ${attempt}/${MAX_ATTEMPTS}: READY (HTTP ${LAST_HTTP_CODE}, status=${HEALTH_STATUS})"
    echo "Body: ${LAST_BODY}"
    exit 0
  fi

  echo "Attempt ${attempt}/${MAX_ATTEMPTS}: NOT READY (HTTP ${LAST_HTTP_CODE}, status=${HEALTH_STATUS:-unknown}) - body: ${LAST_BODY}"

  if [ "$attempt" -lt "$MAX_ATTEMPTS" ]; then
    sleep "$SLEEP_SECONDS"
  fi
done

echo "ERROR: Readiness gate timed out after ${MAX_ATTEMPTS} attempts against ${URL}." >&2
echo "Last HTTP code: ${LAST_HTTP_CODE}" >&2
echo "Last response body: ${LAST_BODY}" >&2
exit 1

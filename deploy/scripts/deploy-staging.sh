#!/usr/bin/env bash
set -euo pipefail

DEPLOY_DIR="/opt/ticketflow-l02/current"
LOG_FILE="/opt/ticketflow-l02/logs/deployments.log"
MANIFEST="${DEPLOY_DIR}/release-manifest.json"

if [ ! -f "$MANIFEST" ]; then
  echo "ERROR: release-manifest.json not found at $MANIFEST" >&2
  exit 1
fi

export RELEASE_TAG="$(jq -r '.releaseTag' "$MANIFEST")"
export GIT_SHA="$(jq -r '.gitSha' "$MANIFEST")"
export API_IMAGE="$(jq -r '.apiImage' "$MANIFEST")"
export WEB_IMAGE="$(jq -r '.webImage' "$MANIFEST")"

echo "Deploying TicketFlow ${RELEASE_TAG} (${GIT_SHA})..."
echo "  API: ${API_IMAGE}"
echo "  WEB: ${WEB_IMAGE}"

docker compose -p ticketflow-l02 -f "${DEPLOY_DIR}/docker-compose.deploy.yml" pull
docker compose -p ticketflow-l02 -f "${DEPLOY_DIR}/docker-compose.deploy.yml" up -d --remove-orphans

TIMESTAMP="$(date -u +"%Y-%m-%dT%H:%M:%SZ")"
echo "${TIMESTAMP} | env=staging | tag=${RELEASE_TAG} | sha=${GIT_SHA} | by=${DEPLOYED_BY:-unknown} | api=${API_IMAGE}" >> "$LOG_FILE"
echo "Deployment command finished (exit 0). NOTE: Application readiness has NOT been verified yet!"

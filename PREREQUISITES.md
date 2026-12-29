# PREREQUISITES — Lesson 02

## Local Workstation
- Windows 10/11 + PowerShell
- `.NET 10 SDK` (`dotnet --version` -> `10.0.x`)
- `Git` & `GitHub CLI (gh)`
- `Docker Desktop` (optional for local full-stack run)

## Staging VPS (Ubuntu 22.04 / 24.04)
- Docker Engine + Docker Compose v2
- Nginx Reverse Proxy listening on port `80` (using `deploy/nginx-staging.conf`)
- `jq` installed (`sudo apt-get update && sudo apt-get install -y jq`)
- Non-root deploy user (`deployer`) in the `docker` group with write permissions on `/opt/ticketflow-l02`
- Dedicated Ed25519 SSH key pair (`deploy_staging_ed25519`)
- Firewall (`ufw`) allowing only ports `22` and `80` (ports `5001` & `5101` bound to `127.0.0.1` only)

## GitHub Repository
- Disposable **Public** repository on GitHub Free
- Actions enabled with default Read/Write or explicit workflow `permissions`
- Package visibility: Ensure `ghcr.io/<owner>/ticketflow-l02-api` and `ticketflow-l02-web` are Public (or add GHCR login on VPS if Private)

# TROUBLESHOOTING — Lesson 02

## 1. `ci-baseline.yml` succeeded and created Release, why didn't `cd-verify-staging.yml` auto-trigger?
GitHub intentionally blocks events triggered by the default `GITHUB_TOKEN` from starting another workflow (anti-recursion protection). Either trigger `cd-verify-staging.yml` via `workflow_dispatch` with `release_tag: v1.0.0`, or publish a Release manually from the GitHub Releases UI.

## 2. `docker pull` fails with `denied` on Staging VPS
By default, new GHCR container packages may inherit Private visibility even on a Public repo. Go to your GitHub profile → **Packages** → select `ticketflow-l02-api` and `ticketflow-l02-web` → **Package settings** → Change visibility to **Public** (or authenticate Docker on Staging VPS with a read-only `read:packages` token).

## 3. `curl: (7) Failed to connect` on Staging VPS
Check:
- `sudo systemctl status nginx`
- `sudo nginx -t`
- `docker ps` (verify `ticketflow-l02-api-1` and `ticketflow-l02-web-1` are running on `127.0.0.1:5001` and `127.0.0.1:5101`)
- `sudo ufw status` (port `80` must be allowed)

## 4. Playwright fails locally with `Executable doesn't exist`
After building `tests/TicketFlow.E2E`, install the Chromium browser binary once:
```powershell
pwsh tests/TicketFlow.E2E/bin/Debug/net10.0/playwright.ps1 install chromium
```
On Ubuntu GitHub-hosted runners:
```bash
pwsh tests/TicketFlow.E2E/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
```

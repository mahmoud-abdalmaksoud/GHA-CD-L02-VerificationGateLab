# LAB-GUIDE — Lesson 02: Post-Deployment Verification Gate

## Step 1: Verify Local Baseline (.NET + Unit Tests)
```powershell
dotnet restore TicketFlow.sln
dotnet build TicketFlow.sln
dotnet test tests/TicketFlow.UnitTests/TicketFlow.UnitTests.csproj
```

## Step 2: Run Full Local Stack (Optional Docker Desktop Check)
Mirrors the exact Staging VPS Nginx + API + Angular topology on `http://localhost:8080`:
```powershell
docker compose -f deploy/docker-compose.local.yml up --build -d
curl.exe -s http://localhost:8080/api/version
curl.exe -s http://localhost:8080/health/ready
```
Open `http://localhost:8080` in your browser and confirm TicketFlow loads 3 events with the `LOCAL-DOCKER` badge.

Tear down when done:
```powershell
docker compose -f deploy/docker-compose.local.yml down
```

## Step 3: Create Disposable Public GitHub Repository & Configure Staging VPS
1. Create a new **Public** repository named `GHA-CD-L02-VerificationGateLab`.
2. Ensure Nginx on your Staging VPS uses `deploy/nginx-staging.conf` (`sudo nginx -t && sudo systemctl reload nginx`) and `jq` is installed (`sudo apt-get install -y jq`).
3. Configure Repository **Variables** (Settings → Secrets and variables → Actions → Variables):
   - `STAGING_HOST`: Staging VPS IP or hostname
   - `STAGING_USER`: `deployer` (non-root user in `docker` group)
   - `STAGING_PUBLIC_URL`: e.g. `http://<STAGING_IP>` (no trailing slash)
   - `STAGING_SSH_KNOWN_HOSTS`: output of `ssh-keyscan -t ed25519 <STAGING_HOST>`
4. Configure Repository **Secret**:
   - `STAGING_SSH_KEY`: contents of your dedicated `deploy_staging_ed25519` private key.
5. Push the starter repo and create baseline release `v1.0.0`:
```powershell
git init
git add .
git commit -m "chore: establish Lesson 02 starter baseline"
git branch -M main
git remote add origin https://github.com/<YOUR_USER>/GHA-CD-L02-VerificationGateLab.git
git push -u origin main
git tag v1.0.0
git push origin v1.0.0
```
6. Note: Because `ci-baseline.yml` creates the Release using `GITHUB_TOKEN`, GitHub prevents recursive workflow triggers — run `CD — Deploy & Verify Staging VPS` manually via **Run workflow (`workflow_dispatch`)** with `release_tag: v1.0.0` (or publish the release manually in UI) to confirm `deploy-staging` succeeds!

## Step 4: Follow the Interactive Milestones with Your AI Tutor
- **Milestone 1:** Implement `/health/live`, `/health/ready`, and `/metrics` in `TicketFlow.Api`.
- **Milestone 2:** Implement `wait-for-ready.sh` and `check-metrics-baseline.sh`.
- **Milestone 3:** Implement `verify-staging` job with Playwright E2E + `if: always()` `$GITHUB_STEP_SUMMARY`.
- **Experiments:** `EXP-L02-01` (`if: success()` vs `if: always()`) and `EXP-L02-02` (Warm-up latency curve).
- **Controlled Failures:** `FAIL-L02-01` (503 readiness), `FAIL-L02-02` (bounded timeout), `FAIL-L02-03` (broken Angular UI while API health is green).

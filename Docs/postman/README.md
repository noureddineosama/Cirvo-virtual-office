# Cirvo API — Postman Collection & Runner

This folder contains the complete Postman v2.1 collection covering **all 10 Phases** (all 19 controllers, 100% of `/api/v1` endpoints), a local environment file, and an automated collection runner.

## Files
- `Cirvo.postman_collection.json` — Full Postman v2.1.0 collection organized into 13 folders with Bearer auth, `Idempotency-Key` auto-generation, sample payloads, and automated `pm.test` scripts that chain IDs & tokens between requests.
- `Cirvo.local.postman_environment.json` — Local environment (`http://localhost:5000`, `ws://localhost:5200`, credentials, and chained ID variables).
- `run-collection.ps1` — Automated Collection Runner (uses **Newman** when Node/npx is available, or falls back to a zero-dependency **native PowerShell** runner with `-Native`).

## Quick Start (Postman Desktop)
1. Import `Cirvo.postman_collection.json` and `Cirvo.local.postman_environment.json` in Postman.
2. Select the **Cirvo Local (Dev)** environment.
3. Click **Run collection** on **Cirvo Virtual Office SaaS API v1** (or run any individual folder).

## Quick Start (CLI Collection Runner)
```powershell
# Run the full collection against your local API (uses Newman if available, else native PowerShell)
pwsh Docs/postman/run-collection.ps1 -BaseUrl http://localhost:5000

# Run a single folder (e.g., Billing or Recordings)
pwsh Docs/postman/run-collection.ps1 -BaseUrl http://localhost:5000 -Folder "12. Billing & Entitlements"

# Force zero-dependency native PowerShell runner
pwsh Docs/postman/run-collection.ps1 -BaseUrl http://localhost:5000 -Native
```

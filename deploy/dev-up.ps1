<#
.SYNOPSIS  Starts (or stops) the whole local dev stack with one command.
.EXAMPLE   pwsh deploy/dev-up.ps1          # start and wait until healthy
.EXAMPLE   pwsh deploy/dev-up.ps1 -Down    # stop (keep data)
.EXAMPLE   pwsh deploy/dev-up.ps1 -Reset   # stop and wipe all dev data volumes
#>
param([switch]$Down, [switch]$Reset)
$ErrorActionPreference = 'Stop'
$compose = Join-Path $PSScriptRoot 'docker-compose.yml'
$envFile = Join-Path $PSScriptRoot '.env'
$envArgs = if (Test-Path $envFile) { @('--env-file', $envFile) } else { @() }

if ($Reset) { docker compose -f $compose @envArgs down --volumes; exit $LASTEXITCODE }
if ($Down)  { docker compose -f $compose @envArgs down;           exit $LASTEXITCODE }

docker compose -f $compose @envArgs up -d --wait
if ($LASTEXITCODE -ne 0) { throw 'Dev stack failed to become healthy.' }

@"
Cirvo dev stack is up:
  Postgres (direct)  localhost:5432   owner=cirvo_owner  app=cirvo_app
  PgBouncer (pooled) localhost:6432   <- test RLS through this port
  Redis              localhost:6379
  Seq                http://localhost:5341
  Mailpit            http://localhost:8025   (SMTP 1025)
  MinIO console      http://localhost:9001
  LiveKit            ws://localhost:7880
"@ | Write-Host

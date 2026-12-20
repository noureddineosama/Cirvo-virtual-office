<#
.SYNOPSIS  Applies (or creates) EF Core migrations against the local dev database as the schema-owner role.
.EXAMPLE   pwsh deploy/migrate.ps1                       # apply all pending migrations (app + platform)
.EXAMPLE   pwsh deploy/migrate.ps1 -Add AddFooTable      # scaffold a new migration for the app context
#>
param([string]$Add)
$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
    # Requires the EF CLI: dotnet tool install --global dotnet-ef
    $project = @('--project', 'src/Cirvo.Infrastructure', '--startup-project', 'src/Cirvo.Infrastructure')
    if ($Add) {
        dotnet ef migrations add $Add --context AppDbContext @project --output-dir Persistence/Migrations/App
        Write-Host 'If the migration creates a TENANT table, add migrationBuilder.ProtectTenantTable("app", "<table>") to its Up() (organization FK + forced RLS). The tenant-isolation tests fail otherwise.'
        return
    }
    # Connection: CIRVO_MIGRATIONS_CONNECTION, default = docker-compose owner role on localhost:5433.
    dotnet ef database update --context AppDbContext @project
    dotnet ef database update --context PlatformDbContext @project
}
finally { Pop-Location }

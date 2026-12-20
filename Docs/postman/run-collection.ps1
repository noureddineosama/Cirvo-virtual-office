<#
.SYNOPSIS
    Cirvo API Postman Collection Runner (supports Newman CLI and zero-dependency native PowerShell mode).
.EXAMPLE
    pwsh Docs/postman/run-collection.ps1 -BaseUrl http://localhost:5000
.EXAMPLE
    pwsh Docs/postman/run-collection.ps1 -BaseUrl http://localhost:5000 -Folder "12. Billing & Entitlements"
.EXAMPLE
    pwsh Docs/postman/run-collection.ps1 -BaseUrl http://localhost:5000 -Native
#>
param(
    [string]$BaseUrl = "http://localhost:5000",
    [string]$CollectionPath = "$PSScriptRoot/Cirvo.postman_collection.json",
    [string]$EnvironmentPath = "$PSScriptRoot/Cirvo.local.postman_environment.json",
    [string]$Folder = "",
    [int]$Iterations = 1,
    [int]$DelayMs = 50,
    [switch]$Native,
    [string]$ReportDir = "$PSScriptRoot/reports"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $CollectionPath)) {
    throw "Collection file not found: $CollectionPath"
}

New-Item -ItemType Directory -Force -Path $ReportDir | Out-Null

function Invoke-NativeRunner {
    param([string]$ColPath, [string]$EnvPath, [string]$Base, [string]$TargetFolder)

    $collection = Get-Content $ColPath -Raw | ConvertFrom-Json
    $vars = @{}
    if (Test-Path $EnvPath) {
        $envJson = Get-Content $EnvPath -Raw | ConvertFrom-Json
        foreach ($v in $envJson.values) {
            if ($v.enabled) { $vars[$v.key] = [string]$v.value }
        }
    }
    $vars["baseUrl"] = $Base.TrimEnd('/')

    function Expand-Vars([string]$text) {
        if ([string]::IsNullOrEmpty($text)) { return $text }
        return [regex]::Replace($text, '\{\{([^}]+)\}\}', {
            param($m)
            $k = $m.Groups[1].Value.Trim()
            if ($k -eq '$guid') { return [guid]::NewGuid().ToString() }
            if ($vars.ContainsKey($k)) { return $vars[$k] }
            return $m.Value
        })
    }

    $passed = 0; $failed = 0; $skipped = 0
    Write-Host "`n=== Cirvo Native Collection Runner ($Base) ===" -ForegroundColor Cyan

    foreach ($folderItem in $collection.item) {
        if ($TargetFolder -and $folderItem.name -ne $TargetFolder) { continue }
        Write-Host "`n[$($folderItem.name)]" -ForegroundColor Yellow

        foreach ($reqItem in $folderItem.item) {
            $method = $reqItem.request.method
            $rawUrl = if ($reqItem.request.url -is [string]) { $reqItem.request.url } else { $reqItem.request.url.raw }
            $url = Expand-Vars $rawUrl
            $headers = @{ "Accept" = "application/json"; "Accept-Language" = ($vars["language"] ?? "en") }

            if ($reqItem.request.auth -and $reqItem.request.auth.type -eq "noauth") {
                # anonymous
            } elseif (-not [string]::IsNullOrWhiteSpace($vars["accessToken"])) {
                $headers["Authorization"] = "Bearer $($vars['accessToken'])"
            }

            if ($reqItem.request.header) {
                foreach ($h in $reqItem.request.header) {
                    if (-not $h.disabled) { $headers[$h.key] = Expand-Vars $h.value }
                }
            }

            $body = $null
            if ($reqItem.request.body -and $reqItem.request.body.mode -eq "raw") {
                $body = Expand-Vars $reqItem.request.body.raw
                $headers["Content-Type"] = "application/json"
            }

            if ($url -match '\{\{[^}]+\}\}') {
                Write-Host "  SKIP  $method $($reqItem.name) (unresolved variable in URL)" -ForegroundColor DarkGray
                $skipped++
                continue
            }

            try {
                $params = @{ Method = $method; Uri = $url; Headers = $headers; TimeoutSec = 30; ErrorAction = "Stop" }
                if ($null -ne $body) { $params["Body"] = $body }
                $resp = Invoke-WebRequest @params
                $status = [int]$resp.StatusCode
                Write-Host "  PASS  [$status] $method $($reqItem.name)" -ForegroundColor Green
                $passed++

                if ($resp.Content) {
                    try {
                        $json = $resp.Content | ConvertFrom-Json
                        if ($json.accessToken) { $vars["accessToken"] = $json.accessToken }
                        if ($json.id) {
                            if ($reqItem.name -match "Workspace") { $vars["workspaceId"] = $json.id }
                            elseif ($reqItem.name -match "Room") { $vars["roomId"] = $json.id }
                            elseif ($reqItem.name -match "Team") { $vars["teamId"] = $json.id }
                            elseif ($reqItem.name -match "Recording") { $vars["recordingId"] = $json.id }
                            elseif ($reqItem.name -match "Invoice") { $vars["invoiceId"] = $json.id }
                        }
                    } catch { }
                }
            } catch {
                $status = if ($_.Exception.Response) { [int]$_.Exception.Response.StatusCode } else { 0 }
                Write-Host "  FAIL  [$status] $method $($reqItem.name) -> $($_.Exception.Message)" -ForegroundColor Red
                $failed++
            }

            if ($DelayMs -gt 0) { Start-Sleep -Milliseconds $DelayMs }
        }
    }

    Write-Host "`n=== Summary: $passed passed, $failed failed, $skipped skipped ===" -ForegroundColor Cyan
    if ($failed -gt 0) { exit 1 }
}

$hasNewman = $null -ne (Get-Command newman -ErrorAction SilentlyContinue)
$hasNpx = $null -ne (Get-Command npx -ErrorAction SilentlyContinue)

if (-not $Native -and ($hasNewman -or $hasNpx)) {
    $junitFile = Join-Path $ReportDir "cirvo-postman-junit.xml"
    $newmanArgs = @(
        "run", $CollectionPath,
        "-e", $EnvironmentPath,
        "--env-var", "baseUrl=$BaseUrl",
        "-n", $Iterations,
        "--delay-request", $DelayMs,
        "-r", "cli,junit",
        "--reporter-junit-export", $junitFile
    )
    if ($Folder) {
        $newmanArgs += @("--folder", $Folder)
    }

    Write-Host "Running Cirvo Postman Collection via Newman against $BaseUrl ..." -ForegroundColor Cyan
    if ($hasNewman) {
        & newman @newmanArgs
    } else {
        & npx --yes newman @newmanArgs
    }
    exit $LASTEXITCODE
} else {
    if (-not $Native) {
        Write-Host "Newman/npx not found; falling back to native PowerShell Collection Runner." -ForegroundColor Yellow
    }
    Invoke-NativeRunner -ColPath $CollectionPath -EnvPath $EnvironmentPath -Base $BaseUrl -TargetFolder $Folder
}

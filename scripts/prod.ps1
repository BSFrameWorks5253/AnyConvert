<#
.SYNOPSIS
    Build/publish and run AnyConvert in production (Release) mode.
.DESCRIPTION
    Publishes AnyConvert.App in Release configuration (with Debug diagnostics stripped) to
    `publish/prod/<rid>/`, then launches the production binary.
.PARAMETER Runtime
    Target Runtime Identifier (defaults to `win-x64` on x64 Windows, `win-arm64` on ARM64 Windows).
.PARAMETER SelfContained
    Include the .NET runtime in the published output folder.
.PARAMETER BuildOnly
    Publish the production build without launching the app afterwards.
.PARAMETER NoBuild
    Skip publishing and run the existing production binary in the output folder.
.PARAMETER AppArgs
    Additional arguments forwarded to the production executable.
#>
[CmdletBinding()]
param(
    [string]$Runtime,
    [switch]$SelfContained,
    [switch]$BuildOnly,
    [switch]$NoBuild,
    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]]$AppArgs
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path -Parent $PSScriptRoot
$Project = Join-Path $RepoRoot 'src\AnyConvert.App\AnyConvert.App.csproj'

if (-not $Runtime) {
    $arch = [System.Runtime.InteropServices.RuntimeInformation]::OSArchitecture.ToString().ToLowerInvariant()
    $Runtime = "win-$arch"
}

$OutputDir = Join-Path $RepoRoot "publish\prod\$Runtime"
$ExePath = Join-Path $OutputDir 'AnyConvert.exe'

if (-not $NoBuild) {
    $running = Get-Process -Name 'AnyConvert' -ErrorAction SilentlyContinue | Where-Object {
        try { $_.Path -and $_.Path.StartsWith($OutputDir, [System.StringComparison]::OrdinalIgnoreCase) } catch { $false }
    }
    if ($running) {
        Write-Host "Stopping running AnyConvert instance(s) in $OutputDir so files can be updated..." -ForegroundColor Yellow
        $running | Stop-Process -Force -ErrorAction SilentlyContinue
        Start-Sleep -Milliseconds 400
    }

    $DotnetExe = (Get-Command dotnet -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source -First 1)
    if (-not $DotnetExe) {
        foreach ($candidate in @(
            "$env:ProgramFiles\dotnet\dotnet.exe",
            "$env:LOCALAPPDATA\Microsoft\dotnet\dotnet.exe",
            "$env:USERPROFILE\.dotnet\dotnet.exe"
        )) {
            if (Test-Path $candidate) {
                $DotnetExe = $candidate
                break
            }
        }
    }
    if (-not $DotnetExe) {
        Write-Error ".NET SDK (dotnet) was not found. Install .NET 10 SDK (https://dotnet.microsoft.com/download/dotnet/10.0) and try again."
        exit 1
    }

    $publishArgs = @(
        'publish', $Project,
        '-c', 'Release',
        '-r', $Runtime,
        '-o', $OutputDir,
        '-p:PublishReadyToRun=true'
    )
    if ($SelfContained) {
        $publishArgs += @('--self-contained', 'true')
    } else {
        $publishArgs += @('--self-contained', 'false')
    }

    Write-Host "Publishing AnyConvert in PRODUCTION mode ($Runtime)..." -ForegroundColor Green
    Write-Host "Command: dotnet $($publishArgs -join ' ')" -ForegroundColor DarkGray

    Push-Location $RepoRoot
    try {
        & $DotnetExe @publishArgs
        if ($LASTEXITCODE -ne 0) {
            exit $LASTEXITCODE
        }
    } finally {
        Pop-Location
    }

    Write-Host "Published to: $OutputDir" -ForegroundColor Green
}

if ($BuildOnly) {
    exit 0
}

if (-not (Test-Path $ExePath)) {
    Write-Error "Production executable not found at: $ExePath"
    exit 1
}

$env:DOTNET_ENVIRONMENT = 'Production'
$env:ANYCONVERT_ENV = 'production'

Write-Host "Launching AnyConvert production build..." -ForegroundColor Cyan
if ($AppArgs -and $AppArgs.Count -gt 0) {
    & $ExePath @AppArgs
} else {
    & $ExePath
}
exit $LASTEXITCODE

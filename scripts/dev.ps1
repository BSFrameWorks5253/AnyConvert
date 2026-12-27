<#
.SYNOPSIS
    Run AnyConvert in development (Debug) mode.
.DESCRIPTION
    Checks that the .NET 10 SDK is installed, then launches AnyConvert.App in Debug configuration
    (with Avalonia DevTools / DiagnosticsSupport enabled). Use -Watch for hot-reload development.
.PARAMETER Watch
    Run with `dotnet watch` for automatic rebuild/reload on code changes.
.PARAMETER NoRestore
    Skip NuGet package restore before running.
.PARAMETER Cli
    Run AnyConvert.Cli instead of the desktop app.
.PARAMETER AppArgs
    Additional arguments forwarded to the application after `--`.
#>
[CmdletBinding()]
param(
    [switch]$Watch,
    [switch]$NoRestore,
    [switch]$Cli,
    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]]$AppArgs
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path -Parent $PSScriptRoot
$Project = if ($Cli) {
    Join-Path $RepoRoot 'src\AnyConvert.Cli\AnyConvert.Cli.csproj'
} else {
    Join-Path $RepoRoot 'src\AnyConvert.App\AnyConvert.App.csproj'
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

$env:DOTNET_ENVIRONMENT = 'Development'
$env:ANYCONVERT_ENV = 'development'

$dotnetArgs = @()
if ($Watch) {
    $dotnetArgs += 'watch'
}
$dotnetArgs += @('run', '--project', $Project, '-c', 'Debug')
if ($NoRestore) {
    $dotnetArgs += '--no-restore'
}
if ($AppArgs -and $AppArgs.Count -gt 0) {
    $dotnetArgs += '--'
    $dotnetArgs += $AppArgs
}

Write-Host "Starting AnyConvert in DEV mode..." -ForegroundColor Cyan
Write-Host "Command: dotnet $($dotnetArgs -join ' ')" -ForegroundColor DarkGray

Push-Location $RepoRoot
try {
    & $DotnetExe @dotnetArgs
    exit $LASTEXITCODE
} finally {
    Pop-Location
}

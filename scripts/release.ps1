<#
.SYNOPSIS
    GUI release builder for AnyConvert: pops up a version dialog, builds AnyConvert-V_<version>.exe,
    and creates a new GitHub Release with the installer uploaded.
.DESCRIPTION
    Reads the current <Version> from Directory.Build.props, opens a popup dialog showing the
    auto-incremented next version (+1 patch) or letting you enter any custom version, builds the
    professional Windows installer named Releases\AnyConvert-V_<version>.exe, and optionally
    publishes it as a new GitHub Release using GITHUB_TOKEN from .env.
.PARAMETER Version
    Optional version override to skip the popup dialog (e.g. -Version 0.0.1).
.PARAMETER NoUpload
    Skip uploading the release to GitHub.
.PARAMETER NoGui
    Run non-interactively using the provided -Version (or auto-incremented patch version).
#>
[CmdletBinding()]
param(
    [string]$Version,
    [string]$Notes = "",
    [switch]$NoUpload,
    [switch]$NoGui
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path -Parent $PSScriptRoot
$PropsPath = Join-Path $RepoRoot 'Directory.Build.props'
$EnvPath = Join-Path $RepoRoot '.env'
$ReleasesDir = Join-Path $RepoRoot 'Releases'

# Ensure dotnet is on PATH
$env:Path = [Environment]::GetEnvironmentVariable("Path", "Machine") + ";" + [Environment]::GetEnvironmentVariable("Path", "User")
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw ".NET SDK (dotnet) was not found. Install .NET 10 SDK first."
}

function Read-DotEnvValue([string]$Key) {
    if (-not (Test-Path $EnvPath)) { return '' }
    $line = Get-Content $EnvPath | Where-Object { $_ -match "^$([regex]::Escape($Key))=" } | Select-Object -First 1
    if (-not $line) { return '' }
    return ($line -split '=', 2)[1].Trim()
}

function Get-CurrentVersion {
    $xml = [xml](Get-Content $PropsPath)
    $v = $xml.Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
    if (-not $v) { return '0.0.1' }
    return $v.Trim()
}

function Get-NextPatchVersion([string]$Ver) {
    $clean = $Ver -replace '^[Vv]_?', ''
    if ($clean -match '^(\d+)\.(\d+)\.(\d+)$') {
        return "$($Matches[1]).$($Matches[2]).$([int]$Matches[3] + 1)"
    }
    return '0.0.1'
}

function Set-ProjectVersion([string]$NewVer) {
    $text = Get-Content $PropsPath -Raw
    $updated = [regex]::Replace($text, '<Version>[^<]+</Version>', "<Version>$NewVer</Version>", 1)
    [System.IO.File]::WriteAllText($PropsPath, $updated, [System.Text.UTF8Encoding]::new($false))
}

$CurrentVer = Get-CurrentVersion
$SuggestedVer = if ($Version) { $Version } else { Get-NextPatchVersion $CurrentVer }
$UploadToGitHub = -not $NoUpload
$ReleaseNotes = $Notes
$Owner = Read-DotEnvValue 'GITHUB_OWNER'
if (-not $Owner) { $Owner = 'BSFrameWorks5253' }
$Repo = Read-DotEnvValue 'GITHUB_REPO'
if (-not $Repo) { $Repo = 'AnyConvert' }

if (-not $NoGui -and -not $Version) {
    Add-Type -AssemblyName System.Windows.Forms
    Add-Type -AssemblyName System.Drawing

    $form = New-Object System.Windows.Forms.Form
    $form.Text = 'AnyConvert — Release Builder'
    $form.Size = New-Object System.Drawing.Size(440, 340)
    $form.StartPosition = 'CenterScreen'
    $form.FormBorderStyle = 'FixedDialog'
    $form.MaximizeBox = $false
    $form.MinimizeBox = $false
    $form.BackColor = [System.Drawing.Color]::FromArgb(18, 22, 33)
    $form.ForeColor = [System.Drawing.Color]::FromArgb(241, 245, 249)
    $form.Font = New-Object System.Drawing.Font('Segoe UI', 9.5)

    $title = New-Object System.Windows.Forms.Label
    $title.Text = 'Build & Release AnyConvert'
    $title.Font = New-Object System.Drawing.Font('Segoe UI', 14, [System.Drawing.FontStyle]::Bold)
    $title.Location = New-Object System.Drawing.Point(20, 16)
    $title.AutoSize = $true
    $form.Controls.Add($title)

    $curLabel = New-Object System.Windows.Forms.Label
    $curLabel.Text = "Current version: $CurrentVer"
    $curLabel.ForeColor = [System.Drawing.Color]::FromArgb(148, 163, 184)
    $curLabel.Location = New-Object System.Drawing.Point(22, 48)
    $curLabel.AutoSize = $true
    $form.Controls.Add($curLabel)

    $verLabel = New-Object System.Windows.Forms.Label
    $verLabel.Text = 'New release version (auto +1 or custom):'
    $verLabel.Location = New-Object System.Drawing.Point(22, 80)
    $verLabel.AutoSize = $true
    $form.Controls.Add($verLabel)

    $verBox = New-Object System.Windows.Forms.TextBox
    $verBox.Text = $SuggestedVer
    $verBox.Location = New-Object System.Drawing.Point(22, 104)
    $verBox.Size = New-Object System.Drawing.Size(170, 26)
    $verBox.BackColor = [System.Drawing.Color]::FromArgb(30, 38, 56)
    $verBox.ForeColor = [System.Drawing.Color]::White
    $form.Controls.Add($verBox)

    $preview = New-Object System.Windows.Forms.Label
    $preview.Text = "Output: AnyConvert-V_$($verBox.Text).exe"
    $preview.ForeColor = [System.Drawing.Color]::FromArgb(96, 165, 250)
    $preview.Location = New-Object System.Drawing.Point(22, 134)
    $preview.AutoSize = $true
    $form.Controls.Add($preview)

    $verBox.Add_TextChanged({
        $preview.Text = "Output: AnyConvert-V_$($verBox.Text.Trim()).exe"
    })

    $btnPatch = New-Object System.Windows.Forms.Button
    $btnPatch.Text = '+1 Patch'
    $btnPatch.Location = New-Object System.Drawing.Point(202, 103)
    $btnPatch.Size = New-Object System.Drawing.Size(68, 27)
    $btnPatch.BackColor = [System.Drawing.Color]::FromArgb(40, 50, 72)
    $btnPatch.ForeColor = [System.Drawing.Color]::White
    $btnPatch.FlatStyle = 'Flat'
    $btnPatch.Add_Click({
        $verBox.Text = Get-NextPatchVersion $verBox.Text
    })
    $form.Controls.Add($btnPatch)

    $btnMinor = New-Object System.Windows.Forms.Button
    $btnMinor.Text = '+1 Minor'
    $btnMinor.Location = New-Object System.Drawing.Point(276, 103)
    $btnMinor.Size = New-Object System.Drawing.Size(68, 27)
    $btnMinor.BackColor = [System.Drawing.Color]::FromArgb(40, 50, 72)
    $btnMinor.ForeColor = [System.Drawing.Color]::White
    $btnMinor.FlatStyle = 'Flat'
    $btnMinor.Add_Click({
        $c = $verBox.Text.Trim() -replace '^[Vv]_?', ''
        if ($c -match '^(\d+)\.(\d+)\.(\d+)$') { $verBox.Text = "$($Matches[1]).$([int]$Matches[2] + 1).0" }
    })
    $form.Controls.Add($btnMinor)

    $btnMajor = New-Object System.Windows.Forms.Button
    $btnMajor.Text = '+1 Major'
    $btnMajor.Location = New-Object System.Drawing.Point(350, 103)
    $btnMajor.Size = New-Object System.Drawing.Size(68, 27)
    $btnMajor.BackColor = [System.Drawing.Color]::FromArgb(40, 50, 72)
    $btnMajor.ForeColor = [System.Drawing.Color]::White
    $btnMajor.FlatStyle = 'Flat'
    $btnMajor.Add_Click({
        $c = $verBox.Text.Trim() -replace '^[Vv]_?', ''
        if ($c -match '^(\d+)\.(\d+)\.(\d+)$') { $verBox.Text = "$([int]$Matches[1] + 1).0.0" }
    })
    $form.Controls.Add($btnMajor)

    $notesLabel = New-Object System.Windows.Forms.Label
    $notesLabel.Text = 'Release notes (optional):'
    $notesLabel.Location = New-Object System.Drawing.Point(22, 162)
    $notesLabel.AutoSize = $true
    $form.Controls.Add($notesLabel)

    $notesBox = New-Object System.Windows.Forms.TextBox
    $notesBox.Multiline = $true
    $notesBox.Location = New-Object System.Drawing.Point(22, 184)
    $notesBox.Size = New-Object System.Drawing.Size(396, 52)
    $notesBox.BackColor = [System.Drawing.Color]::FromArgb(30, 38, 56)
    $notesBox.ForeColor = [System.Drawing.Color]::White
    $notesBox.Text = $ReleaseNotes
    $form.Controls.Add($notesBox)

    $chkUpload = New-Object System.Windows.Forms.CheckBox
    $chkUpload.Text = "Upload new release to GitHub ($Owner/$Repo)"
    $chkUpload.Checked = $UploadToGitHub
    $chkUpload.Location = New-Object System.Drawing.Point(22, 244)
    $chkUpload.AutoSize = $true
    $form.Controls.Add($chkUpload)

    $btnCancel = New-Object System.Windows.Forms.Button
    $btnCancel.Text = 'Cancel'
    $btnCancel.Location = New-Object System.Drawing.Point(220, 272)
    $btnCancel.Size = New-Object System.Drawing.Size(90, 30)
    $btnCancel.DialogResult = [System.Windows.Forms.DialogResult]::Cancel
    $btnCancel.BackColor = [System.Drawing.Color]::FromArgb(40, 50, 72)
    $btnCancel.ForeColor = [System.Drawing.Color]::White
    $btnCancel.FlatStyle = 'Flat'
    $form.Controls.Add($btnCancel)

    $btnBuild = New-Object System.Windows.Forms.Button
    $btnBuild.Text = 'Build & Release'
    $btnBuild.Location = New-Object System.Drawing.Point(318, 272)
    $btnBuild.Size = New-Object System.Drawing.Size(100, 30)
    $btnBuild.DialogResult = [System.Windows.Forms.DialogResult]::OK
    $btnBuild.BackColor = [System.Drawing.Color]::FromArgb(0, 122, 255)
    $btnBuild.ForeColor = [System.Drawing.Color]::White
    $btnBuild.FlatStyle = 'Flat'
    $form.Controls.Add($btnBuild)

    $form.AcceptButton = $btnBuild
    $form.CancelButton = $btnCancel

    $result = $form.ShowDialog()
    if ($result -ne [System.Windows.Forms.DialogResult]::OK) {
        Write-Host 'Release cancelled.' -ForegroundColor Yellow
        exit 0
    }

    $TargetVersion = $verBox.Text.Trim() -replace '^[Vv]_?', ''
    $ReleaseNotes = $notesBox.Text.Trim()
    $UploadToGitHub = $chkUpload.Checked
} else {
    $TargetVersion = $SuggestedVer -replace '^[Vv]_?', ''
}

if ($TargetVersion -notmatch '^\d+\.\d+\.\d+$') {
    throw "Invalid version '$TargetVersion'. Use semantic format like 0.0.1"
}

$InstallerName = "AnyConvert-V_$TargetVersion.exe"
$BuiltSetupPath = Join-Path $ReleasesDir "AnyConvert-$TargetVersion-win-Setup.exe"
$FinalExePath = Join-Path $ReleasesDir $InstallerName

Write-Host "=== AnyConvert Release Builder: V_$TargetVersion ===" -ForegroundColor Cyan

# 1. Update Directory.Build.props version
Set-ProjectVersion $TargetVersion
Write-Host "Updated Directory.Build.props -> <Version>$TargetVersion</Version>" -ForegroundColor Green

# 2. Build professional Windows installer
Push-Location $RepoRoot
try {
    & (Join-Path $RepoRoot 'build\build-installer.ps1') -Version $TargetVersion -OutputDir $ReleasesDir
    if ($LASTEXITCODE -ne 0) {
        throw "build-installer.ps1 failed with exit code $LASTEXITCODE"
    }
} finally {
    Pop-Location
}

if (-not (Test-Path $BuiltSetupPath)) {
    throw "Expected installer not found at: $BuiltSetupPath"
}

if (Test-Path $FinalExePath) {
    Remove-Item $FinalExePath -Force
}
Move-Item $BuiltSetupPath $FinalExePath -Force
$sizeMb = [math]::Round((Get-Item $FinalExePath).Length / 1MB, 2)
Write-Host "Created installer: $FinalExePath ($sizeMb MB)" -ForegroundColor Green

# 3. Upload as a new GitHub Release
if ($UploadToGitHub) {
    $Token = Read-DotEnvValue 'GITHUB_TOKEN'
    if (-not $Token) {
        throw "GITHUB_TOKEN is empty in .env. Add your GitHub token to .env or re-run with -NoUpload."
    }

    $Tag = "v$TargetVersion"
    $ReleaseTitle = "AnyConvert V_$TargetVersion"
    $Body = if ($ReleaseNotes) { $ReleaseNotes } else { "Release $ReleaseTitle ($InstallerName)." }

    $headers = @{
        Authorization = "Bearer $Token"
        Accept        = 'application/vnd.github+json'
        'User-Agent'  = 'AnyConvert-Release'
    }

    # Ensure TLS 1.2 for Windows PowerShell 5.1
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

    Write-Host "Creating GitHub Release $Tag on $Owner/$Repo..." -ForegroundColor Cyan
    $payload = @{
        tag_name   = $Tag
        name       = $ReleaseTitle
        body       = $Body
        draft      = $false
        prerelease = $false
    } | ConvertTo-Json

    $release = Invoke-RestMethod -Method Post `
        -Uri "https://api.github.com/repos/$Owner/$Repo/releases" `
        -Headers $headers `
        -ContentType 'application/json' `
        -Body $payload

    $uploadBase = ($release.upload_url -replace '\{\?name,label\}$', '')
    $uploadUri = "${uploadBase}?name=$([uri]::EscapeDataString($InstallerName))"

    Write-Host "Uploading $InstallerName ($sizeMb MB)..." -ForegroundColor Cyan
    $uploadHeaders = @{
        Authorization = "Bearer $Token"
        Accept        = 'application/vnd.github+json'
        'User-Agent'  = 'AnyConvert-Release'
    }
    $asset = Invoke-RestMethod -Method Post `
        -Uri $uploadUri `
        -Headers $uploadHeaders `
        -ContentType 'application/octet-stream' `
        -InFile $FinalExePath

    Write-Host "Published release: $($release.html_url)" -ForegroundColor Green
    Write-Host "Uploaded asset:    $($asset.browser_download_url)" -ForegroundColor Green
}

Write-Host "Done! AnyConvert V_$TargetVersion is ready." -ForegroundColor Green

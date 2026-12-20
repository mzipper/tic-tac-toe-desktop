# Run after the owner approves the changelog and the exact build to retain.
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskArtifacts = Join-Path $taskRoot '.artifacts'
$taskExe = Join-Path $taskArtifacts 'win-x64\TicTacToe.Desktop.exe'
if (!(Test-Path -LiteralPath $taskExe -PathType Leaf)) { throw 'Run scripts/publish.ps1 first.' }
$taskVersion = [System.Diagnostics.FileVersionInfo]::GetVersionInfo($taskExe).ProductVersion.Split('+')[0]
if ($taskVersion -notmatch '^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$') { throw "Invalid executable version: $taskVersion" }
$taskReleaseRoot = Join-Path $taskArtifacts 'releases'
$taskVersionRoot = Join-Path $taskReleaseRoot $taskVersion
$taskArchiveExe = Join-Path $taskVersionRoot 'TicTacToe.Desktop.exe'
foreach ($taskPath in @($taskArtifacts, $taskReleaseRoot, $taskVersionRoot, $taskArchiveExe)) {
    if ((Test-Path -LiteralPath $taskPath) -and (Get-Item -LiteralPath $taskPath).LinkType) {
        throw "Refusing to archive through linked path: $taskPath"
    }
}
if (Test-Path -LiteralPath $taskArchiveExe) {
    if ((Get-FileHash -LiteralPath $taskExe -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $taskArchiveExe -Algorithm SHA256).Hash) {
        throw "Version $taskVersion already has a different archived EXE. Choose a new version; the archive was not overwritten."
    }
    Write-Output "Already archived: $taskArchiveExe"
    return
}
New-Item -ItemType Directory -Force -Path $taskVersionRoot | Out-Null
[System.IO.File]::Copy($taskExe, $taskArchiveExe, $false)
Write-Output "Archived: $taskArchiveExe"

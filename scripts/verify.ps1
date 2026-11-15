$ErrorActionPreference = 'Stop'
$taskDotnet = Join-Path $PSScriptRoot 'dotnet.ps1'
$taskRoot = Split-Path -Parent $PSScriptRoot
Push-Location $taskRoot
try {
    & $taskDotnet build TicTacToe.sln --no-restore --disable-build-servers '-m:1' '-p:UseSharedCompilation=false'
    if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
    & $taskDotnet test tests/TicTacToe.Tests/TicTacToe.Tests.csproj --no-build --no-restore '-m:1'
    if ($LASTEXITCODE -ne 0) { throw 'Tests failed.' }
    & $taskDotnet format TicTacToe.sln --no-restore --verify-no-changes
    if ($LASTEXITCODE -ne 0) { throw 'Formatting check failed. Run dotnet format TicTacToe.sln --no-restore.' }
} finally {
    Pop-Location
}

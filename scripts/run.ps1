$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
& (Join-Path $PSScriptRoot 'dotnet.ps1') run --project (Join-Path $taskRoot 'src\TicTacToe.Desktop') @args
exit $LASTEXITCODE

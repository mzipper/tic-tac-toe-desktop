$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskOutput = Join-Path $taskRoot '.artifacts\win-x64'
& (Join-Path $PSScriptRoot 'dotnet.ps1') publish (Join-Path $taskRoot 'src\TicTacToe.Desktop') --configuration Release --runtime win-x64 --self-contained true --output $taskOutput --disable-build-servers '-m:1' '-p:UseSharedCompilation=false' '-p:RestoreLockedMode=true'
if ($LASTEXITCODE -ne 0) { throw 'Publishing failed.' }
& (Join-Path $PSScriptRoot 'notices.ps1') -OutputPath $taskOutput
Write-Output "Run $taskOutput\TicTacToe.Desktop.exe (keep the entire directory together)."

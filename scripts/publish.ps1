$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskOutput = Join-Path $taskRoot '.artifacts\win-x64'
$taskArtifacts = [System.IO.Path]::GetFullPath((Join-Path $taskRoot '.artifacts'))
$taskStaging = Join-Path $taskArtifacts 'win-x64-staging'
if ((Test-Path -LiteralPath $taskArtifacts) -and (Get-Item -LiteralPath $taskArtifacts).LinkType) {
    throw "Refusing to publish through linked directory: $taskArtifacts"
}
# Restrict cleanup to these two generated output folders; archives are never touched.
foreach ($taskPath in @($taskStaging, $taskOutput)) {
    if ([System.IO.Path]::GetDirectoryName([System.IO.Path]::GetFullPath($taskPath)) -ne $taskArtifacts) {
        throw "Refusing to replace output outside $taskArtifacts"
    }
    if ((Test-Path -LiteralPath $taskPath) -and (Get-Item -LiteralPath $taskPath).LinkType) {
        throw "Refusing to replace linked output directory: $taskPath"
    }
}
if (Test-Path -LiteralPath $taskStaging) { Remove-Item -LiteralPath $taskStaging -Recurse -Force }
& (Join-Path $PSScriptRoot 'dotnet.ps1') publish (Join-Path $taskRoot 'src\TicTacToe.Desktop') --configuration Release --runtime win-x64 --self-contained true --output $taskStaging --disable-build-servers '-m:1' '-p:UseSharedCompilation=false' '-p:RestoreLockedMode=true' '-p:PublishSingleFile=true' '-p:IncludeNativeLibrariesForSelfExtract=true' '-p:DebugType=embedded' '-p:CopyOutputSymbolsToPublishDirectory=false'
if ($LASTEXITCODE -ne 0) { throw 'Publishing failed.' }
# Native package symbols are optional debugging assets, not game dependencies.
Get-ChildItem -LiteralPath $taskStaging -File -Filter '*.pdb' | Remove-Item -Force
$taskFiles = @(Get-ChildItem -LiteralPath $taskStaging)
if ($taskFiles.Count -ne 1 -or $taskFiles[0].Name -ne 'TicTacToe.Desktop.exe') {
    throw 'Expected exactly one executable in staging. Production output has not been replaced.'
}
if (Test-Path -LiteralPath $taskOutput) { Remove-Item -LiteralPath $taskOutput -Recurse -Force }
Move-Item -LiteralPath $taskStaging -Destination $taskOutput
Write-Output "Share $taskOutput\TicTacToe.Desktop.exe. Dependency notices are embedded in About > Licenses."

# Install the pinned SDK in this repository, without a system-wide installation.
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskVersion = (Get-Content (Join-Path $taskRoot 'global.json') -Raw | ConvertFrom-Json).sdk.version
$taskSdkPath = Join-Path $taskRoot '.tools\dotnet'
$taskExecutable = Join-Path $taskSdkPath 'dotnet.exe'
if ((Test-Path -LiteralPath $taskExecutable) -and (& $taskExecutable --version) -eq $taskVersion) {
    Write-Output "SDK $taskVersion is already available."
    exit 0
}
$taskChannel = ($taskVersion.Split('.')[0..1] -join '.')
$taskMetadata = Invoke-RestMethod -Uri "https://builds.dotnet.microsoft.com/dotnet/release-metadata/$taskChannel/releases.json"
$taskSdk = $taskMetadata.releases | ForEach-Object { $_.sdks } | Where-Object { $_.version -eq $taskVersion } | Select-Object -First 1
$taskDownload = $taskSdk.files | Where-Object { $_.rid -eq 'win-x64' -and $_.name -like '*.zip' } | Select-Object -First 1
if (!$taskDownload -or !$taskDownload.url.StartsWith('https://builds.dotnet.microsoft.com/dotnet/')) {
    throw 'The pinned SDK could not be resolved from official Microsoft metadata.'
}
New-Item -ItemType Directory -Force -Path $taskSdkPath | Out-Null
$taskArchive = Join-Path $taskRoot '.tools\dotnet-sdk.zip'
Invoke-WebRequest -Uri $taskDownload.url -OutFile $taskArchive
if ((Get-FileHash -LiteralPath $taskArchive -Algorithm SHA512).Hash -ne $taskDownload.hash) {
    throw 'SDK checksum verification failed.'
}
Expand-Archive -LiteralPath $taskArchive -DestinationPath $taskSdkPath -Force
Write-Output "Installed SDK $taskVersion in .tools/dotnet."

param([Parameter(Mandatory = $true)][string] $OutputPath)

$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskNotices = Join-Path $OutputPath 'ThirdPartyNotices'
$taskCache = Join-Path $taskRoot '.tools\nuget'
if (!(Test-Path -LiteralPath $taskCache)) {
    throw 'Run publishing through scripts/publish.ps1 to populate the local package cache.'
}
New-Item -ItemType Directory -Force -Path $taskNotices | Out-Null
Copy-Item -LiteralPath (Join-Path $taskRoot 'THIRD-PARTY-NOTICES.md') -Destination $OutputPath -Force
Copy-Item -LiteralPath (Join-Path $taskRoot 'licenses') -Destination $taskNotices -Recurse -Force
$taskLock = Get-Content -LiteralPath (Join-Path $taskRoot 'src\TicTacToe.Desktop\packages.lock.json') -Raw | ConvertFrom-Json
$taskPackages = $taskLock.dependencies.'net10.0'.PSObject.Properties | Where-Object { $_.Value.type -ne 'Project' }
$taskSummary = [System.Collections.Generic.List[string]]::new()
$taskSummary.Add('Package copyright and license declarations (see MIT.txt and individual notices):')
foreach ($taskPackage in $taskPackages) {
    $taskName = $taskPackage.Name
    $taskVersion = $taskPackage.Value.resolved
    $taskPackagePath = Join-Path $taskCache ($taskName.ToLowerInvariant() + '\' + $taskVersion)
    $taskSpecPath = Join-Path $taskPackagePath ($taskName.ToLowerInvariant() + '.nuspec')
    if (!(Test-Path -LiteralPath $taskSpecPath)) { throw "Missing metadata for $taskName $taskVersion" }
    [xml] $taskSpec = Get-Content -LiteralPath $taskSpecPath -Raw
    $taskMetadata = $taskSpec.package.metadata
    $taskSummary.Add("`n$taskName $taskVersion`n$($taskMetadata.copyright)`nLicense: $($taskMetadata.license.InnerText)")
    $taskPackageNotices = Join-Path $taskNotices $taskName
    New-Item -ItemType Directory -Force -Path $taskPackageNotices | Out-Null
    Copy-Item -LiteralPath $taskSpecPath -Destination $taskPackageNotices -Force
    Get-ChildItem -LiteralPath $taskPackagePath -File | Where-Object { $_.Name -match 'LICENSE|NOTICE|COPYING|OFL' } | ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination $taskPackageNotices -Force
    }
}
# Include .NET runtime pack notices for a self-contained distribution.
$taskRuntimeCache = Join-Path $taskCache 'microsoft.netcore.app.runtime.win-x64'
if (Test-Path -LiteralPath $taskRuntimeCache) {
    Get-ChildItem -LiteralPath $taskRuntimeCache -Recurse -File | Where-Object { $_.Name -match '^LICENSE|^THIRD.PARTY.NOTICES' } | ForEach-Object {
        $taskRuntimeNotices = Join-Path $taskNotices '.NET'
        New-Item -ItemType Directory -Force -Path $taskRuntimeNotices | Out-Null
        Copy-Item -LiteralPath $_.FullName -Destination $taskRuntimeNotices -Force
    }
}
$taskSummary | Set-Content -LiteralPath (Join-Path $taskNotices 'PACKAGES.txt') -Encoding utf8

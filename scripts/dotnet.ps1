$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskLocalSdk = Join-Path $taskRoot '.tools\dotnet\dotnet.exe'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
$env:DOTNET_NOLOGO = '1'
$env:DOTNET_CLI_HOME = Join-Path $taskRoot '.tools\cli'
$env:NUGET_PACKAGES = Join-Path $taskRoot '.tools\nuget'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
Push-Location $taskRoot
try {
    if (Test-Path -LiteralPath $taskLocalSdk) {
        $env:DOTNET_ROOT = Split-Path -Parent $taskLocalSdk
        & $taskLocalSdk @args
    } else {
        & dotnet @args
    }
    $taskExitCode = $LASTEXITCODE
} finally {
    Pop-Location
}
exit $taskExitCode

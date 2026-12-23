param(
    [switch]$SkipTests
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dotnet = Join-Path $root '.tools\dotnet\dotnet.exe'
$buildOutput = Join-Path $root 'artifacts\build'
$releaseOutput = Join-Path $root 'dist\MiaoCap'

if (-not (Test-Path $dotnet)) {
    throw "Portable .NET SDK not found at $dotnet"
}

Push-Location $root
try {
    New-Item -ItemType Directory -Force $buildOutput, $releaseOutput | Out-Null
    & $dotnet build src\MiaoCap\MiaoCap.csproj -c Release -o $buildOutput
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }

    if (-not $SkipTests) {
        & $dotnet run --project tests\MiaoCap.Smoke\MiaoCap.Smoke.csproj -c Release
        if ($LASTEXITCODE -ne 0) {
            exit $LASTEXITCODE
        }
        & $dotnet run --project tests\MiaoCap.UiSmoke\MiaoCap.UiSmoke.csproj -c Release
        if ($LASTEXITCODE -ne 0) {
            exit $LASTEXITCODE
        }
        & $dotnet run --project tests\MiaoCap.EncodingSmoke\MiaoCap.EncodingSmoke.csproj -c Release
        if ($LASTEXITCODE -ne 0) {
            exit $LASTEXITCODE
        }
    }

    Get-ChildItem $buildOutput -File | Copy-Item -Destination $releaseOutput -Force
    Get-ChildItem $releaseOutput -File |
        Where-Object { $_.Name -in @('MiaoCap.exe', 'MiaoCap.dll', 'MiaoCap.pdb', 'MiaoCap.deps.json', 'MiaoCap.runtimeconfig.json') } |
        Remove-Item -Force -Confirm:$false
    "Miu Cap release files copied to $releaseOutput"
}
finally {
    Pop-Location
}

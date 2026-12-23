param(
    [string]$Version = '0.2.0'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dotnet = Join-Path $root '.tools\dotnet\dotnet.exe'
$publishDirectory = Join-Path $root 'artifacts\publish\win-x64'
$installerDirectory = Join-Path $root 'artifacts\installer'
$stagingDirectory = Join-Path $root 'artifacts\package\win-x64'
$setupPath = Join-Path $installerDirectory "MiuCap-$Version-win-x64-setup.exe"
$zipPath = Join-Path $installerDirectory "MiuCap-$Version-win-x64.zip"

if (-not (Test-Path -LiteralPath $dotnet)) {
    throw "Portable .NET SDK not found at $dotnet"
}

New-Item -ItemType Directory -Force $publishDirectory, $installerDirectory, $stagingDirectory | Out-Null
& $dotnet publish (Join-Path $root 'src\MiaoCap\MiaoCap.csproj') `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:DebugType=None `
    -p:DebugSymbols=false `
    -o $publishDirectory
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$iscc = $env:INNO_SETUP_COMPILER
if ([string]::IsNullOrWhiteSpace($iscc)) {
    $command = Get-Command 'ISCC.exe' -ErrorAction SilentlyContinue
    if ($null -ne $command) {
        $iscc = $command.Source
    }
}
if ([string]::IsNullOrWhiteSpace($iscc)) {
    $candidates = @(
        (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
        (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe'),
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe')
    )
    $iscc = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}
if ([string]::IsNullOrWhiteSpace($iscc)) {
    throw 'Inno Setup compiler not found. Install Inno Setup 6 or set INNO_SETUP_COMPILER.'
}

& $iscc (Join-Path $root 'installer\MiuCap.iss')
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

Get-ChildItem -LiteralPath $stagingDirectory -File | Remove-Item -Force -Confirm:$false
Copy-Item -LiteralPath (Join-Path $publishDirectory 'MiuCap.exe') -Destination $stagingDirectory
Copy-Item -LiteralPath (Join-Path $root 'LICENSE') -Destination $stagingDirectory
Copy-Item -LiteralPath (Join-Path $root 'README.md') -Destination $stagingDirectory
if (Test-Path -LiteralPath $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force -Confirm:$false
}
Compress-Archive -Path (Join-Path $stagingDirectory '*') -DestinationPath $zipPath

Get-Item -LiteralPath $setupPath, $zipPath | Select-Object FullName, Length

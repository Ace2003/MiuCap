$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dotnetRoot = Join-Path $root '.tools\dotnet'
$releaseExecutable = Join-Path $root 'dist\MiaoCap\MiuCap.exe'
$buildExecutable = Join-Path $root 'src\MiaoCap\bin\Release\net10.0-windows\MiuCap.exe'
$executable = if (Test-Path $releaseExecutable) { $releaseExecutable } else { $buildExecutable }

if (-not (Test-Path $executable)) {
    throw "MiuCap.exe not found. Run scripts\build.ps1 first."
}

$env:DOTNET_ROOT = $dotnetRoot
Start-Process -FilePath $executable -WorkingDirectory (Split-Path $executable)

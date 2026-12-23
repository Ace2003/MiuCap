param(
    [Parameter(Mandatory = $true)]
    [string]$Executable
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class MiuInstallNative {
    [DllImport("user32.dll")]
    public static extern bool PrintWindow(IntPtr hwnd, IntPtr hdc, uint flags);
}
'@

$executable = (Resolve-Path -LiteralPath $Executable).Path
$installDirectory = Split-Path -Parent $executable
$instanceId = 'miu-install-' + [Guid]::NewGuid().ToString('N')
$settingsPath = Join-Path ([System.IO.Path]::GetTempPath()) ($instanceId + '.json')
$env:MIAOCAP_INSTANCE_ID = $instanceId
$env:MIAOCAP_SETTINGS_PATH = $settingsPath
Remove-Item Env:\DOTNET_ROOT -ErrorAction SilentlyContinue

$process = Start-Process -FilePath $executable -WorkingDirectory $installDirectory -PassThru
try {
    $condition = New-Object System.Windows.Automation.PropertyCondition (
        [System.Windows.Automation.AutomationElement]::NameProperty,
        'Miu Cap'
    )
    $deadline = [DateTime]::UtcNow.AddSeconds(15)
    $mainWindow = $null
    do {
        $mainWindow = [System.Windows.Automation.AutomationElement]::RootElement.FindFirst(
            [System.Windows.Automation.TreeScope]::Children,
            $condition
        )
        if ($null -eq $mainWindow) {
            Start-Sleep -Milliseconds 100
        }
    }
    while ($null -eq $mainWindow -and [DateTime]::UtcNow -lt $deadline)

    if ($null -eq $mainWindow) {
        throw 'Installed Miu Cap window did not appear.'
    }

    $bounds = $mainWindow.Current.BoundingRectangle
    $bitmap = New-Object System.Drawing.Bitmap ([int]$bounds.Width), ([int]$bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    try {
        $hdc = $graphics.GetHdc()
        try {
            $printed = [MiuInstallNative]::PrintWindow([IntPtr]$mainWindow.Current.NativeWindowHandle, $hdc, 2)
            if (-not $printed) {
                throw 'PrintWindow failed for the installed application.'
            }
        }
        finally {
            $graphics.ReleaseHdc($hdc)
        }
        $evidence = Join-Path $PSScriptRoot '..\docs\evidence\2026-12-24-installer-runtime.png'
        $bitmap.Save($evidence, [System.Drawing.Imaging.ImageFormat]::Png)
    }
    finally {
        $graphics.Dispose()
        $bitmap.Dispose()
    }

    Write-Output 'PASS installed self-contained app launched without DOTNET_ROOT'
}
finally {
    Remove-Item Env:\MIAOCAP_INSTANCE_ID -ErrorAction SilentlyContinue
    Remove-Item Env:\MIAOCAP_SETTINGS_PATH -ErrorAction SilentlyContinue
    if (Test-Path -LiteralPath $settingsPath) {
        Remove-Item -LiteralPath $settingsPath -Force -Confirm:$false
    }
    if (-not $process.HasExited) {
        Stop-Process -Id $process.Id -Force -Confirm:$false
    }
}

param(
    [string]$Executable
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class MiuUiNative {
    [StructLayout(LayoutKind.Sequential)]
    public struct MOUSEINPUT {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public UIntPtr dwExtraInfo;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct INPUT {
        public uint type;
        public MOUSEINPUT mi;
    }
    [DllImport("user32.dll")]
    public static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")]
    public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
    [DllImport("user32.dll")]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
    [DllImport("user32.dll")]
    public static extern bool PrintWindow(IntPtr hWnd, IntPtr hdc, uint nFlags);

    public static void Drag(int left, int top, int right, int bottom, int screenWidth, int screenHeight) {
        SendMouse(0x0001 | 0x8000, left * 65535 / Math.Max(1, screenWidth - 1), top * 65535 / Math.Max(1, screenHeight - 1));
        System.Threading.Thread.Sleep(80);
        SendMouse(0x0002, 0, 0);
        System.Threading.Thread.Sleep(80);
        SendMouse(0x0001 | 0x8000, right * 65535 / Math.Max(1, screenWidth - 1), bottom * 65535 / Math.Max(1, screenHeight - 1));
        System.Threading.Thread.Sleep(120);
        SendMouse(0x0004, 0, 0);
    }

    private static void SendMouse(uint flags, int dx, int dy) {
        INPUT input = new INPUT();
        input.type = 0;
        input.mi.dx = dx;
        input.mi.dy = dy;
        input.mi.dwFlags = flags;
        uint sent = SendInput(1, new[] { input }, Marshal.SizeOf(typeof(INPUT)));
        if (sent == 0) {
            throw new System.ComponentModel.Win32Exception();
        }
    }
}
"@

$root = Split-Path -Parent $PSScriptRoot
$dotnetRoot = Join-Path $root '.tools\dotnet'
$releaseExecutable = Join-Path $root 'dist\MiaoCap\MiuCap.exe'
$buildExecutable = Join-Path $root 'src\MiaoCap\bin\Release\net10.0-windows\MiuCap.exe'
if (-not [string]::IsNullOrWhiteSpace($Executable)) {
    $executable = (Resolve-Path $Executable).Path
}
else {
    $executable = if (Test-Path $releaseExecutable) { $releaseExecutable } else { $buildExecutable }
}
$evidence = Join-Path $root 'docs\evidence'
$instanceId = 'miu-ui-' + [Guid]::NewGuid().ToString('N')
$settingsPath = Join-Path ([System.IO.Path]::GetTempPath()) ($instanceId + '.json')
$settingsText = [string][char]0x8bbe + [char]0x7f6e
$settingsTitle = "Miu Cap " + $settingsText
$exitText = [string][char]0x9000 + [char]0x51fa
$soundTestText = [string][char]0x8BD5 + [char]0x542C + [char]0x97F3 + [char]0x6548

if (-not (Test-Path $executable)) {
    throw "MiuCap.exe not found. Build the solution first."
}

$env:DOTNET_ROOT = $dotnetRoot
$env:MIAOCAP_INSTANCE_ID = $instanceId
$env:MIAOCAP_SETTINGS_PATH = $settingsPath

$process = Start-Process -FilePath $executable -WorkingDirectory (Split-Path $executable) -PassThru
$results = New-Object System.Collections.Generic.List[string]

function Wait-ForElement {
    param(
        [System.Windows.Automation.AutomationElement]$Parent,
        [string]$Name,
        [int]$TimeoutSeconds = 10
    )

    $nameCondition = New-Object System.Windows.Automation.PropertyCondition (
        [System.Windows.Automation.AutomationElement]::NameProperty,
        $Name
    )
    $processCondition = New-Object System.Windows.Automation.PropertyCondition (
        [System.Windows.Automation.AutomationElement]::ProcessIdProperty,
        $process.Id
    )
    $condition = New-Object System.Windows.Automation.AndCondition $nameCondition, $processCondition
    $deadline = [DateTime]::UtcNow.AddSeconds($TimeoutSeconds)
    do {
        $element = $Parent.FindFirst([System.Windows.Automation.TreeScope]::Subtree, $condition)
        if ($null -ne $element) {
            return $element
        }
        Start-Sleep -Milliseconds 100
    }
    while ([DateTime]::UtcNow -lt $deadline)

    throw "Timed out waiting for UI element '$Name'."
}

function Bring-ToFront {
    param([System.Windows.Automation.AutomationElement]$Element)

    $handle = [IntPtr]$Element.Current.NativeWindowHandle
    if ($handle -eq [IntPtr]::Zero) {
        throw "UI element has no native window handle."
    }
    $positioned = [MiuUiNative]::SetWindowPos($handle, [IntPtr](-1), 0, 0, 0, 0, 0x43)
    if (-not $positioned) {
        throw "SetWindowPos failed for $($Element.Current.Name)."
    }
    Start-Sleep -Milliseconds 250
}

function Save-WindowImage {
    param(
        [System.Windows.Automation.AutomationElement]$Element,
        [string]$Path
    )

    $bounds = $Element.Current.BoundingRectangle
    if ($bounds.Width -le 0 -or $bounds.Height -le 0) {
        throw "UI element has invalid bounds: $($bounds)"
    }

    $bitmap = New-Object System.Drawing.Bitmap ([int]$bounds.Width), ([int]$bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    try {
        $handle = [IntPtr]$Element.Current.NativeWindowHandle
        $hdc = $graphics.GetHdc()
        try {
            $printed = [MiuUiNative]::PrintWindow($handle, $hdc, 2)
            if (-not $printed) {
                throw "PrintWindow failed for $($Element.Current.Name)."
            }
        }
        finally {
            $graphics.ReleaseHdc($hdc)
        }
        $bitmap.Save($Path, [System.Drawing.Imaging.ImageFormat]::Png)
    }
    finally {
        $graphics.Dispose()
        $bitmap.Dispose()
    }
}

function Save-ScreenImage {
    param(
        [System.Windows.Automation.AutomationElement]$Element,
        [string]$Path
    )

    $bounds = $Element.Current.BoundingRectangle
    $bitmap = New-Object System.Drawing.Bitmap ([int]$bounds.Width), ([int]$bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    try {
        try {
            $graphics.CopyFromScreen([int]$bounds.Left, [int]$bounds.Top, 0, 0, $bitmap.Size, [System.Drawing.CopyPixelOperation]::SourceCopy)
        }
        catch {
            $hdc = $graphics.GetHdc()
            try {
                $printed = [MiuUiNative]::PrintWindow([IntPtr]$Element.Current.NativeWindowHandle, $hdc, 2)
                if (-not $printed) { throw }
            }
            finally {
                $graphics.ReleaseHdc($hdc)
            }
        }
        $bitmap.Save($Path, [System.Drawing.Imaging.ImageFormat]::Png)
    }
    finally {
        $graphics.Dispose()
        $bitmap.Dispose()
    }
}

try {
    $mainWindow = Wait-ForElement ([System.Windows.Automation.AutomationElement]::RootElement) 'Miu Cap'
    Start-Sleep -Milliseconds 800
    Bring-ToFront $mainWindow
    $results.Add("PASS floating toolbar window appeared: $($mainWindow.Current.ControlType.ProgrammaticName) $($mainWindow.Current.BoundingRectangle)")

    $toolbarPath = Join-Path $evidence '2026-12-22-miu-toolbar.png'
    Save-WindowImage $mainWindow $toolbarPath
    $results.Add("PASS toolbar screenshot saved: $toolbarPath")
    $toolbarScreenPath = Join-Path $evidence '2026-12-22-miu-toolbar-screen.png'
    Save-ScreenImage $mainWindow $toolbarScreenPath
    $results.Add("PASS toolbar screen capture saved: $toolbarScreenPath")

    $captureArea = $mainWindow.FindFirst([System.Windows.Automation.TreeScope]::Subtree, (New-Object System.Windows.Automation.PropertyCondition ([System.Windows.Automation.AutomationElement]::AutomationIdProperty), 'CaptureHitArea'))
    $recordArea = $mainWindow.FindFirst([System.Windows.Automation.TreeScope]::Subtree, (New-Object System.Windows.Automation.PropertyCondition ([System.Windows.Automation.AutomationElement]::AutomationIdProperty), 'RecordHitArea'))
    if ($null -ne $captureArea -and $null -ne $recordArea) {
        $captureBounds = $captureArea.Current.BoundingRectangle
        [MiuUiNative]::SetCursorPos([int]($captureBounds.Left + $captureBounds.Width * 0.5), [int]($captureBounds.Top + $captureBounds.Height * 0.5)) | Out-Null
        Start-Sleep -Milliseconds 180
        $captureHoverPath = Join-Path $evidence '2026-12-22-miu-capture-hover.png'
        Save-ScreenImage $mainWindow $captureHoverPath
        $results.Add("PASS capture hover effect captured: $captureHoverPath")
        [MiuUiNative]::SetCursorPos(10, 10) | Out-Null
        Start-Sleep -Milliseconds 700
        $recordBounds = $recordArea.Current.BoundingRectangle
        [MiuUiNative]::SetCursorPos([int]($recordBounds.Left + $recordBounds.Width * 0.5), [int]($recordBounds.Top + $recordBounds.Height * 0.5)) | Out-Null
        Start-Sleep -Milliseconds 220
        $recordHoverPath = Join-Path $evidence '2026-12-22-miu-record-hover.png'
        Save-ScreenImage $mainWindow $recordHoverPath
        $results.Add("PASS record hover effect captured: $recordHoverPath")
        [MiuUiNative]::SetCursorPos(10, 10) | Out-Null
        Start-Sleep -Milliseconds 700
    }

    $screenBounds = [System.Windows.Automation.AutomationElement]::RootElement.Current.BoundingRectangle
    $screenWidth = [int]$screenBounds.Width
    $screenHeight = [int]$screenBounds.Height
    $beforeDrag = $mainWindow.Current.BoundingRectangle
    $dragStartX = [int]($beforeDrag.Left + ($beforeDrag.Width * 0.5))
    $dragStartY = [int]($beforeDrag.Top + ($beforeDrag.Height * 0.4))
    [MiuUiNative]::Drag($dragStartX, $dragStartY, ($dragStartX + 70), ($dragStartY + 45), $screenWidth, $screenHeight)
    Start-Sleep -Milliseconds 700
    $afterDrag = $mainWindow.Current.BoundingRectangle
    $dragDistance = [Math]::Sqrt([Math]::Pow($afterDrag.Left - $beforeDrag.Left, 2) + [Math]::Pow($afterDrag.Top - $beforeDrag.Top, 2))
    if ($dragDistance -lt 20) {
        throw "Miu component did not drag (distance=$dragDistance)."
    }
    $results.Add("PASS Miu component drag moves the window (distance=$([int]$dragDistance))")

    $settingsButton = Wait-ForElement $mainWindow $settingsText 5
    $invokePattern = $settingsButton.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
    $invokePattern.Invoke()
    $results.Add('PASS Miu charm Settings entry invoked')

    $settingsWindow = Wait-ForElement ([System.Windows.Automation.AutomationElement]::RootElement) $settingsTitle
    Start-Sleep -Milliseconds 800
    Bring-ToFront $settingsWindow
    $results.Add("PASS settings window appeared: $($settingsWindow.Current.ControlType.ProgrammaticName) $($settingsWindow.Current.BoundingRectangle)")

    $exitButton = Wait-ForElement $settingsWindow $exitText 5
    if (-not $exitButton.Current.IsEnabled) {
        throw 'Settings Exit button is disabled.'
    }
    $results.Add('PASS settings Exit button is visible and enabled')

    $settingsImagePath = Join-Path $evidence '2026-12-22-miu-settings.png'
    Save-WindowImage $settingsWindow $settingsImagePath
    $results.Add("PASS settings screenshot saved: $settingsImagePath")

    $soundTestButton = Wait-ForElement $settingsWindow $soundTestText 5
    $soundPattern = $soundTestButton.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
    $soundPattern.Invoke()
    $results.Add('PASS settings sound test invoked without error')

    $exitPattern = $exitButton.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
    $exitPattern.Invoke()

    $deadline = [DateTime]::UtcNow.AddSeconds(8)
    while (-not $process.HasExited -and [DateTime]::UtcNow -lt $deadline) {
        Start-Sleep -Milliseconds 100
    }
    if (-not $process.HasExited) {
        throw 'Miu Cap did not exit after activating the settings Exit button.'
    }
    $results.Add('PASS settings Exit button shut down the application')

    $verificationPath = Join-Path $evidence '2026-12-22-miu-ui-verification.txt'
    $results | Set-Content -Path $verificationPath -Encoding utf8
    $results | ForEach-Object { Write-Output $_ }
}
catch {
    $results.Add("FAIL " + $_.Exception.Message)
    $verificationPath = Join-Path $evidence "2026-12-22-miu-ui-verification.txt"
    $results | Set-Content -Path $verificationPath -Encoding utf8
    if (-not $process.HasExited) {
        Stop-Process -Id $process.Id -Force -Confirm:$false
    }
    throw
}
finally {
    Remove-Item Env:\MIAOCAP_INSTANCE_ID -ErrorAction SilentlyContinue
    Remove-Item Env:\MIAOCAP_SETTINGS_PATH -ErrorAction SilentlyContinue
    if (Test-Path $settingsPath) {
        Remove-Item $settingsPath -Force -Confirm:$false
    }
}

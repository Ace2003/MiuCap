param(
    [string]$Executable,
    [bool]$WatermarkEnabled = $true,
    [string]$Tag = ''
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class MiuWorkflowNative {
    [StructLayout(LayoutKind.Sequential)]
    public struct MOUSEINPUT {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public UIntPtr dwExtraInfo;
    }
    [DllImport("user32.dll")]
    public static extern int GetSystemMetrics(int nIndex);
    [DllImport("user32.dll")]
    public static extern IntPtr GetDC(IntPtr hWnd);
    [DllImport("user32.dll")]
    public static extern int ReleaseDC(IntPtr hWnd, IntPtr hdc);
    [DllImport("gdi32.dll")]
    public static extern int GetDeviceCaps(IntPtr hdc, int nIndex);
    [DllImport("user32.dll")]
    public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
    [DllImport("user32.dll")]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
    [DllImport("user32.dll")]
    public static extern bool PrintWindow(IntPtr hWnd, IntPtr hdc, uint nFlags);
    [DllImport("user32.dll")]
    public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    public static void Drag(int left, int top, int right, int bottom, int screenWidth, int screenHeight) {
        SendMouse(0x0001 | 0x8000, left * 65535 / Math.Max(1, screenWidth - 1), top * 65535 / Math.Max(1, screenHeight - 1));
        System.Threading.Thread.Sleep(80);
        SendMouse(0x0002, 0, 0);
        System.Threading.Thread.Sleep(80);
        SendMouse(0x0001 | 0x8000, right * 65535 / Math.Max(1, screenWidth - 1), bottom * 65535 / Math.Max(1, screenHeight - 1));
        System.Threading.Thread.Sleep(120);
        SendMouse(0x0004, 0, 0);
    }

    public static void Click(int x, int y, int screenWidth, int screenHeight) {
        SendMouse(0x0001 | 0x8000, x * 65535 / Math.Max(1, screenWidth - 1), y * 65535 / Math.Max(1, screenHeight - 1));
        System.Threading.Thread.Sleep(60);
        SendMouse(0x0002, 0, 0);
        System.Threading.Thread.Sleep(60);
        SendMouse(0x0004, 0, 0);
    }

    public static void RightClick(int x, int y, int screenWidth, int screenHeight) {
        SendMouse(0x0001 | 0x8000, x * 65535 / Math.Max(1, screenWidth - 1), y * 65535 / Math.Max(1, screenHeight - 1));
        System.Threading.Thread.Sleep(60);
        SendMouse(0x0008, 0, 0);
        System.Threading.Thread.Sleep(60);
        SendMouse(0x0010, 0, 0);
    }

    public static void KeyDown(ushort key) {
        keybd_event((byte)key, 0, 0x0000, UIntPtr.Zero);
    }

    public static void KeyUp(ushort key) {
        keybd_event((byte)key, 0, 0x0002, UIntPtr.Zero);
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
$dotnet = Join-Path $root '.tools\dotnet\dotnet.exe'
$buildExecutable = Join-Path $root 'artifacts\build\MiuCap.exe'
$releaseExecutable = Join-Path $root 'dist\MiaoCap\MiuCap.exe'
if (-not [string]::IsNullOrWhiteSpace($Executable)) {
    $executable = (Resolve-Path $Executable).Path
}
elseif (Test-Path $buildExecutable) {
    $executable = $buildExecutable
}
else {
    $executable = $releaseExecutable
}

$evidence = Join-Path $root 'docs\evidence'
$captureDirectory = Join-Path $root 'artifacts\runtime-captures'
New-Item -ItemType Directory -Force $evidence, $captureDirectory | Out-Null
$instanceId = 'miu-workflow-' + [Guid]::NewGuid().ToString('N')
$settingsPath = Join-Path ([System.IO.Path]::GetTempPath()) ($instanceId + '.json')
$settings = @{
    saveDirectory = $captureDirectory
    animationsEnabled = $false
    alwaysOnTop = $true
    watermarkEnabled = $WatermarkEnabled
    language = 'zh-CN'
} | ConvertTo-Json
$suffix = if ([string]::IsNullOrWhiteSpace($Tag)) { '' } else { "-$Tag" }
Set-Content -LiteralPath $settingsPath -Value $settings -Encoding utf8

$captureText = [string][char]0x622A + [char]0x5C4F
$recordText = [string][char]0x5F55 + [char]0x5C4F
$annotateText = [string][char]0x6279 + [char]0x6CE8
$cancelText = [string][char]0x53D6 + [char]0x6D88
$closeText = [string][char]0x5173 + [char]0x95ED
$okText = [string][char]0x786E + [char]0x5B9A
$settingsText = [string][char]0x8BBE + [char]0x7F6E
$exitText = [string][char]0x9000 + [char]0x51FA
$previewTitle = 'Miu Cap ' + [char]0x2014 + ' Screenshot'
$annotationTitle = 'Miu Cap ' + [char]0x2014 + ' Annotate'
$textToolText = [string][char]0x6587 + [char]0x5B57
$lineToolText = [string][char]0x76F4 + [char]0x7EBF
$copyText = [string][char]0x590D + [char]0x5236
$saveAsText = [string][char]0x53E6 + [char]0x5B58 + [char]0x4E3A
$closeSnapshotText = [string][char]0x5173 + [char]0x95ED + [char]0x5FEB + [char]0x7167
$colorText = [string][char]0x989C + [char]0x8272
$fontSizeText = [string][char]0x5B57 + [char]0x53F7
$textBoxText = [string][char]0x6279 + [char]0x6CE8 + [char]0x6587 + [char]0x672C + [char]0x8F93 + [char]0x5165 + [char]0x6846
$dragHandleText = [string][char]0x62D6 + [char]0x52A8 + [char]0x6279 + [char]0x6CE8 + [char]0x6587 + [char]0x672C + [char]0x6846

$env:DOTNET_ROOT = Join-Path $root '.tools\dotnet'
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

function Invoke-Element {
    param([System.Windows.Automation.AutomationElement]$Element)
    try {
        $pattern = $Element.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
        $pattern.Invoke()
        return
    }
    catch {
    }

    $current = $Element
    while ($null -ne $current -and $current.Current.ControlType -ne [System.Windows.Automation.ControlType]::Button) {
        $current = [System.Windows.Automation.TreeWalker]::ControlViewWalker.GetParent($current)
    }
    if ($null -ne $current) {
        $pattern = $current.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
        $pattern.Invoke()
        return
    }

    throw "No invokable button found for $($Element.Current.Name)."
}

function Bring-ToFront {
    param([System.Windows.Automation.AutomationElement]$Element)
    $handle = [IntPtr]$Element.Current.NativeWindowHandle
    [MiuWorkflowNative]::SetWindowPos($handle, [IntPtr](-1), 0, 0, 0, 0, 0x43) | Out-Null
    Start-Sleep -Milliseconds 200
}

function Save-WindowImage {
    param(
        [System.Windows.Automation.AutomationElement]$Element,
        [string]$Path
    )

    $bounds = $Element.Current.BoundingRectangle
    $bitmap = New-Object System.Drawing.Bitmap ([int]$bounds.Width), ([int]$bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    try {
        $hdc = $graphics.GetHdc()
        try {
            $printed = [MiuWorkflowNative]::PrintWindow([IntPtr]$Element.Current.NativeWindowHandle, $hdc, 2)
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

function Drag-Region {
    param(
        [int]$Left,
        [int]$Top,
        [int]$Right,
        [int]$Bottom
    )

    [MiuWorkflowNative]::Drag($Left, $Top, $Right, $Bottom, $script:screenWidth, $script:screenHeight)
    Start-Sleep -Milliseconds 250
}

function Get-NewestImage {
    param([string]$Extension)
    Get-ChildItem -LiteralPath $captureDirectory -File -Filter "*.$Extension" |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1
}

try {
    $mainWindow = Wait-ForElement ([System.Windows.Automation.AutomationElement]::RootElement) 'Miu Cap' 15
    $screenBounds = [System.Windows.Automation.AutomationElement]::RootElement.Current.BoundingRectangle
    $script:screenWidth = [int]$screenBounds.Width
    $script:screenHeight = [int]$screenBounds.Height
    Bring-ToFront $mainWindow
    $results.Add('PASS isolated Miu Cap instance launched')

    $captureButton = Wait-ForElement $mainWindow $captureText 5
    Invoke-Element $captureButton
    $selector = Wait-ForElement ([System.Windows.Automation.AutomationElement]::RootElement) 'Select capture region' 8
    Bring-ToFront $selector
    Drag-Region 120 120 820 520
    $results.Add('PASS screenshot region selected')

    $snapshot = Wait-ForElement ([System.Windows.Automation.AutomationElement]::RootElement) $previewTitle 12
    Bring-ToFront $snapshot
    $lineTool = Wait-ForElement $snapshot $lineToolText 5
    $copyButton = Wait-ForElement $snapshot $copyText 5
    $saveAsButton = Wait-ForElement $snapshot $saveAsText 5
    if (-not $lineTool.Current.IsEnabled -or -not $copyButton.Current.IsEnabled -or -not $saveAsButton.Current.IsEnabled) {
        throw 'Screenshot snapshot toolbar actions are disabled.'
    }
    $results.Add('PASS borderless screenshot snapshot shows Line, Copy, and Save As actions')

    $snapshotImage = Join-Path $evidence '2026-12-24-screenshot-snapshot-runtime.png'
    Save-WindowImage $snapshot $snapshotImage
    $results.Add("PASS screenshot snapshot captured: $snapshotImage")

    $screenshot = Get-NewestImage 'png'
    if ($null -eq $screenshot) {
        throw 'No auto-saved screenshot was found.'
    }
    Copy-Item -LiteralPath $screenshot.FullName -Destination (Join-Path $evidence "2026-12-22-screenshot-watermark$suffix.png") -Force
    $results.Add("PASS auto-saved screenshot found: $($screenshot.Name)")

    $annotation = $snapshot
    $results.Add('PASS capture opened the snapshot workspace directly')
    Bring-ToFront $annotation

    Invoke-Element (Wait-ForElement $annotation $textToolText 5)
    $annotationBounds = $annotation.Current.BoundingRectangle
    $canvasClickX = [int]($annotationBounds.Left + ($annotationBounds.Width * 0.45))
    $canvasClickY = [int]($annotationBounds.Top + ($annotationBounds.Height * 0.55))
    [MiuWorkflowNative]::Click($canvasClickX, $canvasClickY, $script:screenWidth, $script:screenHeight)
    $textBox = Wait-ForElement $annotation $textBoxText 5
    $textBoxBefore = $textBox.Current.BoundingRectangle
    $dragHandle = Wait-ForElement $annotation $dragHandleText 5
    $handleBounds = $dragHandle.Current.BoundingRectangle
    $handleX = [int]($handleBounds.Left + ($handleBounds.Width * 0.5))
    $handleY = [int]($handleBounds.Top + ($handleBounds.Height * 0.5))
    [MiuWorkflowNative]::Drag($handleX, $handleY, ($handleX - 45), ($handleY - 25), $script:screenWidth, $script:screenHeight)
    Start-Sleep -Milliseconds 400
    $textBoxAfter = $textBox.Current.BoundingRectangle
    $textDragDistance = [Math]::Sqrt([Math]::Pow($textBoxAfter.Left - $textBoxBefore.Left, 2) + [Math]::Pow($textBoxAfter.Top - $textBoxBefore.Top, 2))
    if ($textDragDistance -lt 5) {
        throw "Annotation text editor did not drag (distance=$textDragDistance)."
    }
    $results.Add("PASS annotation text editor dragged from its header (distance=$([int]$textDragDistance))")

    $textBoxForAlt = Wait-ForElement $annotation $textBoxText 5
    $altBounds = $textBoxForAlt.Current.BoundingRectangle
    $altStartX = [int]($altBounds.Left + ($altBounds.Width * 0.5))
    $altStartY = [int]($altBounds.Top + ($altBounds.Height * 0.5))
    [MiuWorkflowNative]::KeyDown([uint16]0x12)
    try {
        [MiuWorkflowNative]::Drag($altStartX, $altStartY, ($altStartX + 55), ($altStartY + 30), $script:screenWidth, $script:screenHeight)
    }
    finally {
        [MiuWorkflowNative]::KeyUp([uint16]0x12)
    }
    Start-Sleep -Milliseconds 400
    $altAfter = $textBoxForAlt.Current.BoundingRectangle
    $altDragDistance = [Math]::Sqrt([Math]::Pow($altAfter.Left - $altBounds.Left, 2) + [Math]::Pow($altAfter.Top - $altBounds.Top, 2))
    if ($altDragDistance -lt 5) {
        throw "Annotation text editor did not Alt-drag from the text area (distance=$altDragDistance)."
    }
    $results.Add("PASS annotation text editor Alt-dragged from the text area (distance=$([int]$altDragDistance))")

    $textEditorImage = Join-Path $evidence '2026-12-22-annotation-text-editor.png'
    Save-WindowImage $annotation $textEditorImage
    $results.Add("PASS annotation text editor captured: $textEditorImage")

    $typeBounds = $textBoxForAlt.Current.BoundingRectangle
    [MiuWorkflowNative]::Click([int]($typeBounds.Left + ($typeBounds.Width * 0.4)), [int]($typeBounds.Top + ($typeBounds.Height * 0.4)), $script:screenWidth, $script:screenHeight)
    $textValuePattern = $textBoxForAlt.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern)
    $textValuePattern.SetValue('Miu')
    $typedValue = $textValuePattern.Current.Value
    if ($typedValue -notmatch 'Miu') {
        throw "Annotation text box did not accept normal text entry after Alt-drag."
    }
    $textBoxForAlt.SetFocus()
    [MiuWorkflowNative]::KeyDown([uint16]0x0D)
    [MiuWorkflowNative]::KeyUp([uint16]0x0D)
    Start-Sleep -Milliseconds 300
    if (-not $textBoxForAlt.Current.IsOffscreen) {
        throw 'Annotation text editor remained visible after Enter was pressed.'
    }
    $results.Add('PASS Enter fixed the text and removed the dashed editor')
    Start-Sleep -Milliseconds 300

    Invoke-Element (Wait-ForElement $annotation $closeSnapshotText 5)
    Start-Sleep -Milliseconds 500

    $recordButton = Wait-ForElement $mainWindow $recordText 5
    Invoke-Element $recordButton
    $selector = Wait-ForElement ([System.Windows.Automation.AutomationElement]::RootElement) 'Select capture region' 8
    Bring-ToFront $selector
    Drag-Region 120 120 820 520
    $results.Add('PASS recording region selected')

    $recording = Wait-ForElement ([System.Windows.Automation.AutomationElement]::RootElement) 'Miu Cap Recording' 12
    Bring-ToFront $recording
    $recordingAnnotate = Wait-ForElement $recording $annotateText 5
    if (-not $recordingAnnotate.Current.IsEnabled) {
        throw 'Recording Annotate button is disabled.'
    }
    $results.Add('PASS recording controls show enabled Annotate button')
    Invoke-Element $recordingAnnotate
    $liveAnnotationTitle = 'Miu Cap ' + [char]0x2014 + ' Live Annotation'
    $null = Wait-ForElement ([System.Windows.Automation.AutomationElement]::RootElement) $liveAnnotationTitle 8
    $results.Add('PASS recording Annotate button opened live annotation')
    Invoke-Element (Wait-ForElement $recording $annotateText 5)
    Start-Sleep -Milliseconds 300
    $recordingImage = Join-Path $evidence '2026-12-22-recording-control.png'
    Save-WindowImage $recording $recordingImage
    $results.Add("PASS recording controls captured: $recordingImage")

    Start-Sleep -Milliseconds 2500
    Invoke-Element (Wait-ForElement $recording 'Stop' 5)
    Start-Sleep -Milliseconds 600
    [System.Windows.Forms.SendKeys]::SendWait('{ENTER}')
    $results.Add('PASS recording stopped and save confirmation dismissed')

    $video = Get-NewestImage 'mp4'
    if ($null -eq $video) {
        throw 'No recorded MP4 was found.'
    }
    $frame = Join-Path $evidence "2026-12-22-recording-frame$suffix.png"
    & $dotnet run --project (Join-Path $root 'artifacts\video-probe\VideoProbe.csproj') -c Release -- $video.FullName $frame
    if ($LASTEXITCODE -ne 0) {
        throw 'Video probe failed.'
    }
    $results.Add("PASS recorded frame decoded: $frame")

    Invoke-Element (Wait-ForElement $mainWindow $settingsText 5)
    $settingsWindow = Wait-ForElement ([System.Windows.Automation.AutomationElement]::RootElement) ('Miu Cap ' + $settingsText) 8
    Invoke-Element (Wait-ForElement $settingsWindow $exitText 5)
    $deadline = [DateTime]::UtcNow.AddSeconds(8)
    while (-not $process.HasExited -and [DateTime]::UtcNow -lt $deadline) {
        Start-Sleep -Milliseconds 100
    }
    if (-not $process.HasExited) {
        throw 'Miu Cap did not exit from Settings.'
    }
    $results.Add('PASS application exited cleanly')

    $verificationPath = Join-Path $evidence '2026-12-22-capture-workflow-verification.txt'
    $results | Set-Content -LiteralPath $verificationPath -Encoding utf8
    $results | ForEach-Object { Write-Output $_ }
}
catch {
    $results.Add('FAIL ' + $_.Exception.Message)
    $verificationPath = Join-Path $evidence '2026-12-22-capture-workflow-verification.txt'
    $results | Set-Content -LiteralPath $verificationPath -Encoding utf8
    if (-not $process.HasExited) {
        Stop-Process -Id $process.Id -Force -Confirm:$false
    }
    throw
}
finally {
    Remove-Item Env:\MIAOCAP_INSTANCE_ID -ErrorAction SilentlyContinue
    Remove-Item Env:\MIAOCAP_SETTINGS_PATH -ErrorAction SilentlyContinue
    if (Test-Path $settingsPath) {
        Remove-Item -LiteralPath $settingsPath -Force -Confirm:$false
    }
}

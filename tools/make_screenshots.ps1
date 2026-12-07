# Store screenshots: opens Store\sample\Project-notes.md in the Debug build and captures five views
# into Store\screenshots\. Run after a Debug build: powershell -File tools\make_screenshots.ps1
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Windows.Forms, System.Drawing
Add-Type @'
using System.Runtime.InteropServices;
public static class Mouse {
  [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] static extern void mouse_event(uint f, int x, int y, uint d, System.IntPtr e);
  public static void ClickAt(int x, int y) { SetCursorPos(x, y); mouse_event(2, 0, 0, 0, System.IntPtr.Zero); mouse_event(4, 0, 0, 0, System.IntPtr.Zero); }
}
'@
$root = Split-Path $PSScriptRoot
$out = Join-Path $root 'Store\screenshots'
$capture = Join-Path $PSScriptRoot 'capture_window.ps1'
$exe = Get-ChildItem (Join-Path $root 'bin\Debug') -Recurse -Filter WinMD.exe | Select-Object -First 1 -ExpandProperty FullName

Get-Process WinMD -ErrorAction SilentlyContinue | Stop-Process -Force
$p = Start-Process $exe -ArgumentList ('"' + (Join-Path $root 'Store\sample\Project-notes.md') + '"') -PassThru
Start-Sleep 7; $p.Refresh()
$win = [Windows.Automation.AutomationElement]::FromHandle($p.MainWindowHandle)

function Find-ByName([string]$name) {
    $win.FindFirst('Descendants', (New-Object Windows.Automation.PropertyCondition([Windows.Automation.AutomationElement]::NameProperty, $name)))
}
function Invoke-ByName([string]$name) {
    $e = Find-ByName $name
    if (-not $e) { throw "UI element '$name' not found" }
    $e.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
    Start-Sleep -Milliseconds 900
}
function Shot([string]$file, [string]$focusId = 'MarkdownEditor') {
    # Keyboard focus on a toolbar button keeps its tooltip open; move it to the content first.
    $f = $win.FindFirst('Descendants', (New-Object Windows.Automation.PropertyCondition([Windows.Automation.AutomationElement]::AutomationIdProperty, $focusId)))
    # A real click on empty space closes any tooltip (UIA SetFocus does not, and WebView2 refuses it).
    [Mouse]::ClickAt(1500, 900)
    Start-Sleep -Milliseconds 600
    # Park the mouse over empty space so no tooltip shows.
    [System.Windows.Forms.Cursor]::Position = New-Object System.Drawing.Point 1500, 900; Start-Sleep -Milliseconds 700
    powershell -NoProfile -File $capture -Out (Join-Path $out $file) }
$menu = [string][char]0x22EE

# Theme menu label says what it switches to; make sure we start light.
Invoke-ByName $menu
if (Find-ByName 'Light theme') { Invoke-ByName 'Light theme' } else { [System.Windows.Forms.SendKeys]::SendWait('{ESC}'); Start-Sleep 1 }

Shot '1-editor.png'
Invoke-ByName 'Preview'; Start-Sleep 2
Shot '2-preview.png' 'PreviewWeb'
Invoke-ByName $menu; Invoke-ByName 'Dark theme'; Start-Sleep 2
Shot '3-dark.png' 'PreviewWeb'
Invoke-ByName 'Edit'
# Find bar with a term, then replace row.
Invoke-ByName ([string][char]0xD83D + [char]0xDD0D)
$box = $win.FindFirst('Descendants', (New-Object Windows.Automation.PropertyCondition([Windows.Automation.AutomationElement]::AutomationIdProperty, 'FindBox')))
$box.GetCurrentPattern([Windows.Automation.ValuePattern]::Pattern).SetValue('PDF'); Start-Sleep 1
Invoke-ByName ([string][char]0x21C4); Start-Sleep 1
Shot '4-find.png' 'FindBox'
Invoke-ByName $menu; Invoke-ByName 'Light theme'

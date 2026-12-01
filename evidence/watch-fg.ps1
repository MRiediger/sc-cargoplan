<#
S14.7 G7: logs every 500 ms which window has the foreground (process, hwnd) and the style of VRto3D's window
(the visible vrserver window: topmost / click-through) to watch-fg.log, for -Minutes. Read-only, no input, no focus:
started hidden by .\s147.ps1 -Watch.
#>
param([double]$Minutes = 4)

Add-Type -Namespace S147w -Name Win -MemberDefinition @'
[DllImport("user32.dll")] public static extern System.IntPtr GetForegroundWindow();
[DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(System.IntPtr h, out uint pid);
[DllImport("user32.dll")] public static extern System.IntPtr GetWindowLongPtrW(System.IntPtr h, int i);
[DllImport("user32.dll")] public static extern bool IsWindowVisible(System.IntPtr h);
public delegate bool EnumProc(System.IntPtr h, System.IntPtr l);
[DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc f, System.IntPtr l);
public static string Styles(uint pid) {
  var sb = new System.Text.StringBuilder();
  EnumWindows((h, l) => { uint p; GetWindowThreadProcessId(h, out p); if (p == pid && IsWindowVisible(h)) { long ex = GetWindowLongPtrW(h, -20).ToInt64();
    sb.AppendFormat("[{0} topmost={1} clickthrough={2}]", h, (ex & 0x8) != 0, (ex & 0x20) != 0); } return true; }, System.IntPtr.Zero);
  return sb.ToString(); }
'@

$log = Join-Path $PSScriptRoot 'watch-fg.log'
$until = (Get-Date).AddMinutes($Minutes)
$last = ''
"=== watch start $(Get-Date -Format 'HH:mm:ss.fff') for $Minutes min" | Add-Content $log -Encoding UTF8
while ((Get-Date) -lt $until) {
    $fg = [S147w.Win]::GetForegroundWindow()
    $fgPid = [uint32]0
    [void][S147w.Win]::GetWindowThreadProcessId($fg, [ref]$fgPid)
    $name = (Get-Process -Id $fgPid -ErrorAction SilentlyContinue).Name
    $vr = Get-Process vrserver -ErrorAction SilentlyContinue | Select-Object -First 1
    $style = if ($vr) { [S147w.Win]::Styles([uint32]$vr.Id) } else { 'no vrserver' }
    $cp = if (Get-Process CargoPlan.App -ErrorAction SilentlyContinue) { 'cargoplan running' } else { 'no cargoplan' }
    $line = "foreground $name ($fgPid) hwnd $fg | vrto3d $style | $cp"
    if ($line -ne $last) {
        "$(Get-Date -Format 'HH:mm:ss.fff') $line" | Add-Content $log -Encoding UTF8
        $last = $line
    }
    Start-Sleep -Milliseconds 500
}
"=== watch end $(Get-Date -Format 'HH:mm:ss.fff')" | Add-Content $log -Encoding UTF8


<#
S14.7 spike helper for Martin (PowerShell 5.1 and 7). Outside the repo; results go into TASKS.md.
Build in spike\ = spike/s14-7-wgc b04f01b (Release): SetOverlayTexture with ColorSpace Gamma (default), IsPremultiplied on. Never touches the real profile: every run has its own --data-dir.

  .\s147.ps1 -G2 [-Rounds 5]   Frame time over the game: hull_c / vr (PrintWindow) / vr (WGC) alternating, 30 s each,
                               --over-game, median, rule E1. SC in front, SteamVR with the headset on, no CargoPlan running.
  .\s147.ps1 -Look             Overlay with the WGC feed (double buffer) on data-vr (copy of your profile, holo 6 %).
  .\s147.ps1 -Look -Single     Same, one overlay instead of the flip (does it flicker?).
  .\s147.ps1 -Look -PrintWindow  Same overlay with today's PrintWindow feed, for the comparison.
  .\s147.ps1 -Look -Color Linear  WGC feed with ColorSpace Gamma (default), Auto or Linear in Texture_t (comparison).
  .\s147.ps1 -Look -Keep       WGC feed; turning VR off in Settings keeps the SteamVR connection (G7 variant c).
  .\s147.ps1 -Look -Exit wait:250  VR off / close: overlays destroyed, 250 ms wait, then VR_Shutdown (G7).
  .\s147.ps1 -Look -Exit reinit    VR off / close: VR_Shutdown, VR_Init, VR_Shutdown at once (G7).
  .\s147.ps1 -Watch            Logs the foreground window and VRto3D's window style every 500 ms for 4 min (hidden,
                               no focus) to watch-fg.log; start it before -Look.
  .\s147.ps1 -VrLog            The VRto3D lines since the last -Look (AppName, profile, Unload, paused, recenter).
#>
param(
    [switch]$G2,
    [int]$Rounds = 5,
    [switch]$Look,
    [switch]$Single,
    [switch]$PrintWindow,
    [switch]$Keep,
    [ValidateSet('Gamma', 'Auto', 'Linear')][string]$Color = 'Gamma',
    [switch]$VrLog,
    [switch]$Watch,
    [string]$Exit
)

$ErrorActionPreference = 'Stop'
$run = $PSScriptRoot
$exe = Join-Path $run 'spike\CargoPlan.App.exe'
$vrto3d = Join-Path ${env:ProgramFiles(x86)} 'Steam\logs\vrto3d.txt'
$mark = Join-Path $run 'vrlog.mark'
$inv = [Globalization.CultureInfo]::InvariantCulture

function Assert-NoCargoPlan {
    $running = Get-Process -Name 'CargoPlan.App' -ErrorAction SilentlyContinue
    if ($running) { throw "CargoPlan is running (PID $($running.Id -join ', ')). Close it first." }
}

function Clear-Switches { Get-ChildItem Env:CARGOPLAN_S147_* -ErrorAction SilentlyContinue | ForEach-Object { Remove-Item "Env:$($_.Name)" } }

function Get-Median([double[]]$values) {
    $sorted = $values | Sort-Object
    $n = $sorted.Count
    if ($n % 2 -eq 1) { return $sorted[($n - 1) / 2] }
    return ($sorted[$n / 2 - 1] + $sorted[$n / 2]) / 2
}

if ($G2) {
    Assert-NoCargoPlan
    $log = Join-Path $run 'spike\measure-frames.log'
    $data = Join-Path $run 'data-measure'
    $results = [ordered]@{ hull_c = @(); vr_printwindow = @(); vr_wgc = @() }
    for ($r = 1; $r -le $Rounds; $r++) {
        foreach ($name in @($results.Keys)) {
            Clear-Switches
            $target = if ($name -eq 'hull_c') { 'hull_c' } else { 'vr' }
            if ($name -eq 'vr_wgc') { $env:CARGOPLAN_S147_CAPTURE = 'wgc' }
            $before = if (Test-Path $log) { @(Get-Content $log).Count } else { 0 }
            Write-Host ("round {0}/{1} {2} ..." -f $r, $Rounds, $name)
            $p = Start-Process $exe -ArgumentList '--measure-frames', $target, '--over-game', '--data-dir', "`"$data`"" -Wait -PassThru
            $line = @(Get-Content $log) | Select-Object -Skip $before | Select-Object -Last 1
            if ($p.ExitCode -ne 0 -or $line -notmatch 'late ([\d.]+) %, fps ([\d.]+)') { throw "round $r $name invalid (exit $($p.ExitCode)): $line" }
            $results[$name] += , @([double]::Parse($Matches[1], $inv), [double]::Parse($Matches[2], $inv))
            Write-Host ("  late {0:0.0} %, fps {1:0.0}" -f $results[$name][-1][0], $results[$name][-1][1])
        }
    }
    Clear-Switches
    Write-Host ''
    $base = Get-Median ($results.hull_c | ForEach-Object { $_[0] })
    foreach ($name in $results.Keys) {
        $m = Get-Median ($results[$name] | ForEach-Object { $_[0] })
        $fps = $results[$name] | ForEach-Object { $_[1] } | Measure-Object -Minimum -Maximum
        Write-Host ("{0,-15} late: {1} -> median {2:0.0} %, fps {3:0.0}-{4:0.0}, delta {5:+0.0;-0.0} pp" -f $name, (($results[$name] | ForEach-Object { '{0:0.0}' -f $_[0] }) -join ' / '), $m, $fps.Minimum, $fps.Maximum, ($m - $base))
    }
    Write-Host 'Rule E1 (T14.5): <= +2 pp passed, +2..+4 known issue, > +4 failed.'
    return
}

if ($Look) {
    Assert-NoCargoPlan
    Clear-Switches
    if (-not $PrintWindow) { $env:CARGOPLAN_S147_CAPTURE = 'wgc' }
    if ($Single) { $env:CARGOPLAN_S147_SINGLE = '1' }
    if ($Keep) { $env:CARGOPLAN_S147_KEEP = '1' }
    $env:CARGOPLAN_S147_COLORSPACE = $Color.ToLowerInvariant()
    if ($Exit) { $env:CARGOPLAN_S147_EXIT = $Exit }
    (@(Get-Content $vrto3d -ErrorAction SilentlyContinue).Count) | Set-Content $mark
    Write-Host ("started {0:HH:mm:ss}: {1}" -f (Get-Date), $(if ($PrintWindow) { 'PrintWindow feed' } else { "WGC feed single=$([bool]$Single) keep=$([bool]$Keep) colour space $Color exit $(if ($Exit) { $Exit } else { 'as today' })" }))
    Start-Process $exe -ArgumentList '--data-dir', "`"$(Join-Path $run 'data-vr')`""
    Clear-Switches
    return
}

if ($Watch) {
    Start-Process powershell -WindowStyle Hidden -ArgumentList '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "`"$(Join-Path $run 'watch-fg.ps1')`""
    Write-Host ('watch started {0:HH:mm:ss}, 4 min, log: watch-fg.log' -f (Get-Date))
    return
}

if ($VrLog) {
    $skip = if (Test-Path $mark) { [int](Get-Content $mark) } else { 0 }
    Get-Content (Join-Path $run 'data-vr\cargoplan.log') -Encoding UTF8 | Select-String 'S14.7: overlay' | Select-Object -Last 2 | ForEach-Object { $_.Line }
    Get-Content $vrto3d -Encoding UTF8 | Select-Object -Skip $skip |
        Select-String 'AppName|profile|Profile|Unload|paused|resumed|Recenter|ignored: name=.<unknown' | ForEach-Object { $_.Line }
    return
}

Get-Help $PSCommandPath -Detailed

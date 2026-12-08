# Measures the overlay's start (T13.9, K2): process start to the first frame, as the app logs it
# ("Start: overlay first frame N ms after the process start", T11.1). Each round starts every build once, in turn, so
# the builds share the machine's state (the start-time gates since T11.1 alternate the same way). Each start gets a
# fresh data folder: empty, or a copy of -DataTemplate (a player's folder: settings, plan.json, routes.json, ships\).
# The process ends as soon as the line is there.
#
# Usage: measure-first-frame.ps1 -Exe <CargoPlan.App.exe>[,<CargoPlan.App.exe>…] [-DataTemplate <folder>] [-Starts 3]
#        [-WorkFolder <folder>] [-Show <regex>] [-TimeoutSeconds 30]
#   -Exe: the app itself (a publish folder's CargoPlan.App.exe, or current\CargoPlan.App.exe of a portable ZIP), not the
#         Velopack stub: the stub starts a second process, and the log measures from that one's start.
#   -Show: log lines to print per start besides the first frame (default: the hauling and routes lines with a time).
# Rules (TASKS.md, Lehren): over the game (SC running and in front), three starts at least, the median counts; the first
# start of a series is listed apart as the cold one (the outliers over 1 s of v0.9.0 and v0.9.1 were first starts).
# Runs in Windows PowerShell 5.1 and PowerShell 7. Exit 0 = every start logged its first frame, 1 = not.

[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string[]]$Exe,
    [string]$DataTemplate,
    [ValidateRange(1, 100)]
    [int]$Starts = 3,
    [string]$WorkFolder,
    [string]$Show = '^\S+ (Hauling|Routes): .*\d+ ms',
    [ValidateRange(5, 600)]
    [int]$TimeoutSeconds = 30
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$firstFrame = 'Start: overlay first frame (\d+) ms after the process start'
if (-not $WorkFolder) { $WorkFolder = Join-Path ([System.IO.Path]::GetTempPath()) 'cargoplan-first-frame' }
$WorkFolder = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($WorkFolder)

$builds = @(foreach ($path in $Exe) {
    $full = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($path)
    if (-not (Test-Path -LiteralPath $full -PathType Leaf)) { throw "No such exe: $full" }
    # A portable ZIP's app lives in current\: the folder above names the build.
    $folder = Split-Path $full -Parent
    if ((Split-Path $folder -Leaf) -eq 'current') { $folder = Split-Path $folder -Parent }
    [pscustomobject]@{ Exe = $full; Name = Split-Path $folder -Leaf; Times = New-Object System.Collections.Generic.List[int] }
})
if ($DataTemplate -and -not (Test-Path -LiteralPath $DataTemplate -PathType Container)) { throw "No such data folder: $DataTemplate" }

function Get-Median([int[]]$values) {
    if ($values.Count -eq 0) { return $null }
    $sorted = @($values | Sort-Object)
    $middle = [int][math]::Floor($sorted.Count / 2)
    if ($sorted.Count % 2 -eq 1) { return $sorted[$middle] }
    return ($sorted[$middle - 1] + $sorted[$middle]) / 2
}

# One start: a fresh data folder, the app with --data-dir, wait for the first frame's line, end the process.
function Measure-Start($build, [int]$round) {
    $data = Join-Path $WorkFolder ('{0}-{1}' -f $round, [guid]::NewGuid().ToString('N').Substring(0, 8))
    New-Item -ItemType Directory -Path $data | Out-Null
    if ($DataTemplate) {
        # The player's files, without the old logs: the line searched for must be this start's.
        Get-ChildItem -LiteralPath $DataTemplate -Force |
            Where-Object { $_.Name -notlike 'cargoplan.log*' } |
            ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination $data -Recurse -Force }
    }

    $log = Join-Path $data 'cargoplan.log'
    $process = Start-Process -FilePath $build.Exe -ArgumentList @('--data-dir', "`"$data`"") -PassThru
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    $ms = $null
    try {
        while ((Get-Date) -lt $deadline -and $null -eq $ms) {
            Start-Sleep -Milliseconds 100
            if ($process.HasExited) { break }
            if (Test-Path -LiteralPath $log) {
                $hit = Select-String -LiteralPath $log -Pattern $firstFrame | Select-Object -First 1
                if ($hit) { $ms = [int]$hit.Matches[0].Groups[1].Value }
            }
        }
    }
    finally {
        if (-not $process.HasExited) {
            Stop-Process -Id $process.Id -Force
            $process.WaitForExit()
        }
    }

    $lines = @()
    if (Test-Path -LiteralPath $log) {
        $lines = @(Select-String -LiteralPath $log -Pattern $Show | ForEach-Object { $_.Line })
    }
    return [pscustomobject]@{ Ms = $ms; Lines = $lines; Data = $data }
}

New-Item -ItemType Directory -Path $WorkFolder -Force | Out-Null
$failed = $false
for ($round = 1; $round -le $Starts; $round++) {
    foreach ($build in $builds) {
        $result = Measure-Start $build $round
        if ($null -eq $result.Ms) {
            $failed = $true
            Write-Output ('{0} round {1}: no first frame within {2} s (data {3})' -f $build.Name, $round, $TimeoutSeconds, $result.Data)
            continue
        }

        $build.Times.Add($result.Ms)
        Write-Output ('{0} round {1}: {2} ms' -f $build.Name, $round, $result.Ms)
        foreach ($line in $result.Lines) { Write-Output ('    {0}' -f $line) }
    }
}

Write-Output ''
Write-Output 'build | starts | cold (first) | median | median without the first'
foreach ($build in $builds) {
    $times = @($build.Times)
    $cold = if ($times.Count -gt 0) { $times[0] } else { '-' }
    $warm = if ($times.Count -gt 1) { Get-Median ($times | Select-Object -Skip 1) } else { '-' }
    Write-Output ('{0} | {1} | {2} | {3} | {4}' -f $build.Name, ($times -join ', '), $cold, (Get-Median $times), $warm)
}

if ($failed) { exit 1 }
exit 0

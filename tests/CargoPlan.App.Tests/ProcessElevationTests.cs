using System.Diagnostics;
using CargoPlan.App.Hotkeys;
using CargoPlan.App.Win32;

namespace CargoPlan.App.Tests;

/// <summary>
/// The read-only token query of K18 (D134) against real processes: an answer for our own, none for a process that can't
/// be opened, never an exception. An ended process may still be opened while someone holds a handle to it, so whether the
/// game has ended is <see cref="ElevationCheck.IsRunning"/>'s question, not the token's (E3).
/// </summary>
public sealed class ProcessElevationTests
{
    [Fact]
    public void The_own_process_has_an_answer()
    {
        NativeMethods.IsProcessElevated(Environment.ProcessId).Should().NotBeNull();
    }

    [Fact]
    public void A_process_id_nobody_has_is_unknown()
    {
        // Process ids are multiples of 4 well below this one.
        NativeMethods.IsProcessElevated(int.MaxValue - 3).Should().BeNull();
    }

    [Fact]
    public void A_process_that_ended_doesnt_run_and_one_that_runs_does()
    {
        int pid;
        using (var process = Process.Start(new ProcessStartInfo("cmd.exe", "/c exit") { CreateNoWindow = true, UseShellExecute = false })!)
        {
            process.WaitForExit();
            pid = process.Id;
        }

        ElevationCheck.IsRunning(pid).Should().BeFalse();
        ElevationCheck.IsRunning(Environment.ProcessId).Should().BeTrue();
    }

    [Fact]
    public void The_idle_process_cant_be_opened_and_is_unknown()
    {
        NativeMethods.IsProcessElevated(0).Should().BeNull();
    }
}

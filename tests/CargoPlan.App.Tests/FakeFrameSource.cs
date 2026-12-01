using System.Collections.Concurrent;
using CargoPlan.App.Vr;

namespace CargoPlan.App.Tests;

/// <summary>
/// The window capture without a window (T14.7a): <see cref="Arrive"/> is a frame that WGC delivered; <see cref="Poll"/>
/// keeps the newest, as the free-threaded pool does when drained. Every call is recorded with its thread. A commit hands
/// out the handles 101, 102, … as our texture.
/// </summary>
internal sealed class FakeFrameSource : IVrFrameSource
{
    private readonly ConcurrentQueue<VrFrameSize> _arrivals = new();
    private int _arrived;
    private VrFrameSize? _pending;

    public int Arrived => Volatile.Read(ref _arrived);

    public string Description => "fake";

    /// <summary>Thrown by the next commits, like a removed device.</summary>
    public Exception? CommitThrows { get; set; }

    /// <summary>Every frame copied for SteamVR, with its handle, in order.</summary>
    public ConcurrentQueue<(VrFrameSize Size, nint Texture)> Commits { get; } = new();

    public int Drops { get; private set; }

    public bool Disposed { get; private set; }

    /// <summary>The threads of every call, Dispose included.</summary>
    public ConcurrentQueue<int> Threads { get; } = new();

    public void Arrive(int width, int height)
    {
        _arrivals.Enqueue(new VrFrameSize(width, height));
        Interlocked.Increment(ref _arrived);
    }

    public VrFrameSize? Poll()
    {
        Record();
        while (_arrivals.TryDequeue(out var size))
        {
            _pending = size;
        }

        return _pending;
    }

    public nint Commit()
    {
        Record();
        var size = _pending ?? throw new InvalidOperationException("no frame waiting");
        _pending = null;
        if (CommitThrows is { } error)
        {
            throw error;
        }

        var texture = (nint)(101 + Commits.Count);
        Commits.Enqueue((size, texture));
        return texture;
    }

    public void Drop()
    {
        Record();
        _pending = null;
        Drops++;
    }

    public void Dispose()
    {
        Record();
        Disposed = true;
    }

    private void Record() => Threads.Enqueue(Environment.CurrentManagedThreadId);
}

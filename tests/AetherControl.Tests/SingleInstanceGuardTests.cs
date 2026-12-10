using System.Diagnostics;
using AetherControl.Services.Infrastructure;

namespace AetherControl.Tests;

public sealed class SingleInstanceGuardTests
{
    private static string UniqueName() => $@"Local\AetherControl.Tests.SingleInstance.{Guid.NewGuid():N}";

    [Fact]
    public void FirstGuard_IsFirstInstance()
    {
        using var guard = new SingleInstanceGuard(UniqueName());

        Assert.True(guard.IsFirstInstance);
    }

    [Fact]
    public void DifferentNames_AreIndependent()
    {
        using var first = new SingleInstanceGuard(UniqueName());
        using var second = new SingleInstanceGuard(UniqueName());

        Assert.True(first.IsFirstInstance);
        Assert.True(second.IsFirstInstance);
    }

    [Fact]
    public async Task SameName_SecondHolderOnAnotherThread_IsNotFirst()
    {
        // NOTE: the second holder must be a different thread — a Mutex is reentrant, so the same
        // thread acquiring twice always succeeds. Cross-thread is the real second-process shape.
        // Async + await (not GetAwaiter().GetResult()) — xUnit1031: blocking can deadlock a test host.
        var name = UniqueName();
        using var first = new SingleInstanceGuard(name);
        Assert.True(first.IsFirstInstance);

        var secondIsFirst = await Task.Run(() =>
        {
            using var second = new SingleInstanceGuard(name);
            return second.IsFirstInstance;
        });

        Assert.False(secondIsFirst);
    }

    [Fact]
    public void AbandonedByDeadOwner_IsAcquirable()
    {
        // A crashed previous instance must never wedge startup: the OS marks the mutex abandoned
        // on owner death, and the guard treats that as acquirable.
        var name = UniqueName();

        // Keep a handle open on this thread for the whole test. The named kernel object must
        // survive the holder thread's exit for its abandoned state to be observable; the old
        // version created the Mutex on the holder thread and left its handle to the finalizer.
        // The holder still acquires on its own thread and exits without releasing — that is what
        // abandons the mutex.
        using var holderMutex = new Mutex(false, name);
        using var acquired = new ManualResetEventSlim();
        var holder = new Thread(() =>
        {
            holderMutex.WaitOne();
            acquired.Set();
            // Deliberately no release — thread exit leaves the mutex abandoned.
        })
        {
            IsBackground = true
        };

        holder.Start();
        Assert.True(acquired.Wait(TimeSpan.FromSeconds(10)), "The holder thread did not acquire the mutex.");
        Assert.True(holder.Join(TimeSpan.FromSeconds(10)), "The holder thread did not exit.");

        // SingleInstanceGuard uses Mutex.WaitOne(0). Windows can take a moment after the owning
        // thread exits to mark the mutex abandoned, so that first zero-timeout wait can still see
        // it as owned. Retry with a fresh guard until the state is visible; a dead owner must never
        // make the guard report a second instance. Stopwatch (not wall clock) bounds a real failure.
        var wait = Stopwatch.StartNew();
        while (true)
        {
            using var guard = new SingleInstanceGuard(name);
            if (guard.IsFirstInstance)
            {
                return;
            }

            Assert.True(wait.Elapsed < TimeSpan.FromSeconds(5), "The abandoned mutex was still reported as owned after 5 seconds.");
            Thread.Sleep(1);
        }
    }

    [Fact]
    public void AfterDispose_NameIsAcquirableAgain()
    {
        var name = UniqueName();
        using (var first = new SingleInstanceGuard(name))
        {
            Assert.True(first.IsFirstInstance);
        }

        using var again = new SingleInstanceGuard(name);
        Assert.True(again.IsFirstInstance);
    }
}

using AetherControl.Core.Lighting;
using AetherControl.Services.Hardware;
using HidSharp;
using Microsoft.Extensions.Logging;

namespace AetherControl.Services.Rgb;

/// <summary>A device that speaks Corsair's newer "Bragi" protocol. <paramref name="Target"/> is 0x08
/// for a wired device and 0x09 for the first device paired to a wireless receiver.</summary>
internal sealed record BragiModel(string Name, string Kind, byte Target, int LedCount);

/// <summary>
/// Wire format of Corsair's Bragi protocol (independent implementation; protocol facts as documented
/// by the ckb-next and OpenRGB projects). 65-byte reports on the vendor interface (usage page
/// 0xFF42): report id 0, target, command, arguments. Replies echo the command at byte 2 and carry a
/// status at byte 3, 0 meaning success.
/// <para>
/// Confirmed on the test rig with read-only queries (2026-12-22): asking for property 0x12 (product
/// id) returned 1BA4 from the K55 RGB PRO and 1B80 from the Dark Core RGB PRO behind its receiver.
/// </para>
/// </summary>
internal static class BragiPackets
{
    public const int ReportLength = 65;
    public const byte Set = 0x01, CloseHandle = 0x05, WriteData = 0x06, OpenHandle = 0x0D;
    public const byte HardwareMode = 0x01, SoftwareMode = 0x02;
    private const byte ModeProperty = 0x03, LightingHandle = 0x00, LightingResource = 0x01;

    // LED counts from ckb-next's led_bragi.c. The receiver has no LEDs itself: it relays to the mouse.
    public static readonly IReadOnlyDictionary<int, BragiModel> Models = new Dictionary<int, BragiModel>
    {
        [0x1BA4] = new("K55 RGB PRO", "Keyboard", 0x08, 6),
        [0x1B80] = new("Dark Core RGB PRO", "Mouse", 0x08, 12),
        [0x1B81] = new("Dark Core RGB PRO (wireless)", "Mouse", 0x09, 12),
        [0x1B7E] = new("Dark Core RGB PRO SE", "Mouse", 0x08, 12),
        [0x1B7F] = new("Dark Core RGB PRO SE (wireless)", "Mouse", 0x09, 12),
    };

    private static byte[] Report(byte target, params ReadOnlySpan<byte> body)
    {
        var report = new byte[ReportLength];
        report[1] = target;
        body.CopyTo(report.AsSpan(2));
        return report;
    }

    public static byte[] SetMode(byte target, byte mode) => Report(target, Set, ModeProperty, 0x00, mode);
    public static byte[] OpenLighting(byte target) => Report(target, OpenHandle, LightingHandle, LightingResource);
    public static byte[] CloseLighting(byte target) => Report(target, CloseHandle, 0x01, LightingHandle);

    /// <summary>One frame: every LED's red, then every green, then every blue.</summary>
    public static byte[] Colors(byte target, IReadOnlyList<(byte R, byte G, byte B)> leds)
    {
        var size = leds.Count * 3;
        if (size > ReportLength - 8)
        {
            throw new ArgumentException("Too many LEDs for a single report.", nameof(leds));
        }

        var report = Report(target, WriteData, LightingHandle, (byte)size);
        for (var i = 0; i < leds.Count; i++)
        {
            report[8 + i] = leds[i].R;
            report[8 + leds.Count + i] = leds[i].G;
            report[8 + leds.Count * 2 + i] = leds[i].B;
        }

        return report;
    }
}

/// <summary>
/// Keeps one Bragi device lit. These devices only show our colours while in "software mode" and drop
/// back to their stored lighting when the host goes quiet, so a colour is a session, not a single
/// write: it is re-sent every <see cref="KeepAlive"/>, and effects are drawn here frame by frame
/// (the protocol has no "run this effect" command).
/// </summary>
internal sealed class BragiSession(HidDevice device, BragiModel model, ILogger logger)
{
    private static readonly TimeSpan KeepAlive = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan FrameInterval = TimeSpan.FromMilliseconds(66);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

    private readonly SemaphoreSlim _gate = new(1, 1);
    private CancellationTokenSource? _stop;
    private Task _loop = Task.CompletedTask;
    private (byte R, byte G, byte B) _color = (255, 255, 255);

    // Replaced on every scan: Windows gives a re-plugged device a new path.
    public HidDevice Device { get; set; } = device;

    public Task SetColorAsync(byte r, byte g, byte b, int brightness)
    {
        var off = r == 0 && g == 0 && b == 0;
        if (!off)
        {
            _color = (r, g, b); // "Off" keeps the last real colour for an effect picked afterwards
        }

        return StartAsync(LightingEffects.Static, (r, g, b), brightness);
    }

    public Task SetEffectAsync(string effect, int brightness) => StartAsync(effect, _color, brightness);

    /// <summary>Sends the first frame before returning, so a failure reaches the caller, then keeps
    /// the lighting going in the background. After a failure it keeps trying: a sleeping wireless mouse
    /// answers nothing (seen on the test rig) and should still get its lighting when it wakes.</summary>
    private async Task StartAsync(string effect, (byte R, byte G, byte B) color, int brightness)
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            await StopLoopAsync().ConfigureAwait(false);
            byte[] Frame(double seconds) =>
                BragiPackets.Colors(model.Target, LightingEffects.Frame(effect, color, model.LedCount, seconds, brightness));

            HidStream? stream = null;
            Exception? failure = null;
            try
            {
                stream = await Task.Run(() => Begin(Frame(0))).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                failure = ex;
            }

            _stop = new CancellationTokenSource();
            var token = _stop.Token;
            var interval = LightingEffects.IsAnimated(effect) ? FrameInterval : KeepAlive;
            _loop = Task.Run(() => RunAsync(stream, Frame, interval, token), CancellationToken.None);
            if (failure is not null)
            {
                throw new IOException($"{failure.Message}. Aether Control will keep trying", failure);
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task RunAsync(HidStream? stream, Func<double, byte[]> frame, TimeSpan interval, CancellationToken ct)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var failing = stream is null;
        try
        {
            while (true)
            {
                await Task.Delay(failing ? RetryDelay : interval, ct).ConfigureAwait(false);
                try
                {
                    var next = frame(clock.Elapsed.TotalSeconds);
                    if (stream is null)
                    {
                        stream = Begin(next);
                    }
                    else
                    {
                        Send(stream, next);
                    }

                    failing = false;
                }
                catch (Exception ex)
                {
                    // A wireless mouse sleeps and a keyboard gets unplugged. Keep trying quietly, and
                    // log the first failure only: this runs for as long as the app does.
                    if (!failing)
                    {
                        logger.LogInformation("{Device} stopped answering, will keep trying: {Reason}", model.Name, ex.Message);
                    }

                    failing = true;
                    stream?.Dispose();
                    stream = null;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Replaced by newer lighting, or released.
        }
        finally
        {
            stream?.Dispose();
        }
    }

    private HidStream Begin(byte[] firstFrame)
    {
        var stream = Device.Open();
        try
        {
            stream.ReadTimeout = 300;
            stream.WriteTimeout = 1000;
            Send(stream, BragiPackets.SetMode(model.Target, BragiPackets.SoftwareMode));
            try
            {
                Send(stream, BragiPackets.OpenLighting(model.Target));
            }
            catch (IOException)
            {
                // Still open from an earlier session that ended without closing it.
                Exchange(stream, BragiPackets.CloseLighting(model.Target));
                Send(stream, BragiPackets.OpenLighting(model.Target));
            }

            Send(stream, firstFrame);
            return stream;
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    private static void Send(HidStream stream, byte[] report)
    {
        if (Exchange(stream, report) is var status and not 0)
        {
            throw new IOException($"the device refused command 0x{report[2]:X2} (status {status})");
        }
    }

    private static byte Exchange(HidStream stream, byte[] report)
    {
        stream.Write(report);
        try
        {
            // Key and button reports arrive on the same pipe; the reply is the one echoing our command.
            for (var i = 0; i < 16; i++)
            {
                var reply = stream.Read();
                if (reply.Length > 3 && reply[2] == report[2])
                {
                    return reply[3];
                }
            }
        }
        catch (TimeoutException)
        {
            // Reported below with a message that helps.
        }

        throw new IOException("the device did not answer. If it is wireless, move it to wake it");
    }

    private async Task StopLoopAsync()
    {
        _stop?.Cancel();
        await _loop.ConfigureAwait(false);
        _stop?.Dispose();
        _stop = null;
    }

    /// <summary>Gives the device back to its own firmware. Left in software mode it would keep our
    /// last colour and ignore its onboard functions until it was unplugged.</summary>
    public async Task ReleaseAsync()
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_stop is null)
            {
                return; // never lit by us
            }

            await StopLoopAsync().ConfigureAwait(false);
            if (SensorContenders.IsICueRunning())
            {
                return; // iCUE needs software mode too, and takes over by itself
            }

            await Task.Run(() =>
            {
                using var stream = Device.Open();
                stream.ReadTimeout = 300;
                Exchange(stream, BragiPackets.CloseLighting(model.Target));
                Exchange(stream, BragiPackets.SetMode(model.Target, BragiPackets.HardwareMode));
            }).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogInformation("Couldn't hand {Device} back to its own lighting: {Reason}", model.Name, ex.Message);
        }
        finally
        {
            _gate.Release();
        }
    }
}

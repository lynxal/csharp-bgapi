namespace CsharpBgapi;

/// <summary>
/// Configuration options for the CsharpBgapi library.
/// Bind from appsettings.json section "CsharpBgapi" or configure via <c>services.Configure&lt;CsharpBgapiOptions&gt;()</c>.
/// </summary>
public sealed class CsharpBgapiOptions
{
    /// <summary>Default baud rate for serial port communication.</summary>
    public int DefaultBaudRate { get; set; } = 115200;

    /// <summary>Serial port read timeout in milliseconds.</summary>
    public int SerialReadTimeoutMs { get; set; } = 1000;

    /// <summary>Serial port write timeout in milliseconds.</summary>
    public int SerialWriteTimeoutMs { get; set; } = 1000;

    /// <summary>
    /// Whether <c>Open</c> raises the port's control lines: DTR, and RTS when there is no hardware
    /// handshake. Turn it off for a port that has no modem lines, such as a Linux pseudo-terminal.
    /// </summary>
    /// <remarks>
    /// <c>Open</c> used to raise them unconditionally, so a pseudo-terminal could not be opened at
    /// all: on 2026-12-09 <c>BgapiDevice.Open</c> on a <c>socat</c> pty threw
    /// <c>IOException: Inappropriate ioctl for device</c> from <c>SerialStream.set_DtrEnable</c>.
    /// The lines are not skipped on failure instead, because a real port whose DTR cannot be
    /// raised would then open with nothing but a log line to say so.
    /// </remarks>
    public bool AssertControlLines { get; set; } = true;

    /// <summary>
    /// How long a partially received frame may wait for the rest of its payload before the receive
    /// path abandons it and resyncs. A frame that never completes means a payload byte was lost or
    /// the header's length bits are corrupt; keeping it would fold the next real frame's bytes into
    /// it.
    /// </summary>
    public int PartialFrameTimeoutMs { get; set; } = 500;

    /// <summary>Unused. The receive path buffers partial frames instead of retrying a blocking read.</summary>
    [Obsolete("No longer read. Use PartialFrameTimeoutMs to tune how long a partial frame is kept.")]
    public int ReadExactMaxRetries { get; set; } = 5;

    /// <summary>Default timeout in seconds for waiting for command responses.</summary>
    public double ResponseTimeoutSeconds { get; set; } = 2.0;

    /// <summary>Read timeout in milliseconds for the background reader loop.</summary>
    public int ReaderLoopReadTimeoutMs { get; set; } = 100;

    /// <summary>Timeout in seconds for stopping the reader thread.</summary>
    public double StopReaderTimeoutSeconds { get; set; } = 2.0;

    /// <summary>Default max time in seconds for WaitEvents when no maxTime is specified.</summary>
    public double WaitEventsDefaultMaxTimeSeconds { get; set; } = 10.0;

    /// <summary>
    /// How many events the queue retains for <c>WaitEvents</c> consumers that have not taken them
    /// yet. Beyond this the oldest unclaimed event is dropped and counted on
    /// <c>BgapiEventQueue.DroppedEventCount</c>. Waiters are woken as events arrive, so the bound
    /// only evicts events no consumer was waiting for.
    /// </summary>
    public int MaxQueuedEvents { get; set; } = 1024;

    /// <summary>Maximum number of outer retries in RetryUntilAsync.</summary>
    public int RetryMax { get; set; } = 5;

    /// <summary>Interval in seconds between outer retries.</summary>
    public double RetryIntervalSeconds { get; set; } = 1.0;

    /// <summary>Maximum number of command-level retries for transient errors.</summary>
    public int RetryCmdMax { get; set; } = 6;

    /// <summary>Interval in seconds between command-level retries.</summary>
    public double RetryCmdIntervalSeconds { get; set; } = 1.0;
}

namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public abstract class SentryStructuredLogger
{

	 SentryStructuredLogger() { }

	protected private abstract void CaptureLog(SentryLog log) { }

	internal static SentryStructuredLogger Create(IHub hub, SentryOptions options, ISystemClock clock) { }

	internal static SentryStructuredLogger Create(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval) { }

	protected private abstract void Flush() { }

}

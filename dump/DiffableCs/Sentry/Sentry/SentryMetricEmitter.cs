namespace Sentry;

public abstract class SentryMetricEmitter
{

	 SentryMetricEmitter() { }

	[NullableContext(1)]
	internal static SentryMetricEmitter Create(IHub hub, SentryOptions options, ISystemClock clock) { }

	[NullableContext(1)]
	internal static SentryMetricEmitter Create(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval) { }

	protected private abstract void Flush() { }

}

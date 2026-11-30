namespace Sentry.Internal;

internal sealed class DefaultSentryMetricEmitter : SentryMetricEmitter, IDisposable
{
	[Nullable(1)]
	private readonly IHub _hub; //Field offset: 0x10
	[Nullable(1)]
	private readonly SentryOptions _options; //Field offset: 0x18
	[Nullable(1)]
	private readonly ISystemClock _clock; //Field offset: 0x20
	[Nullable(1)]
	private readonly BatchProcessor<SentryMetric> _batchProcessor; //Field offset: 0x28

	[NullableContext(1)]
	internal DefaultSentryMetricEmitter(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval) { }

	public override void Dispose() { }

	protected private virtual void Flush() { }

}

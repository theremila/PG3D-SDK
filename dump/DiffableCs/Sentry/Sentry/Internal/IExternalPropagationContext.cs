namespace Sentry.Internal;

[NullableContext(1)]
internal interface IExternalPropagationContext
{

	public bool IsSampled
	{
		 get { } //Length: 0
	}

	public Nullable<SpanId> ParentSpanId
	{
		 get { } //Length: 0
	}

	public Nullable<SpanId> SpanId
	{
		 get { } //Length: 0
	}

	public Nullable<SentryId> TraceId
	{
		 get { } //Length: 0
	}

	public bool get_IsSampled() { }

	public Nullable<SpanId> get_ParentSpanId() { }

	public Nullable<SpanId> get_SpanId() { }

	public Nullable<SentryId> get_TraceId() { }

	public BaggageHeader GetBaggageHeader() { }

	public DynamicSamplingContext GetDynamicSamplingContext(SentryOptions options, IReplaySession replaySession) { }

	public IExternalPropagationContext Snapshot() { }

}

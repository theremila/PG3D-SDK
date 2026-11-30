namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class NoOpSpan : ISpan, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, IDisposable
{
	[CompilerGenerated]
	private static readonly ISpan <Instance>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Data
	{
		 get { } //Length: 78
	}

	[Nullable(2)]
	public override string Description
	{
		[NullableContext(2)]
		 get { } //Length: 3
		[NullableContext(2)]
		 set { } //Length: 3
	}

	public override Nullable<DateTimeOffset> EndTimestamp
	{
		 get { } //Length: 16
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Extra
	{
		 get { } //Length: 78
	}

	public override bool IsFinished
	{
		 get { } //Length: 3
	}

	public override Nullable<Boolean> IsSampled
	{
		 get { } //Length: 3
	}

	public override IReadOnlyDictionary<String, Measurement> Measurements
	{
		 get { } //Length: 78
	}

	public override string Operation
	{
		 get { } //Length: 18
	}

	public override Nullable<SpanId> ParentSpanId
	{
		 get { } //Length: 121
	}

	public override SpanId SpanId
	{
		 get { } //Length: 79
	}

	public override DateTimeOffset StartTimestamp
	{
		 get { } //Length: 10
	}

	public override Nullable<SpanStatus> Status
	{
		 get { } //Length: 3
	}

	public override IReadOnlyDictionary<String, String> Tags
	{
		 get { } //Length: 78
	}

	public override SentryId TraceId
	{
		 get { } //Length: 91
	}

	private static NoOpSpan() { }

	protected NoOpSpan() { }

	public override void Dispose() { }

	public override void Finish(SpanStatus status) { }

	public override void Finish() { }

	public override IReadOnlyDictionary<String, Object> get_Data() { }

	[NullableContext(2)]
	public override string get_Description() { }

	public override Nullable<DateTimeOffset> get_EndTimestamp() { }

	public override IReadOnlyDictionary<String, Object> get_Extra() { }

	public override bool get_IsFinished() { }

	public override Nullable<Boolean> get_IsSampled() { }

	public override IReadOnlyDictionary<String, Measurement> get_Measurements() { }

	public override string get_Operation() { }

	public override Nullable<SpanId> get_ParentSpanId() { }

	public override SpanId get_SpanId() { }

	public override DateTimeOffset get_StartTimestamp() { }

	public override Nullable<SpanStatus> get_Status() { }

	public override IReadOnlyDictionary<String, String> get_Tags() { }

	public override SentryId get_TraceId() { }

	public override SentryTraceHeader GetTraceHeader() { }

	[NullableContext(2)]
	public override void set_Description(string value) { }

	public override void SetExtra(string key, object value) { }

	public override void SetTag(string key, string value) { }

	public override ISpan StartChild(string operation) { }

}

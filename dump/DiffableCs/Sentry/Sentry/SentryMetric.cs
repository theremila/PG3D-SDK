namespace Sentry;

[DebuggerDisplay("SentryMetric \\{ Type = {Type}, Name = '{Name}', Value = {Value} \\}")]
[Nullable(0)]
[NullableContext(1)]
public abstract class SentryMetric
{
	[CompilerGenerated]
	private readonly DateTimeOffset <Timestamp>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SentryId <TraceId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SentryMetricType <Type>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Nullable<SpanId> <SpanId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <Unit>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly SentryAttributes <Attributes>k__BackingField; //Field offset: 0x58

	internal SentryAttributes Attributes
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<SpanId> SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public DateTimeOffset Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryMetricType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Nullable(2)]
	public string Unit
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	internal SentryAttributes get_Attributes() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Nullable<SpanId> get_SpanId() { }

	[CompilerGenerated]
	public DateTimeOffset get_Timestamp() { }

	[CompilerGenerated]
	public SentryId get_TraceId() { }

	[CompilerGenerated]
	public SentryMetricType get_Type() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Unit() { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Timestamp(DateTimeOffset value) { }

	[CompilerGenerated]
	public void set_TraceId(SentryId value) { }

	[CompilerGenerated]
	public void set_Type(SentryMetricType value) { }

	abstract void WriteMetricValueTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

	internal void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

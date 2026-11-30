namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(1)]
internal sealed class StructuredLog : ISentryJsonSerializable
{
	private readonly SentryLog[] _items; //Field offset: 0x10

	public int Length
	{
		 get { } //Length: 26
	}

	public StructuredLog(SentryLog[] logs) { }

	public int get_Length() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

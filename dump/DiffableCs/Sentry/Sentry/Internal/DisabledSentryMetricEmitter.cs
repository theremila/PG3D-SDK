namespace Sentry.Internal;

internal sealed class DisabledSentryMetricEmitter : SentryMetricEmitter
{
	[CompilerGenerated]
	[Nullable(1)]
	private static readonly DisabledSentryMetricEmitter <Instance>k__BackingField; //Field offset: 0x0

	[Nullable(1)]
	internal static DisabledSentryMetricEmitter Instance
	{
		[CompilerGenerated]
		[NullableContext(1)]
		internal get { } //Length: 78
	}

	private static DisabledSentryMetricEmitter() { }

	internal DisabledSentryMetricEmitter() { }

	protected private virtual void Flush() { }

	[CompilerGenerated]
	[NullableContext(1)]
	internal static DisabledSentryMetricEmitter get_Instance() { }

}

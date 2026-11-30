namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SentryClientExtensions
{
	[CompilerGenerated]
	[Nullable(2)]
	private static SentryOptions <SentryOptionsForTestingOnly>k__BackingField; //Field offset: 0x0

	[Nullable(2)]
	internal static SentryOptions SentryOptionsForTestingOnly
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 54
	}

	[Extension]
	public static SentryId CaptureException(ISentryClient client, Exception ex) { }

	[Extension]
	[NullableContext(2)]
	public static SentryId CaptureFeedback(ISentryClient client, string message, string contactEmail = null, string name = null, string replayId = null, string url = null, Nullable<SentryId> associatedEventId = null, Scope scope = null, SentryHint hint = null) { }

	[Extension]
	public static SentryId CaptureFeedback(ISentryClient client, SentryFeedback feedback, Scope scope = null, SentryHint hint = null) { }

	[Extension]
	public static SentryId CaptureMessage(ISentryClient client, string message, SentryLevel level = 1) { }

	[Extension]
	public static void Flush(ISentryClient client) { }

	[Extension]
	public static void Flush(ISentryClient client, TimeSpan timeout) { }

	[Extension]
	public static Task FlushAsync(ISentryClient client) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal static SentryOptions get_SentryOptionsForTestingOnly() { }

	[Extension]
	internal static SentryOptions GetSentryOptions(ISentryClient clientOrHub) { }

}

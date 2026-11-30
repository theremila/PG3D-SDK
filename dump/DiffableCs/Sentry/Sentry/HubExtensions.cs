namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class HubExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 0, 0})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"breadcrumb", "hint"})]
		public static Action<Scope, ValueTuple`2<Breadcrumb, SentryHint>> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <AddBreadcrumb>b__7_0(Scope s, ValueTuple<Breadcrumb, SentryHint> arg) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public Scope current; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal void <GetScope>b__0(Scope scope) { }

	}


	[Extension]
	public static void AddBreadcrumb(IHub hub, string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	[NullableContext(2)]
	public static void AddBreadcrumb(IHub hub, ISystemClock clock, string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[Extension]
	public static void AddBreadcrumb(IHub hub, Breadcrumb breadcrumb, SentryHint hint = null) { }

	[Extension]
	public static SentryId CaptureException(IHub hub, Exception ex, Action<Scope> configureScope) { }

	[Extension]
	internal static SentryId CaptureExceptionInternal(IHub hub, Exception ex) { }

	[Extension]
	public static SentryId CaptureFeedback(IHub hub, SentryFeedback feedback, Action<Scope> configureScope, SentryHint hint = null) { }

	[Extension]
	public static SentryId CaptureMessage(IHub hub, string message, Action<Scope> configureScope, SentryLevel level = 1) { }

	[Extension]
	internal static Scope GetScope(IHub hub) { }

	[Extension]
	internal static void GetTraceIdAndSpanId(IHub hub, out SentryId traceId, out Nullable<SpanId>& spanId) { }

	[Extension]
	public static ITransactionTracer StartTransaction(IHub hub, ITransactionContext context) { }

	[Extension]
	public static ITransactionTracer StartTransaction(IHub hub, string name, string operation) { }

	[Extension]
	public static ITransactionTracer StartTransaction(IHub hub, string name, string operation, string description) { }

	[Extension]
	public static ITransactionTracer StartTransaction(IHub hub, string name, string operation, SentryTraceHeader traceHeader) { }

	[Extension]
	internal static ITransactionTracer StartTransaction(IHub hub, ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext, DynamicSamplingContext dynamicSamplingContext) { }

}

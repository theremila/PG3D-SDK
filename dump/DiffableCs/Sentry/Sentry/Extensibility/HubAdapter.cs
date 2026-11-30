namespace Sentry.Extensibility;

[DebuggerStepThrough]
[Nullable(0)]
[NullableContext(1)]
public sealed class HubAdapter : IHub, ISentryClient, ISentryScopeManager
{
	public static readonly HubAdapter Instance; //Field offset: 0x0

	public override bool IsEnabled
	{
		[DebuggerStepThrough]
		 get { } //Length: 64
	}

	public override SentryStructuredLogger Logger
	{
		[DebuggerStepThrough]
		 get { } //Length: 64
	}

	public override SentryMetricEmitter Metrics
	{
		[DebuggerStepThrough]
		 get { } //Length: 64
	}

	private static HubAdapter() { }

	private HubAdapter() { }

	[DebuggerStepThrough]
	public override void BindClient(ISentryClient client) { }

	[DebuggerStepThrough]
	public override void BindException(Exception exception, ISpan span) { }

	public override SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, Nullable<SentryId> sentryId = null, Nullable<TimeSpan> duration = null, Scope scope = null, Action<SentryMonitorOptions> monitorOptions = null) { }

	public override bool CaptureEnvelope(Envelope envelope) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public override SentryId CaptureEvent(SentryEvent evt, Scope scope, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope) { }

	public override SentryId CaptureEvent(SentryEvent evt, SentryHint hint, Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public override SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override void CaptureSession(SessionUpdate sessionUpdate) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override void CaptureTransaction(SentryTransaction transaction) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public override void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	[DebuggerStepThrough]
	public override void ConfigureScope(Action<Scope, TArg> configureScope, TArg arg) { }

	[DebuggerStepThrough]
	public override void ConfigureScope(Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	public override Task ConfigureScopeAsync(Func<Scope, TArg, Task> configureScope, TArg arg) { }

	[DebuggerStepThrough]
	public override Task ConfigureScopeAsync(Func<Scope, Task> configureScope) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null) { }

	[DebuggerStepThrough]
	public override void EndSession(SessionEndStatus status = 0) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override Task FlushAsync(TimeSpan timeout) { }

	[DebuggerStepThrough]
	public override bool get_IsEnabled() { }

	[DebuggerStepThrough]
	public override SentryStructuredLogger get_Logger() { }

	[DebuggerStepThrough]
	public override SentryMetricEmitter get_Metrics() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override BaggageHeader GetBaggage() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override ISpan GetSpan() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override SentryTraceHeader GetTraceHeader() { }

	[DebuggerStepThrough]
	public override void PauseSession() { }

	[DebuggerStepThrough]
	public override IDisposable PushScope(TState state) { }

	[DebuggerStepThrough]
	public override IDisposable PushScope() { }

	[DebuggerStepThrough]
	public override void ResumeSession() { }

	[DebuggerStepThrough]
	public override void SetTag(string key, string value) { }

	[DebuggerStepThrough]
	public override void StartSession() { }

	[DebuggerStepThrough]
	public override ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext) { }

	[DebuggerStepThrough]
	internal ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext, DynamicSamplingContext dynamicSamplingContext) { }

	[DebuggerStepThrough]
	public override void UnsetTag(string key) { }

}

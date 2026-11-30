namespace PuppeteerSharp;

[DebuggerDisplay("Page {Url}")]
internal class Page : IPage, IDisposable, IAsyncDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IJSHandle, Object> <>9__262_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal object <AddConsoleMessageAsync>b__262_1(IJSHandle i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public Target target; //Field offset: 0x10
		public Page <>4__this; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		internal void <.ctor>b__0(Task _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass191_0
	{
		public Page <>4__this; //Field offset: 0x10
		public Nullable<ScreenshotType> screenshotType; //Field offset: 0x18
		public ScreenshotOptions options; //Field offset: 0x20

		public <>c__DisplayClass191_0() { }

		internal Task<String> <ScreenshotBase64Async>b__0() { }

	}

	[CompilerGenerated]
	private struct <AddConsoleMessageAsync>d__262 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Page <>4__this; //Field offset: 0x20
		public IJSHandle[] values; //Field offset: 0x28
		public StackTrace stackTrace; //Field offset: 0x30
		public ConsoleType type; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Client_MessageReceived>d__250 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MessageEventArgs e; //Field offset: 0x28
		public Page <>4__this; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateAsync>d__237 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Page> <>t__builder; //Field offset: 0x8
		public CDPSession client; //Field offset: 0x20
		public Target target; //Field offset: 0x28
		public TaskQueue screenshotTaskQueue; //Field offset: 0x30
		public bool ignoreHTTPSErrors; //Field offset: 0x38
		public ViewPortOptions defaultViewPort; //Field offset: 0x40
		private Page <page>5__2; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GoAsync>d__242 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IResponse> <>t__builder; //Field offset: 0x8
		public Page <>4__this; //Field offset: 0x20
		public int delta; //Field offset: 0x28
		public NavigationOptions options; //Field offset: 0x30
		private Task<IResponse> <waitTask>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<PageGetNavigationHistoryResponse> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitializeAsync>d__241 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Page <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28
		private ConfiguredTaskAwaiter<JObject[]> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnBindingCalled>d__252 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public BindingCalledResponse e; //Field offset: 0x20
		public Page <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnFileChooserAsync>d__251 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Page <>4__this; //Field offset: 0x20
		public PageFileChooserOpenedResponse e; //Field offset: 0x28
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Frame> <>u__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter<IExecutionContext> <>u__3; //Field offset: 0x50
		private ConfiguredTaskAwaiter<IElementHandle> <>u__4; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnLogEntryAddedAsync>d__255 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogEntryAddedResponse e; //Field offset: 0x20
		public Page <>4__this; //Field offset: 0x28
		private RemoteObject[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PerformScreenshot>d__244 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public Page <>4__this; //Field offset: 0x20
		public ScreenshotOptions options; //Field offset: 0x28
		public ScreenshotType type; //Field offset: 0x30
		private Clip <clip>5__2; //Field offset: 0x38
		private PageCaptureScreenshotResponse <result>5__3; //Field offset: 0x40
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x48
		private ConfiguredTaskAwaiter<PageGetLayoutMetricsResponse> <>u__2; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__3; //Field offset: 0x68
		private ConfiguredTaskAwaiter<PageCaptureScreenshotResponse> <>u__4; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReloadAsync>d__208 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IResponse> <>t__builder; //Field offset: 0x8
		public Page <>4__this; //Field offset: 0x20
		public NavigationOptions options; //Field offset: 0x28
		private Task<IResponse> <navigationTask>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ScreenshotDataAsync>d__193 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		public Page <>4__this; //Field offset: 0x20
		public ScreenshotOptions options; //Field offset: 0x28
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetViewportAsync>d__184 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ViewPortOptions viewport; //Field offset: 0x20
		public Page <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<IResponse> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static readonly IEnumerable<String> SupportedMetrics; //Field offset: 0x0
	private static readonly Dictionary<String, Decimal> _unitToPixels; //Field offset: 0x8
	private readonly TaskQueue _screenshotTaskQueue; //Field offset: 0x10
	private readonly EmulationManager _emulationManager; //Field offset: 0x18
	private readonly ConcurrentDictionary<String, Delegate> _pageBindings; //Field offset: 0x20
	private readonly ConcurrentDictionary<String, Worker> _workers; //Field offset: 0x28
	private readonly ILogger _logger; //Field offset: 0x30
	private readonly TaskCompletionSource<Boolean> _closeCompletedTcs; //Field offset: 0x38
	private readonly TimeoutSettings _timeoutSettings; //Field offset: 0x40
	private readonly ConcurrentDictionary<Guid, TaskCompletionSource`1<FileChooser>> _fileChooserInterceptors; //Field offset: 0x48
	private PageGetLayoutMetricsResponse _burstModeMetrics; //Field offset: 0x50
	private bool _screenshotBurstModeOn; //Field offset: 0x58
	private ScreenshotOptions _screenshotBurstModeOptions; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler Load; //Field offset: 0x68
	[CompilerGenerated]
	private EventHandler<ErrorEventArgs> Error; //Field offset: 0x70
	[CompilerGenerated]
	private EventHandler<MetricEventArgs> Metrics; //Field offset: 0x78
	[CompilerGenerated]
	private EventHandler<DialogEventArgs> Dialog; //Field offset: 0x80
	[CompilerGenerated]
	private EventHandler DOMContentLoaded; //Field offset: 0x88
	[CompilerGenerated]
	private EventHandler<ConsoleEventArgs> Console; //Field offset: 0x90
	[CompilerGenerated]
	private EventHandler<FrameEventArgs> FrameAttached; //Field offset: 0x98
	[CompilerGenerated]
	private EventHandler<FrameEventArgs> FrameDetached; //Field offset: 0xA0
	[CompilerGenerated]
	private EventHandler<FrameEventArgs> FrameNavigated; //Field offset: 0xA8
	[CompilerGenerated]
	private EventHandler<ResponseCreatedEventArgs> Response; //Field offset: 0xB0
	[CompilerGenerated]
	private EventHandler<RequestEventArgs> Request; //Field offset: 0xB8
	[CompilerGenerated]
	private EventHandler<RequestEventArgs> RequestFinished; //Field offset: 0xC0
	[CompilerGenerated]
	private EventHandler<RequestEventArgs> RequestFailed; //Field offset: 0xC8
	[CompilerGenerated]
	private EventHandler<RequestEventArgs> RequestServedFromCache; //Field offset: 0xD0
	[CompilerGenerated]
	private EventHandler<PageErrorEventArgs> PageError; //Field offset: 0xD8
	[CompilerGenerated]
	private EventHandler<WorkerEventArgs> WorkerCreated; //Field offset: 0xE0
	[CompilerGenerated]
	private EventHandler<WorkerEventArgs> WorkerDestroyed; //Field offset: 0xE8
	[CompilerGenerated]
	private EventHandler Close; //Field offset: 0xF0
	[CompilerGenerated]
	private EventHandler<PopupEventArgs> Popup; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly CDPSession <Client>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly ITarget <Target>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IKeyboard <Keyboard>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly ITouchscreen <Touchscreen>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly ICoverage <Coverage>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly ITracing <Tracing>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IMouse <Mouse>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private ViewPortOptions <Viewport>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private bool <IsClosed>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly IAccessibility <Accessibility>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private bool <JavascriptEnabled>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private FrameManager <FrameManager>k__BackingField; //Field offset: 0x158

	public override event EventHandler<DialogEventArgs> Dialog
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public override event EventHandler<PopupEventArgs> Popup
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public override IBrowser Browser
	{
		 get { } //Length: 73
	}

	public CDPSession Client
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal FrameManager FrameManager
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal bool HasPopupEventListeners
	{
		internal get { } //Length: 96
	}

	private bool IsClosed
	{
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public override IKeyboard Keyboard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IFrame MainFrame
	{
		 get { } //Length: 33
	}

	public override IMouse Mouse
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private override ICDPSession PuppeteerSharp.IPage.Client
	{
		private get { } //Length: 8
	}

	public override ITarget Target
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Url
	{
		 get { } //Length: 88
	}

	public private override ViewPortOptions Viewport
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private static Page() { }

	private Page(CDPSession client, Target target, TaskQueue screenshotTaskQueue, bool ignoreHTTPSErrors) { }

	[CompilerGenerated]
	private Task <AddConsoleMessageAsync>b__262_0(IJSHandle v) { }

	[CompilerGenerated]
	private Task <CloseAsync>b__195_0(Task<JObject> task) { }

	[CompilerGenerated]
	private void <InitializeAsync>b__241_0(object _, FrameEventArgs e) { }

	[CompilerGenerated]
	private void <InitializeAsync>b__241_1(object _, FrameEventArgs e) { }

	[CompilerGenerated]
	private void <InitializeAsync>b__241_2(object _, FrameEventArgs e) { }

	[CompilerGenerated]
	private void <InitializeAsync>b__241_3(object _, RequestEventArgs e) { }

	[CompilerGenerated]
	private void <InitializeAsync>b__241_4(object _, RequestEventArgs e) { }

	[CompilerGenerated]
	private void <InitializeAsync>b__241_5(object _, ResponseCreatedEventArgs e) { }

	[CompilerGenerated]
	private void <InitializeAsync>b__241_6(object _, RequestEventArgs e) { }

	[CompilerGenerated]
	private void <InitializeAsync>b__241_7(object _, RequestEventArgs e) { }

	[CompilerGenerated]
	public override void add_Dialog(EventHandler<DialogEventArgs> value) { }

	[CompilerGenerated]
	public override void add_Popup(EventHandler<PopupEventArgs> value) { }

	[AsyncStateMachine(typeof(<AddConsoleMessageAsync>d__262))]
	private Task AddConsoleMessageAsync(ConsoleType type, IJSHandle[] values, StackTrace stackTrace) { }

	private Dictionary<String, Decimal> BuildMetricsObject(List<Metric> metrics) { }

	[AsyncStateMachine(typeof(<Client_MessageReceived>d__250))]
	private void Client_MessageReceived(object sender, MessageEventArgs e) { }

	public override Task CloseAsync(PageCloseOptions options = null) { }

	[AsyncStateMachine(typeof(<CreateAsync>d__237))]
	internal static Task<Page> CreateAsync(CDPSession client, Target target, bool ignoreHTTPSErrors, ViewPortOptions defaultViewPort, TaskQueue screenshotTaskQueue) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	public override ValueTask DisposeAsync() { }

	private void EmitMetrics(PerformanceMetricsResponse metrics) { }

	public override Task<T> EvaluateExpressionAsync(string script) { }

	public override IBrowser get_Browser() { }

	[CompilerGenerated]
	public CDPSession get_Client() { }

	[CompilerGenerated]
	internal FrameManager get_FrameManager() { }

	internal bool get_HasPopupEventListeners() { }

	[CompilerGenerated]
	public override IKeyboard get_Keyboard() { }

	public override IFrame get_MainFrame() { }

	[CompilerGenerated]
	public override IMouse get_Mouse() { }

	[CompilerGenerated]
	public override ITarget get_Target() { }

	public override string get_Url() { }

	[CompilerGenerated]
	public override ViewPortOptions get_Viewport() { }

	private string GetExceptionMessage(EvaluateExceptionResponseDetails exceptionDetails) { }

	[AsyncStateMachine(typeof(<GoAsync>d__242))]
	private Task<IResponse> GoAsync(int delta, NavigationOptions options) { }

	public override Task<IResponse> GoBackAsync(NavigationOptions options = null) { }

	public override Task<IResponse> GoForwardAsync(NavigationOptions options = null) { }

	public override Task<IResponse> GoToAsync(string url, NavigationOptions options) { }

	public override Task<IResponse> GoToAsync(string url, Nullable<Int32> timeout = null, WaitUntilNavigation[] waitUntil = null) { }

	private void HandleException(EvaluateExceptionResponseDetails exceptionDetails) { }

	[AsyncStateMachine(typeof(<InitializeAsync>d__241))]
	private Task InitializeAsync() { }

	private void OnAttachedToTarget(Target target, Target parentTarget) { }

	[AsyncStateMachine(typeof(<OnBindingCalled>d__252))]
	private Task OnBindingCalled(BindingCalledResponse e) { }

	private Task OnConsoleAPIAsync(PageConsoleResponse message) { }

	private void OnDetachedFromTarget(object sender, TargetChangedArgs e) { }

	private void OnDialog(PageJavascriptDialogOpeningResponse message) { }

	[AsyncStateMachine(typeof(<OnFileChooserAsync>d__251))]
	private Task OnFileChooserAsync(PageFileChooserOpenedResponse e) { }

	[AsyncStateMachine(typeof(<OnLogEntryAddedAsync>d__255))]
	private Task OnLogEntryAddedAsync(LogEntryAddedResponse e) { }

	internal void OnPopup(IPage popupPage) { }

	private void OnTargetCrashed() { }

	[AsyncStateMachine(typeof(<PerformScreenshot>d__244))]
	private Task<String> PerformScreenshot(ScreenshotType type, ScreenshotOptions options) { }

	private Clip ProcessClip(Clip clip) { }

	private override ICDPSession PuppeteerSharp.IPage.get_Client() { }

	public override Task<IResponse> ReloadAsync(Nullable<Int32> timeout = null, WaitUntilNavigation[] waitUntil = null) { }

	[AsyncStateMachine(typeof(<ReloadAsync>d__208))]
	public override Task<IResponse> ReloadAsync(NavigationOptions options) { }

	[CompilerGenerated]
	public override void remove_Dialog(EventHandler<DialogEventArgs> value) { }

	[CompilerGenerated]
	public override void remove_Popup(EventHandler<PopupEventArgs> value) { }

	private Task ResetBackgroundColorAndViewportAsync(ScreenshotOptions options) { }

	private Task ResetDefaultBackgroundColorAsync() { }

	public override Task<String> ScreenshotBase64Async(ScreenshotOptions options) { }

	[AsyncStateMachine(typeof(<ScreenshotDataAsync>d__193))]
	public override Task<Byte[]> ScreenshotDataAsync(ScreenshotOptions options) { }

	[CompilerGenerated]
	private void set_FrameManager(FrameManager value) { }

	[CompilerGenerated]
	private void set_IsClosed(bool value) { }

	[CompilerGenerated]
	private void set_Viewport(ViewPortOptions value) { }

	private Task SetTransparentBackgroundColorAsync() { }

	public override Task SetUserAgentAsync(string userAgent, UserAgentMetadata userAgentData = null) { }

	[AsyncStateMachine(typeof(<SetViewportAsync>d__184))]
	public override Task SetViewportAsync(ViewPortOptions viewport) { }

	public override Task<IJSHandle> WaitForFunctionAsync(string script, WaitForFunctionOptions options = null, Object[] args) { }

	public override Task<IJSHandle> WaitForFunctionAsync(string script, Object[] args) { }

	public override Task<IResponse> WaitForNavigationAsync(NavigationOptions options = null) { }

}

namespace PuppeteerSharp;

internal class LifecycleWatcher : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<WaitUntilNavigation, String> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <.ctor>b__16_0(WaitUntilNavigation w) { }

	}

	private static readonly Dictionary<WaitUntilNavigation, String> _puppeteerToProtocolLifecycle; //Field offset: 0x0
	private static readonly WaitUntilNavigation[] _defaultWaitUntil; //Field offset: 0x8
	private readonly FrameManager _frameManager; //Field offset: 0x10
	private readonly Frame _frame; //Field offset: 0x18
	private readonly IEnumerable<String> _expectedLifecycle; //Field offset: 0x20
	private readonly int _timeout; //Field offset: 0x28
	private readonly string _initialLoaderId; //Field offset: 0x30
	private readonly TaskCompletionSource<Boolean> _newDocumentNavigationTaskWrapper; //Field offset: 0x38
	private readonly TaskCompletionSource<Boolean> _sameDocumentNavigationTaskWrapper; //Field offset: 0x40
	private readonly TaskCompletionSource<Boolean> _lifecycleTaskWrapper; //Field offset: 0x48
	private readonly TaskCompletionSource<Boolean> _terminationTaskWrapper; //Field offset: 0x50
	private readonly CancellationTokenSource _terminationCancellationToken; //Field offset: 0x58
	private IRequest _navigationRequest; //Field offset: 0x60
	private bool _hasSameDocumentNavigation; //Field offset: 0x68
	private bool _swapped; //Field offset: 0x69
	private bool _newDocumentNavigation; //Field offset: 0x6A

	public Response NavigationResponse
	{
		 get { } //Length: 145
	}

	public Task<Boolean> NewDocumentNavigationTask
	{
		 get { } //Length: 61
	}

	public Task<Boolean> SameDocumentNavigationTask
	{
		 get { } //Length: 61
	}

	public Task TimeoutOrTerminationTask
	{
		 get { } //Length: 161
	}

	private static LifecycleWatcher() { }

	public LifecycleWatcher(FrameManager frameManager, Frame frame, WaitUntilNavigation[] waitUntil, int timeout) { }

	private bool CheckLifecycle(Frame frame, IEnumerable<String> expectedLifecycle) { }

	private void CheckLifecycleComplete() { }

	public override void Dispose() { }

	private void FrameManager_FrameSwapped(object sender, FrameEventArgs e) { }

	private void FrameManager_LifecycleEvent(object sender, FrameEventArgs e) { }

	public Response get_NavigationResponse() { }

	public Task<Boolean> get_NewDocumentNavigationTask() { }

	public Task<Boolean> get_SameDocumentNavigationTask() { }

	public Task get_TimeoutOrTerminationTask() { }

	private void Navigated(object sender, FrameEventArgs e) { }

	private void NavigatedWithinDocument(object sender, FrameEventArgs e) { }

	private void OnClientDisconnected(object sender, EventArgs e) { }

	private void OnFrameDetached(object sender, FrameEventArgs e) { }

	private void OnRequest(object sender, RequestEventArgs e) { }

	private void Terminate(PuppeteerException ex) { }

}

namespace System.Net;

public class WebClient : Component
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AsyncCompletedEventArgs, Object> <>9__206_1; //Field offset: 0x8
		public static Action<WebClient, AsyncCompletedEventHandler> <>9__206_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal object <DownloadFileTaskAsync>b__206_1(AsyncCompletedEventArgs args) { }

		internal void <DownloadFileTaskAsync>b__206_2(WebClient webClient, AsyncCompletedEventHandler completion) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass206_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<Object> tcs; //Field offset: 0x18
		public AsyncCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass206_0() { }

		internal void <DownloadFileTaskAsync>b__0(object sender, AsyncCompletedEventArgs e) { }

	}

	[CompilerGenerated]
	private struct <DownloadBitsAsync>d__150 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public WebClient <>4__this; //Field offset: 0x28
		public WebRequest request; //Field offset: 0x30
		public Stream writeStream; //Field offset: 0x38
		public AsyncOperation asyncOp; //Field offset: 0x40
		public Action<Byte[], Exception, AsyncOperation> completionDelegate; //Field offset: 0x48
		private Exception <exception>5__2; //Field offset: 0x50
		private Byte[] <copyBuffer>5__3; //Field offset: 0x58
		private ConfiguredTaskAwaiter<WebResponse> <>u__1; //Field offset: 0x60
		private Stream <>7__wrap3; //Field offset: 0x70
		private Stream <readStream>5__5; //Field offset: 0x78
		private ConfiguredValueTaskAwaiter<Int32> <>u__2; //Field offset: 0x80
		private ConfiguredValueTaskAwaiter <>u__3; //Field offset: 0x90

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetWebResponseTaskAsync>d__112 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<WebResponse> <>t__builder; //Field offset: 0x8
		public WebRequest request; //Field offset: 0x20
		public WebClient <>4__this; //Field offset: 0x28
		private WebRequest <>7__wrap1; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class ProgressData
	{
		internal long BytesSent; //Field offset: 0x10
		internal long TotalBytesToSend; //Field offset: 0x18
		internal long BytesReceived; //Field offset: 0x20
		internal long TotalBytesToReceive; //Field offset: 0x28
		internal bool HasUploadPhase; //Field offset: 0x30

		public ProgressData() { }

		internal void Reset() { }

	}

	private static readonly Char[] s_parseContentTypeSeparators; //Field offset: 0x0
	private static readonly Encoding[] s_knownEncodings; //Field offset: 0x8
	private Uri _baseAddress; //Field offset: 0x28
	private ICredentials _credentials; //Field offset: 0x30
	private WebHeaderCollection _headers; //Field offset: 0x38
	private NameValueCollection _requestParameters; //Field offset: 0x40
	private WebResponse _webResponse; //Field offset: 0x48
	private WebRequest _webRequest; //Field offset: 0x50
	private Encoding _encoding; //Field offset: 0x58
	private string _method; //Field offset: 0x60
	private long _contentLength; //Field offset: 0x68
	private bool _initWebClientAsync; //Field offset: 0x70
	private bool _canceled; //Field offset: 0x71
	private ProgressData _progress; //Field offset: 0x78
	private IWebProxy _proxy; //Field offset: 0x80
	private bool _proxySet; //Field offset: 0x88
	private int _callNesting; //Field offset: 0x8C
	private AsyncOperation _asyncOp; //Field offset: 0x90
	private SendOrPostCallback _downloadDataOperationCompleted; //Field offset: 0x98
	private SendOrPostCallback _openReadOperationCompleted; //Field offset: 0xA0
	private SendOrPostCallback _openWriteOperationCompleted; //Field offset: 0xA8
	private SendOrPostCallback _downloadStringOperationCompleted; //Field offset: 0xB0
	private SendOrPostCallback _downloadFileOperationCompleted; //Field offset: 0xB8
	private SendOrPostCallback _uploadStringOperationCompleted; //Field offset: 0xC0
	private SendOrPostCallback _uploadDataOperationCompleted; //Field offset: 0xC8
	private SendOrPostCallback _uploadFileOperationCompleted; //Field offset: 0xD0
	private SendOrPostCallback _uploadValuesOperationCompleted; //Field offset: 0xD8
	private SendOrPostCallback _reportDownloadProgressChanged; //Field offset: 0xE0
	private SendOrPostCallback _reportUploadProgressChanged; //Field offset: 0xE8
	[CompilerGenerated]
	private DownloadStringCompletedEventHandler DownloadStringCompleted; //Field offset: 0xF0
	[CompilerGenerated]
	private DownloadDataCompletedEventHandler DownloadDataCompleted; //Field offset: 0xF8
	[CompilerGenerated]
	private AsyncCompletedEventHandler DownloadFileCompleted; //Field offset: 0x100
	[CompilerGenerated]
	private UploadStringCompletedEventHandler UploadStringCompleted; //Field offset: 0x108
	[CompilerGenerated]
	private UploadDataCompletedEventHandler UploadDataCompleted; //Field offset: 0x110
	[CompilerGenerated]
	private UploadFileCompletedEventHandler UploadFileCompleted; //Field offset: 0x118
	[CompilerGenerated]
	private UploadValuesCompletedEventHandler UploadValuesCompleted; //Field offset: 0x120
	[CompilerGenerated]
	private OpenReadCompletedEventHandler OpenReadCompleted; //Field offset: 0x128
	[CompilerGenerated]
	private OpenWriteCompletedEventHandler OpenWriteCompleted; //Field offset: 0x130
	[CompilerGenerated]
	private DownloadProgressChangedEventHandler DownloadProgressChanged; //Field offset: 0x138
	[CompilerGenerated]
	private UploadProgressChangedEventHandler UploadProgressChanged; //Field offset: 0x140
	[CompilerGenerated]
	private RequestCachePolicy <CachePolicy>k__BackingField; //Field offset: 0x148

	public event AsyncCompletedEventHandler DownloadFileCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event DownloadProgressChangedEventHandler DownloadProgressChanged
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public RequestCachePolicy CachePolicy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICredentials Credentials
	{
		 get { } //Length: 5
	}

	private static WebClient() { }

	public WebClient() { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_0(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_1(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_10(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_2(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_3(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_4(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_5(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_6(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_7(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_8(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_9(object arg) { }

	private static void AbortRequest(WebRequest request) { }

	[CompilerGenerated]
	public void add_DownloadFileCompleted(AsyncCompletedEventHandler value) { }

	[CompilerGenerated]
	public void add_DownloadProgressChanged(DownloadProgressChangedEventHandler value) { }

	private void CopyHeadersTo(WebRequest request) { }

	[AsyncStateMachine(typeof(<DownloadBitsAsync>d__150))]
	private void DownloadBitsAsync(WebRequest request, Stream writeStream, AsyncOperation asyncOp, Action<Byte[], Exception, AsyncOperation> completionDelegate) { }

	public void DownloadFileAsync(Uri address, string fileName, object userToken) { }

	private void DownloadFileAsyncCallback(Byte[] returnBytes, Exception exception, object state) { }

	public Task DownloadFileTaskAsync(string address, string fileName) { }

	public Task DownloadFileTaskAsync(Uri address, string fileName) { }

	private void EndOperation() { }

	[CompilerGenerated]
	public RequestCachePolicy get_CachePolicy() { }

	public ICredentials get_Credentials() { }

	private static Exception GetExceptionToPropagate(Exception e) { }

	private Uri GetUri(Uri address) { }

	private Uri GetUri(string address) { }

	protected override WebRequest GetWebRequest(Uri address) { }

	protected override WebResponse GetWebResponse(WebRequest request, IAsyncResult result) { }

	[AsyncStateMachine(typeof(<GetWebResponseTaskAsync>d__112))]
	private Task<WebResponse> GetWebResponseTaskAsync(WebRequest request) { }

	private void HandleCompletion(TaskCompletionSource<T> tcs, TAsyncCompletedEventArgs e, Func<TAsyncCompletedEventArgs, T> getResult, TCompletionDelegate handler, Action<WebClient, TCompletionDelegate> unregisterHandler) { }

	private void InvokeOperationCompleted(AsyncOperation asyncOp, SendOrPostCallback callback, AsyncCompletedEventArgs eventArgs) { }

	protected override void OnDownloadDataCompleted(DownloadDataCompletedEventArgs e) { }

	protected override void OnDownloadFileCompleted(AsyncCompletedEventArgs e) { }

	protected override void OnDownloadProgressChanged(DownloadProgressChangedEventArgs e) { }

	protected override void OnDownloadStringCompleted(DownloadStringCompletedEventArgs e) { }

	protected override void OnOpenReadCompleted(OpenReadCompletedEventArgs e) { }

	protected override void OnOpenWriteCompleted(OpenWriteCompletedEventArgs e) { }

	protected override void OnUploadDataCompleted(UploadDataCompletedEventArgs e) { }

	protected override void OnUploadFileCompleted(UploadFileCompletedEventArgs e) { }

	protected override void OnUploadProgressChanged(UploadProgressChangedEventArgs e) { }

	protected override void OnUploadStringCompleted(UploadStringCompletedEventArgs e) { }

	protected override void OnUploadValuesCompleted(UploadValuesCompletedEventArgs e) { }

	private void PostProgressChanged(AsyncOperation asyncOp, ProgressData progress) { }

	[CompilerGenerated]
	public void remove_DownloadFileCompleted(AsyncCompletedEventHandler value) { }

	[CompilerGenerated]
	public void remove_DownloadProgressChanged(DownloadProgressChangedEventHandler value) { }

	private AsyncOperation StartAsyncOperation(object userToken) { }

	private void StartOperation() { }

	private static void ThrowIfNull(object argument, string parameterName) { }

}

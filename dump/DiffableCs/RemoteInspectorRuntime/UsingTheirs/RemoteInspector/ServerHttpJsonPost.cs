namespace UsingTheirs.RemoteInspector;

public class ServerHttpJsonPost : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public Handler handler; //Field offset: 0x10
		public string jsonRequest; //Field offset: 0x18
		public ServerHttpJsonPost <>4__this; //Field offset: 0x20
		public HttpListenerResponse res; //Field offset: 0x28

		public <>c__DisplayClass14_0() { }

		internal void <HandleRequest>b__0() { }

	}

	internal sealed class Handler : MulticastDelegate
	{

		public Handler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string jsonRequest, ref Byte[] outBuf, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref Byte[] outBuf, IAsyncResult result) { }

		public override int Invoke(string jsonRequest, ref Byte[] outBuf) { }

	}

	public short listenPort; //Field offset: 0x20
	private Dictionary<String, Handler> handlers; //Field offset: 0x28
	private HttpListener httpListener; //Field offset: 0x30
	private Queue<Action> mainThreadJobs; //Field offset: 0x38
	private Byte[] _resBuf; //Field offset: 0x40

	public ServerHttpJsonPost() { }

	public void AddHandler(string urlPath, Handler handler) { }

	private void HandleError(HttpListenerRequest req, HttpListenerResponse res) { }

	private void HandleRequest(HttpListenerRequest req, HttpListenerResponse res, Handler handler) { }

	private void ListenerCallback(IAsyncResult result) { }

	private void OnDestroy() { }

	public void RemoveHandler(string urlPath) { }

	private void SendMainThreadJob(Action job) { }

	private void Start() { }

	private void TryRunAMainThreadJob() { }

	private void Update() { }

}

namespace BestHTTP;

internal sealed class HTTPConnection : ConnectionBase
{
	private TcpClient Client; //Field offset: 0x60
	private Stream Stream; //Field offset: 0x68
	private KeepAliveHeader KeepAlive; //Field offset: 0x70

	public virtual bool IsRemovable
	{
		 get { } //Length: 222
	}

	internal HTTPConnection(string serverAddress) { }

	[CompilerGenerated]
	private bool <Connect>b__7_0(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors errors) { }

	internal virtual void Abort(HTTPConnectionStates newState) { }

	private void Close() { }

	private void Connect() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual bool get_IsRemovable() { }

	private Uri GetRedirectUri(string location) { }

	private bool LoadFromCache(Uri uri) { }

	private bool Receive() { }

	protected virtual void ThreadFunc(object param) { }

	private bool TryLoadAllFromCache() { }

	private void TryStoreInCache() { }

}

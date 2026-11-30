namespace BestHTTP.PlatformSupport.TcpClient.General;

public class TcpClient : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public ManualResetEvent mre; //Field offset: 0x10

		public <>c__DisplayClass55_0() { }

		internal void <Connect>b__0(IAsyncResult res) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_0
	{
		public ManualResetEvent mre; //Field offset: 0x10

		public <>c__DisplayClass58_0() { }

		internal void <Connect>b__0(IAsyncResult res) { }

	}

	private enum Properties : uint
	{
		LingerState = 1,
		NoDelay = 2,
		ReceiveBufferSize = 4,
		ReceiveTimeout = 8,
		SendBufferSize = 16,
		SendTimeout = 32,
	}

	private NetworkStream stream; //Field offset: 0x10
	private bool active; //Field offset: 0x18
	private Socket client; //Field offset: 0x20
	private bool disposed; //Field offset: 0x28
	private Properties values; //Field offset: 0x2C
	private int recv_timeout; //Field offset: 0x30
	private int send_timeout; //Field offset: 0x34
	private int recv_buffer_size; //Field offset: 0x38
	private int send_buffer_size; //Field offset: 0x3C
	private LingerOption linger_state; //Field offset: 0x40
	private bool no_delay; //Field offset: 0x48
	[CompilerGenerated]
	private TimeSpan <ConnectTimeout>k__BackingField; //Field offset: 0x50

	protected bool Active
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public int Available
	{
		 get { } //Length: 29
	}

	public Socket Client
	{
		 get { } //Length: 5
		 set { } //Length: 46
	}

	public bool Connected
	{
		 get { } //Length: 27
	}

	public TimeSpan ConnectTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public bool ExclusiveAddressUse
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public LingerOption LingerState
	{
		 get { } //Length: 155
		 set { } //Length: 89
	}

	public bool NoDelay
	{
		 get { } //Length: 102
		 set { } //Length: 84
	}

	public int ReceiveBufferSize
	{
		 get { } //Length: 100
		 set { } //Length: 72
	}

	public int ReceiveTimeout
	{
		 get { } //Length: 100
		 set { } //Length: 72
	}

	public int SendBufferSize
	{
		 get { } //Length: 100
		 set { } //Length: 72
	}

	public int SendTimeout
	{
		 get { } //Length: 100
		 set { } //Length: 72
	}

	public TcpClient() { }

	public TcpClient(AddressFamily family) { }

	public TcpClient(IPEndPoint localEP) { }

	public TcpClient(string hostname, int port) { }

	public IAsyncResult BeginConnect(IPAddress address, int port, AsyncCallback requestCallback, object state) { }

	public IAsyncResult BeginConnect(IPAddress[] addresses, int port, AsyncCallback requestCallback, object state) { }

	public IAsyncResult BeginConnect(string host, int port, AsyncCallback requestCallback, object state) { }

	private void CheckDisposed() { }

	public void Close() { }

	public void Connect(IPAddress address, int port) { }

	public void Connect(IPEndPoint remoteEP) { }

	public void Connect(string hostname, int port) { }

	public void Connect(IPAddress[] ipAddresses, int port) { }

	protected override void Dispose(bool disposing) { }

	public void EndConnect(IAsyncResult asyncResult) { }

	protected virtual void Finalize() { }

	protected bool get_Active() { }

	public int get_Available() { }

	public Socket get_Client() { }

	public bool get_Connected() { }

	[CompilerGenerated]
	public TimeSpan get_ConnectTimeout() { }

	public bool get_ExclusiveAddressUse() { }

	public LingerOption get_LingerState() { }

	public bool get_NoDelay() { }

	public int get_ReceiveBufferSize() { }

	public int get_ReceiveTimeout() { }

	public int get_SendBufferSize() { }

	public int get_SendTimeout() { }

	public Stream GetStream() { }

	private void Init(AddressFamily family) { }

	public bool IsConnected() { }

	protected void set_Active(bool value) { }

	public void set_Client(Socket value) { }

	[CompilerGenerated]
	public void set_ConnectTimeout(TimeSpan value) { }

	public void set_ExclusiveAddressUse(bool value) { }

	public void set_LingerState(LingerOption value) { }

	public void set_NoDelay(bool value) { }

	public void set_ReceiveBufferSize(int value) { }

	public void set_ReceiveTimeout(int value) { }

	public void set_SendBufferSize(int value) { }

	public void set_SendTimeout(int value) { }

	private void SetOptions() { }

	internal void SetTcpClient(Socket s) { }

	private override void System.IDisposable.Dispose() { }

}

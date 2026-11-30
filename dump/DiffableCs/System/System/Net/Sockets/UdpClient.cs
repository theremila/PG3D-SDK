namespace System.Net.Sockets;

public class UdpClient : IDisposable
{
	private const int MaxUDPSize; //Field offset: 0x0
	private Socket m_ClientSocket; //Field offset: 0x10
	private bool m_Active; //Field offset: 0x18
	private Byte[] m_Buffer; //Field offset: 0x20
	private AddressFamily m_Family; //Field offset: 0x28
	private bool m_CleanedUp; //Field offset: 0x2C
	private bool m_IsBroadcast; //Field offset: 0x2D

	public Socket Client
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public bool EnableBroadcast
	{
		 set { } //Length: 30
	}

	public UdpClient() { }

	public UdpClient(AddressFamily family) { }

	public UdpClient(int port) { }

	public UdpClient(int port, AddressFamily family) { }

	public IAsyncResult BeginReceive(AsyncCallback requestCallback, object state) { }

	private void CheckForBroadcast(IPAddress ipAddress) { }

	public void Close() { }

	private void createClientSocket() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	public Byte[] EndReceive(IAsyncResult asyncResult, ref IPEndPoint remoteEP) { }

	private void FreeResources() { }

	public Socket get_Client() { }

	private static bool IsBroadcast(IPAddress address) { }

	public int Send(Byte[] dgram, int bytes, IPEndPoint endPoint) { }

	public void set_Client(Socket value) { }

	public void set_EnableBroadcast(bool value) { }

}

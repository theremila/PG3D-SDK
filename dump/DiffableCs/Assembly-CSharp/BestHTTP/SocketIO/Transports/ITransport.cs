namespace BestHTTP.SocketIO.Transports;

public interface ITransport
{

	public bool IsPollingInProgress
	{
		 get { } //Length: 0
	}

	public bool IsRequestInProgress
	{
		 get { } //Length: 0
	}

	public SocketManager Manager
	{
		 get { } //Length: 0
	}

	public TransportStates State
	{
		 get { } //Length: 0
	}

	public TransportTypes Type
	{
		 get { } //Length: 0
	}

	public void Close() { }

	public bool get_IsPollingInProgress() { }

	public bool get_IsRequestInProgress() { }

	public SocketManager get_Manager() { }

	public TransportStates get_State() { }

	public TransportTypes get_Type() { }

	public void Open() { }

	public void Poll() { }

	public void Send(Packet packet) { }

	public void Send(List<Packet> packets) { }

}

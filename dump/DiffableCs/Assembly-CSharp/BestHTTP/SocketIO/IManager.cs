namespace BestHTTP.SocketIO;

public interface IManager
{

	public void Close(bool removeSockets = true) { }

	public void EmitAll(string eventName, Object[] args) { }

	public void EmitError(SocketIOErrors errCode, string msg) { }

	public void EmitEvent(string eventName, Object[] args) { }

	public void EmitEvent(SocketIOEventTypes type, Object[] args) { }

	public void OnPacket(Packet packet) { }

	public bool OnTransportConnected(ITransport transport) { }

	public void OnTransportError(ITransport trans, string err) { }

	public void OnTransportProbed(ITransport trans) { }

	public void Remove(Socket socket) { }

	public void SendPacket(Packet packet) { }

	public void TryToReconnect() { }

}

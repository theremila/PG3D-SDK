namespace BestHTTP.SocketIO;

public interface ISocket
{

	public void Disconnect(bool remove) { }

	public void EmitError(SocketIOErrors errCode, string msg) { }

	public void EmitEvent(SocketIOEventTypes type, Object[] args) { }

	public void EmitEvent(string eventName, Object[] args) { }

	public void OnPacket(Packet packet) { }

	public void Open() { }

}

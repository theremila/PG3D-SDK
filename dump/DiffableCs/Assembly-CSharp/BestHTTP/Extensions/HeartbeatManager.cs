namespace BestHTTP.Extensions;

public sealed class HeartbeatManager
{
	private List<IHeartbeat> Heartbeats; //Field offset: 0x10
	private IHeartbeat[] UpdateArray; //Field offset: 0x18
	private DateTime LastUpdate; //Field offset: 0x20

	public HeartbeatManager() { }

	public void Subscribe(IHeartbeat heartbeat) { }

	public void Unsubscribe(IHeartbeat heartbeat) { }

	public void Update() { }

}

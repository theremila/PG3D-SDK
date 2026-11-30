//Type is in global namespace

public class ConnectAndJoinRandom : MonoBehaviour
{
	public bool AutoConnect; //Field offset: 0x28
	public byte Version; //Field offset: 0x29
	private bool 丐业丆与丒下丛与丂; //Field offset: 0x2A

	public ConnectAndJoinRandom() { }

	public override void OnConnectedToMaster() { }

	public override void OnFailedToConnectToPhoton(DisconnectCause 下丕丕下丕丌丑丂丝) { }

	public override void OnJoinedLobby() { }

	public void OnJoinedRoom() { }

	public override void OnPhotonRandomJoinFailed() { }

	public override void Start() { }

	public override void Update() { }

}

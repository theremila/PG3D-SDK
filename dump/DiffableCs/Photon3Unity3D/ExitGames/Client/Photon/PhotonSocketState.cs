namespace ExitGames.Client.Photon;

public enum PhotonSocketState : int
{
	Disconnected = 0,
	Connecting = 1,
	Connected = 2,
	Disconnecting = 3,
}

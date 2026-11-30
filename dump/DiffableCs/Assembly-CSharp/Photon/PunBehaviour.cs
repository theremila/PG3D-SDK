namespace Photon;

public class PunBehaviour : MonoBehaviour, 丗丞丁丘专丁丙丞丝
{

	public PunBehaviour() { }

	public override void OnConnectedToMaster() { }

	public override void OnConnectedToPhoton() { }

	public override void OnConnectionFail(DisconnectCause cause) { }

	public override void OnCreatedRoom() { }

	public override void OnCustomAuthenticationFailed(string debugMessage) { }

	public override void OnCustomAuthenticationResponse(Dictionary<String, Object> data) { }

	public override void OnDisconnectedFromPhoton() { }

	public override void OnFailedToConnectToPhoton(DisconnectCause cause) { }

	public override void OnJoinedLobby() { }

	public override void OnJoinedRoom() { }

	public override void OnLeftLobby() { }

	public override void OnLeftRoom() { }

	public override void OnLobbyStatisticsUpdate() { }

	public override void OnMasterClientSwitched(丆与丘万丌丒丒丌丁 newMasterClient) { }

	public override void OnOwnershipRequest(Object[] viewAndPlayer) { }

	public override void OnOwnershipTransfered(Object[] viewAndPlayers) { }

	public override void OnPhotonCreateRoomFailed(Object[] codeAndMsg) { }

	public override void OnPhotonCustomRoomPropertiesChanged(Hashtable propertiesThatChanged) { }

	public override void OnPhotonInstantiate(丙专三丏丌丒业一且 info) { }

	public override void OnPhotonJoinRoomFailed(Object[] codeAndMsg) { }

	public override void OnPhotonMaxCccuReached() { }

	public override void OnPhotonPlayerActivityChanged(丆与丘万丌丒丒丌丁 otherPlayer) { }

	public override void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 newPlayer) { }

	public override void OnPhotonPlayerDisconnected(丆与丘万丌丒丒丌丁 otherPlayer) { }

	public override void OnPhotonPlayerPropertiesChanged(Object[] playerAndUpdatedProps) { }

	public override void OnPhotonRandomJoinFailed(Object[] codeAndMsg) { }

	public override void OnReceivedRoomListUpdate() { }

	public override void OnUpdatedFriendList() { }

	public override void OnWebRpcResponse(OperationResponse response) { }

}

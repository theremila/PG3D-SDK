namespace ExitGames.Client.Photon;

internal class TPeer : PeerBase
{
	internal static readonly Byte[] tcpFramedMessageHead; //Field offset: 0x0
	internal static readonly Byte[] tcpMsgHead; //Field offset: 0x8
	private Queue<Byte[]> incomingList; //Field offset: 0x128
	internal List<Byte[]> outgoingStream; //Field offset: 0x130
	private int lastPingResult; //Field offset: 0x138
	private Byte[] pingRequest; //Field offset: 0x140
	internal Byte[] messageHeader; //Field offset: 0x148
	protected private bool DoFraming; //Field offset: 0x150

	private static TPeer() { }

	internal TPeer() { }

	internal virtual bool Connect(string serverAddress, string appID, object customData = null) { }

	internal virtual void Disconnect() { }

	internal virtual bool DispatchIncomingCommands() { }

	private void EnqueueInit(Byte[] data) { }

	internal bool EnqueueMessageAsPayload(bool sendReliable, Byte[] opMessage, byte channelId) { }

	internal virtual bool EnqueueOperation(Dictionary<Byte, Object> parameters, byte opCode, bool sendReliable, byte channelId, bool encrypt, EgMessageType messageType) { }

	internal virtual void FetchServerTimestamp() { }

	internal virtual void InitPeerBase() { }

	public virtual void OnConnect() { }

	private void ReadPingResult(Byte[] inbuff) { }

	protected private void ReadPingResult(OperationResponse operationResponse) { }

	internal virtual void ReceiveIncomingCommands(Byte[] inbuff, int dataLength) { }

	internal virtual bool SendAcksOnly() { }

	internal void SendData(Byte[] data, int length = -1) { }

	internal virtual bool SendOutgoingCommands() { }

	internal void SendPing() { }

	internal virtual Byte[] SerializeOperationToMessage(byte opc, Dictionary<Byte, Object> parameters, EgMessageType messageType, bool encrypt) { }

	internal virtual void StopConnection() { }

}

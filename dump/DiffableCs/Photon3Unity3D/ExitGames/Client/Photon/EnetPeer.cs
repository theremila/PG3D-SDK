namespace ExitGames.Client.Photon;

internal class EnetPeer : PeerBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass62_0
	{
		public NCommand readCommand; //Field offset: 0x10
		public EnetPeer <>4__this; //Field offset: 0x18

		public <>c__DisplayClass62_0() { }

		internal void <ReceiveIncomingCommands>b__0() { }

	}

	private static readonly int HMAC_SIZE; //Field offset: 0x0
	private static readonly int BLOCK_SIZE; //Field offset: 0x4
	private static readonly int IV_SIZE; //Field offset: 0x8
	internal static readonly Byte[] udpHeader0xF3; //Field offset: 0x10
	internal static readonly Byte[] messageHeader; //Field offset: 0x18
	private List<NCommand> sentReliableCommands; //Field offset: 0x128
	private StreamBuffer outgoingAcknowledgementsPool; //Field offset: 0x130
	internal readonly int windowSize; //Field offset: 0x138
	private byte udpCommandCount; //Field offset: 0x13C
	private Byte[] udpBuffer; //Field offset: 0x140
	private int udpBufferIndex; //Field offset: 0x148
	private int udpBufferLength; //Field offset: 0x14C
	private Byte[] bufferForEncryption; //Field offset: 0x150
	internal int challenge; //Field offset: 0x158
	internal int reliableCommandsRepeated; //Field offset: 0x15C
	internal int reliableCommandsSent; //Field offset: 0x160
	internal int serverSentTime; //Field offset: 0x164
	protected bool datagramEncryptedConnection; //Field offset: 0x168
	private EnetChannel[] channelArray; //Field offset: 0x170
	private Queue<Int32> commandsToRemove; //Field offset: 0x178
	private Queue<NCommand> commandsToResend; //Field offset: 0x180

	private Decryptor decryptor
	{
		private get { } //Length: 30
	}

	private Encryptor encryptor
	{
		private get { } //Length: 30
	}

	private static EnetPeer() { }

	internal EnetPeer() { }

	[CompilerGenerated]
	private void <ExecuteCommand>b__63_0() { }

	private bool AreReliableCommandsInTransit() { }

	private int CalculateBufferLen() { }

	private int CalculateInitialOffset() { }

	internal virtual bool Connect(string ipport, string appID, object custom = null) { }

	internal bool CreateAndEnqueueCommand(byte commandType, Byte[] payload, byte channelNumber) { }

	internal virtual void Disconnect() { }

	internal virtual bool DispatchIncomingCommands() { }

	internal virtual bool EnqueueOperation(Dictionary<Byte, Object> parameters, byte opCode, bool sendReliable, byte channelId, bool encrypt, EgMessageType messageType) { }

	internal bool ExecuteCommand(NCommand command) { }

	internal virtual void FetchServerTimestamp() { }

	private Decryptor get_decryptor() { }

	private Encryptor get_encryptor() { }

	private EnetChannel GetChannel(byte channelNumber) { }

	private int GetFragmentLength() { }

	internal virtual void InitPeerBase() { }

	public virtual void OnConnect() { }

	internal bool QueueIncomingCommand(NCommand command) { }

	internal void QueueOutgoingAcknowledgement(NCommand readCommand, int sendTime) { }

	internal void QueueOutgoingReliableCommand(NCommand command) { }

	internal void QueueOutgoingUnreliableCommand(NCommand command) { }

	internal void QueueSentCommand(NCommand command) { }

	internal virtual void ReceiveIncomingCommands(Byte[] inBuff, int dataLength) { }

	internal NCommand RemoveSentReliableCommand(int ackReceivedReliableSequenceNumber, int ackReceivedChannel) { }

	internal virtual bool SendAcksOnly() { }

	internal void SendData(Byte[] data, int length) { }

	private void SendDataEncrypted(Byte[] data, int length) { }

	internal virtual bool SendOutgoingCommands() { }

	private void SendToSocket(Byte[] data, int length) { }

	internal int SerializeAckToBuffer() { }

	internal virtual Byte[] SerializeOperationToMessage(byte opCode, Dictionary<Byte, Object> parameters, EgMessageType messageType, bool encrypt) { }

	internal int SerializeToBuffer(Queue<NCommand> commandList) { }

	internal virtual void StopConnection() { }

}

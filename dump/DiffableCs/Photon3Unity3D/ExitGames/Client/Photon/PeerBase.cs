namespace ExitGames.Client.Photon;

public abstract class PeerBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass145_0
	{
		public DebugLevel level; //Field offset: 0x10
		public string debugReturn; //Field offset: 0x18
		public PeerBase <>4__this; //Field offset: 0x20

		public <>c__DisplayClass145_0() { }

		internal void <EnqueueDebugReturn>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass146_0
	{
		public StatusCode statusValue; //Field offset: 0x10
		public PeerBase <>4__this; //Field offset: 0x18

		public <>c__DisplayClass146_0() { }

		internal void <EnqueueStatusCallback>b__0() { }

	}

	internal enum ConnectionStateValue : byte
	{
		Disconnected = 0,
		Connecting = 1,
		Connected = 3,
		Disconnecting = 4,
		AcknowledgingDisconnect = 5,
		Zombie = 6,
	}

	public enum EgMessageType : byte
	{
		Init = 0,
		InitResponse = 1,
		Operation = 2,
		OperationResponse = 3,
		Event = 4,
		InternalOperationRequest = 6,
		InternalOperationResponse = 7,
		Message = 8,
		RawMessage = 9,
	}

	public sealed class MyAction : MulticastDelegate
	{

		public MyAction(object object, IntPtr method) { }

		public override void Invoke() { }

	}

	internal static short peerCount; //Field offset: 0x0
	internal const int ENET_PEER_PACKET_THROTTLE_INTERVAL; //Field offset: 0x0
	internal const int ENET_PEER_DEFAULT_ROUND_TRIP_TIME; //Field offset: 0x0
	internal const int ENET_PEER_PACKET_LOSS_SCALE; //Field offset: 0x0
	internal PhotonPeer ppeer; //Field offset: 0x10
	internal IProtocol protocol; //Field offset: 0x18
	internal ConnectionProtocol usedProtocol; //Field offset: 0x20
	internal IPhotonSocket rt; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <ServerAddress>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <HttpUrlParameters>k__BackingField; //Field offset: 0x38
	internal int ByteCountLastOperation; //Field offset: 0x40
	internal int ByteCountCurrentDispatch; //Field offset: 0x44
	internal NCommand CommandInCurrentDispatch; //Field offset: 0x48
	internal int TrafficPackageHeaderSize; //Field offset: 0x50
	internal int packetLossByCrc; //Field offset: 0x54
	internal int packetLossByChallenge; //Field offset: 0x58
	internal readonly Queue<MyAction> ActionQueue; //Field offset: 0x60
	internal short peerID; //Field offset: 0x68
	internal ConnectionStateValue peerConnectionState; //Field offset: 0x6A
	internal int serverTimeOffset; //Field offset: 0x6C
	internal bool serverTimeOffsetIsAvailable; //Field offset: 0x70
	internal int roundTripTime; //Field offset: 0x74
	internal int roundTripTimeVariance; //Field offset: 0x78
	internal int lastRoundTripTime; //Field offset: 0x7C
	internal int lowestRoundTripTime; //Field offset: 0x80
	internal int lastRoundTripTimeVariance; //Field offset: 0x84
	internal int highestRoundTripTimeVariance; //Field offset: 0x88
	internal int timestampOfLastReceive; //Field offset: 0x8C
	internal int packetThrottleInterval; //Field offset: 0x90
	internal long bytesOut; //Field offset: 0x98
	internal long bytesIn; //Field offset: 0xA0
	internal int commandBufferSize; //Field offset: 0xA8
	internal ICryptoProvider CryptoProvider; //Field offset: 0xB0
	private readonly Random lagRandomizer; //Field offset: 0xB8
	internal readonly LinkedList<SimulationItem> NetSimListOutgoing; //Field offset: 0xC0
	internal readonly LinkedList<SimulationItem> NetSimListIncoming; //Field offset: 0xC8
	private readonly NetworkSimulationSet networkSimulationSettings; //Field offset: 0xD0
	internal Queue<CmdLogItem> CommandLog; //Field offset: 0xD8
	internal Queue<CmdLogItem> InReliableLog; //Field offset: 0xE0
	internal object CustomInitData; //Field offset: 0xE8
	internal string AppId; //Field offset: 0xF0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Byte[] <TcpConnectionPrefix>k__BackingField; //Field offset: 0xF8
	internal int timeBase; //Field offset: 0x100
	internal int timeInt; //Field offset: 0x104
	internal int timeoutInt; //Field offset: 0x108
	internal int timeLastAckReceive; //Field offset: 0x10C
	internal int timeLastSendAck; //Field offset: 0x110
	internal int timeLastSendOutgoing; //Field offset: 0x114
	internal bool ApplicationIsInitialized; //Field offset: 0x118
	internal bool isEncryptionAvailable; //Field offset: 0x119
	internal int outgoingCommandsInStream; //Field offset: 0x11C
	protected StreamBuffer SerializeMemStream; //Field offset: 0x120

	internal byte ChannelCount
	{
		internal get { } //Length: 30
	}

	internal string ClientVersion
	{
		internal get { } //Length: 29
	}

	internal int CommandLogSize
	{
		internal get { } //Length: 26
	}

	internal bool crcEnabled
	{
		internal get { } //Length: 30
	}

	internal DebugLevel debugOut
	{
		internal get { } //Length: 27
	}

	internal int DisconnectTimeout
	{
		internal get { } //Length: 29
	}

	protected private bool IsIpv6
	{
		private get { } //Length: 29
	}

	internal bool IsSendingOnlyAcks
	{
		internal get { } //Length: 30
	}

	internal int limitOfUnreliableCommands
	{
		internal get { } //Length: 26
	}

	internal IPhotonPeerListener Listener
	{
		internal get { } //Length: 27
	}

	internal int mtu
	{
		internal get { } //Length: 29
	}

	public NetworkSimulationSet NetworkSimulationSettings
	{
		 get { } //Length: 10
	}

	public byte QuickResendAttempts
	{
		 get { } //Length: 27
	}

	internal int sentCountAllowance
	{
		internal get { } //Length: 29
	}

	public internal string ServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal Type SocketImplementation
	{
		internal get { } //Length: 27
	}

	internal int timePingInterval
	{
		internal get { } //Length: 29
	}

	internal bool TrafficStatsEnabled
	{
		internal get { } //Length: 27
	}

	internal TrafficStatsGameLevel TrafficStatsGameLevel
	{
		internal get { } //Length: 27
	}

	internal TrafficStats TrafficStatsIncoming
	{
		internal get { } //Length: 27
	}

	internal TrafficStats TrafficStatsOutgoing
	{
		internal get { } //Length: 27
	}

	protected PeerBase() { }

	internal void CommandLogInit() { }

	internal void CommandLogResize() { }

	internal abstract bool Connect(string serverAddress, string appID, object customData = null) { }

	internal void DeriveSharedKey(OperationResponse operationResponse) { }

	internal override bool DeserializeMessageAndCallback(Byte[] inBuff) { }

	internal abstract void Disconnect() { }

	internal abstract bool DispatchIncomingCommands() { }

	internal void EnqueueActionForDispatch(MyAction action) { }

	internal void EnqueueDebugReturn(DebugLevel level, string debugReturn) { }

	internal abstract bool EnqueueOperation(Dictionary<Byte, Object> parameters, byte opCode, bool sendReliable, byte channelId, bool encrypted, EgMessageType messageType) { }

	internal bool EnqueueOperation(Dictionary<Byte, Object> parameters, byte opCode, bool sendReliable, byte channelId, bool encrypted) { }

	internal void EnqueueStatusCallback(StatusCode statusValue) { }

	internal bool ExchangeKeysForEncryption(object lockObject) { }

	internal abstract void FetchServerTimestamp() { }

	internal byte get_ChannelCount() { }

	internal string get_ClientVersion() { }

	internal int get_CommandLogSize() { }

	internal bool get_crcEnabled() { }

	internal DebugLevel get_debugOut() { }

	internal int get_DisconnectTimeout() { }

	protected private bool get_IsIpv6() { }

	internal bool get_IsSendingOnlyAcks() { }

	internal int get_limitOfUnreliableCommands() { }

	internal IPhotonPeerListener get_Listener() { }

	internal int get_mtu() { }

	public NetworkSimulationSet get_NetworkSimulationSettings() { }

	public byte get_QuickResendAttempts() { }

	internal int get_sentCountAllowance() { }

	[CompilerGenerated]
	public string get_ServerAddress() { }

	internal Type get_SocketImplementation() { }

	internal int get_timePingInterval() { }

	internal bool get_TrafficStatsEnabled() { }

	internal TrafficStatsGameLevel get_TrafficStatsGameLevel() { }

	internal TrafficStats get_TrafficStatsIncoming() { }

	internal TrafficStats get_TrafficStatsOutgoing() { }

	private string GetHttpKeyValueString(Dictionary<String, String> dic) { }

	internal void InitCallback() { }

	internal override void InitEncryption(Byte[] secret) { }

	internal void InitOnce() { }

	internal override void InitPeerBase() { }

	protected private void NetworkSimRun() { }

	public abstract void OnConnect() { }

	internal string PepareWebSocketUrl(string serverAddress, string appId, object customData) { }

	internal Byte[] PrepareConnectData(string serverAddress, string appID, object custom) { }

	internal abstract void ReceiveIncomingCommands(Byte[] inBuff, int dataLength) { }

	internal void ReceiveNetworkSimulated(Byte[] dataReceived) { }

	internal override bool SendAcksOnly() { }

	internal void SendNetworkSimulated(Byte[] dataToSend) { }

	internal abstract bool SendOutgoingCommands() { }

	internal abstract Byte[] SerializeOperationToMessage(byte opCode, Dictionary<Byte, Object> parameters, EgMessageType messageType, bool encrypt) { }

	[CompilerGenerated]
	internal void set_ServerAddress(string value) { }

	internal abstract void StopConnection() { }

	internal void UpdateRoundTripTimeAndVariance(int lastRoundtripTime) { }

}

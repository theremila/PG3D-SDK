namespace ExitGames.Client.Photon;

public class PhotonPeer
{
	public const bool NoSocket; //Field offset: 0x0
	public const bool NativeDatagramEncrypt; //Field offset: 0x0
	public const bool DebugBuild; //Field offset: 0x0
	public static bool AsyncKeyExchange; //Field offset: 0x0
	public static int OutgoingStreamBufferSize; //Field offset: 0x4
	protected private byte ClientSdkId; //Field offset: 0x10
	private string clientVersion; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private SerializationProtocol <SerializationProtocolType>k__BackingField; //Field offset: 0x20
	public Dictionary<ConnectionProtocol, Type> SocketImplementationConfig; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Type <SocketImplementation>k__BackingField; //Field offset: 0x30
	public DebugLevel DebugOut; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private IPhotonPeerListener <Listener>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TrafficStats <TrafficStatsIncoming>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TrafficStats <TrafficStatsOutgoing>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TrafficStatsGameLevel <TrafficStatsGameLevel>k__BackingField; //Field offset: 0x58
	private Stopwatch trafficStatsStopwatch; //Field offset: 0x60
	private bool trafficStatsEnabled; //Field offset: 0x68
	private int commandLogSize; //Field offset: 0x6C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <EnableServerTracing>k__BackingField; //Field offset: 0x70
	private byte quickResendAttempts; //Field offset: 0x71
	public int RhttpMinConnections; //Field offset: 0x74
	public int RhttpMaxConnections; //Field offset: 0x78
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <LimitOfUnreliableCommands>k__BackingField; //Field offset: 0x7C
	public byte ChannelCount; //Field offset: 0x80
	private bool crcEnabled; //Field offset: 0x81
	[Obsolete("Check QueuedOutgoingCommands and QueuedIncomingCommands on demand instead.")]
	public int WarningSize; //Field offset: 0x84
	public int SentCountAllowance; //Field offset: 0x88
	public int TimePingInterval; //Field offset: 0x8C
	public int DisconnectTimeout; //Field offset: 0x90
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ConnectionProtocol <TransportProtocol>k__BackingField; //Field offset: 0x94
	private int mtu; //Field offset: 0x98
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <IsSendingOnlyAcks>k__BackingField; //Field offset: 0x9C
	internal PeerBase peerBase; //Field offset: 0xA0
	private readonly object SendOutgoingLockObject; //Field offset: 0xA8
	private readonly object DispatchLockObject; //Field offset: 0xB0
	private readonly object EnqueueLock; //Field offset: 0xB8
	protected private Byte[] PayloadEncryptionSecret; //Field offset: 0xC0
	internal Encryptor encryptor; //Field offset: 0xC8
	internal Decryptor decryptor; //Field offset: 0xD0

	protected private byte ClientSdkIdShifted
	{
		private get { } //Length: 9
	}

	public string ClientVersion
	{
		 get { } //Length: 745
	}

	public int CommandLogSize
	{
		 get { } //Length: 6
	}

	public int ConnectionTime
	{
		 get { } //Length: 32
	}

	public bool CrcEnabled
	{
		 get { } //Length: 10
		 set { } //Length: 129
	}

	public bool EnableServerTracing
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsEncryptionAvailable
	{
		 get { } //Length: 33
	}

	public bool IsSendingOnlyAcks
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override bool IsSimulationEnabled
	{
		 get { } //Length: 44
		 set { } //Length: 214
	}

	public int LastSendOutgoingTime
	{
		 get { } //Length: 32
	}

	public int LimitOfUnreliableCommands
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IPhotonPeerListener Listener
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IntegerMillisecondsDelegate LocalMsTimestampDelegate
	{
		 set { } //Length: 292
	}

	public int MaximumTransferUnit
	{
		 get { } //Length: 9
	}

	public NetworkSimulationSet NetworkSimulationSettings
	{
		 get { } //Length: 33
	}

	public int PacketLossByCrc
	{
		 get { } //Length: 29
	}

	public PeerStateValue PeerState
	{
		 get { } //Length: 55
	}

	public byte QuickResendAttempts
	{
		 get { } //Length: 7
		 set { } //Length: 13
	}

	public int ResentReliableCommands
	{
		 get { } //Length: 136
	}

	public int RoundTripTime
	{
		 get { } //Length: 29
	}

	public int RoundTripTimeVariance
	{
		 get { } //Length: 29
	}

	public SerializationProtocol SerializationProtocolType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string ServerAddress
	{
		 get { } //Length: 30
	}

	public int ServerTimeInMilliSeconds
	{
		 get { } //Length: 107
	}

	public internal Type SocketImplementation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public int TimestampOfLastSocketReceive
	{
		 get { } //Length: 32
	}

	public long TrafficStatsElapsedMs
	{
		 get { } //Length: 34
	}

	public bool TrafficStatsEnabled
	{
		 get { } //Length: 7
		 set { } //Length: 90
	}

	public internal TrafficStatsGameLevel TrafficStatsGameLevel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public internal TrafficStats TrafficStatsIncoming
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public internal TrafficStats TrafficStatsOutgoing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public ConnectionProtocol TransportProtocol
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ConnectionProtocol UsedProtocol
	{
		 get { } //Length: 30
	}

	private static PhotonPeer() { }

	public PhotonPeer(IPhotonPeerListener listener, ConnectionProtocol protocolType) { }

	public PhotonPeer(ConnectionProtocol protocolType) { }

	[CompilerGenerated]
	private bool <EstablishEncryption>b__154_0() { }

	public override bool Connect(string serverAddress, string applicationName, object custom) { }

	public override bool Connect(string serverAddress, string applicationName) { }

	private void CreatePeerBase() { }

	public override void Disconnect() { }

	public override bool DispatchIncomingCommands() { }

	public bool EstablishEncryption() { }

	public override void FetchServerTimestamp() { }

	protected private byte get_ClientSdkIdShifted() { }

	public string get_ClientVersion() { }

	public int get_CommandLogSize() { }

	public int get_ConnectionTime() { }

	public bool get_CrcEnabled() { }

	[CompilerGenerated]
	public bool get_EnableServerTracing() { }

	public bool get_IsEncryptionAvailable() { }

	[CompilerGenerated]
	public bool get_IsSendingOnlyAcks() { }

	public override bool get_IsSimulationEnabled() { }

	public int get_LastSendOutgoingTime() { }

	[CompilerGenerated]
	public int get_LimitOfUnreliableCommands() { }

	[CompilerGenerated]
	public IPhotonPeerListener get_Listener() { }

	public int get_MaximumTransferUnit() { }

	public NetworkSimulationSet get_NetworkSimulationSettings() { }

	public int get_PacketLossByCrc() { }

	public PeerStateValue get_PeerState() { }

	public byte get_QuickResendAttempts() { }

	public int get_ResentReliableCommands() { }

	public int get_RoundTripTime() { }

	public int get_RoundTripTimeVariance() { }

	[CompilerGenerated]
	public SerializationProtocol get_SerializationProtocolType() { }

	public string get_ServerAddress() { }

	public int get_ServerTimeInMilliSeconds() { }

	[CompilerGenerated]
	public Type get_SocketImplementation() { }

	public int get_TimestampOfLastSocketReceive() { }

	public long get_TrafficStatsElapsedMs() { }

	public bool get_TrafficStatsEnabled() { }

	[CompilerGenerated]
	public TrafficStatsGameLevel get_TrafficStatsGameLevel() { }

	[CompilerGenerated]
	public TrafficStats get_TrafficStatsIncoming() { }

	[CompilerGenerated]
	public TrafficStats get_TrafficStatsOutgoing() { }

	[CompilerGenerated]
	public ConnectionProtocol get_TransportProtocol() { }

	public ConnectionProtocol get_UsedProtocol() { }

	public bool InitDatagramEncryption(Byte[] encryptionSecret, Byte[] hmacSecret) { }

	internal void InitializeTrafficStats() { }

	public void InitPayloadEncryption(Byte[] secret) { }

	public override bool OpCustom(byte customOpCode, Dictionary<Byte, Object> customOpParameters, bool sendReliable) { }

	public override bool OpCustom(byte customOpCode, Dictionary<Byte, Object> customOpParameters, bool sendReliable, byte channelId) { }

	public override bool OpCustom(byte customOpCode, Dictionary<Byte, Object> customOpParameters, bool sendReliable, byte channelId, bool encrypt) { }

	public static bool RegisterType(Type customType, byte code, SerializeStreamMethod serializeMethod, DeserializeStreamMethod constructor) { }

	public override bool SendAcksOnly() { }

	public override bool SendOutgoingCommands() { }

	public void set_CrcEnabled(bool value) { }

	[CompilerGenerated]
	public void set_IsSendingOnlyAcks(bool value) { }

	public override void set_IsSimulationEnabled(bool value) { }

	[CompilerGenerated]
	public void set_LimitOfUnreliableCommands(int value) { }

	[CompilerGenerated]
	protected void set_Listener(IPhotonPeerListener value) { }

	public void set_LocalMsTimestampDelegate(IntegerMillisecondsDelegate value) { }

	public void set_QuickResendAttempts(byte value) { }

	[CompilerGenerated]
	internal void set_SocketImplementation(Type value) { }

	public void set_TrafficStatsEnabled(bool value) { }

	[CompilerGenerated]
	internal void set_TrafficStatsGameLevel(TrafficStatsGameLevel value) { }

	[CompilerGenerated]
	internal void set_TrafficStatsIncoming(TrafficStats value) { }

	[CompilerGenerated]
	internal void set_TrafficStatsOutgoing(TrafficStats value) { }

	[CompilerGenerated]
	public void set_TransportProtocol(ConnectionProtocol value) { }

	public override void StopThread() { }

	public void TrafficStatsReset() { }

	public string VitalStatsToString(bool all) { }

}

namespace ExitGames.Client.Photon.Chat;

public class ChatClient : IPhotonPeerListener
{
	private const int FriendRequestListMax; //Field offset: 0x0
	private const string ChatAppName; //Field offset: 0x0
	[CompilerGenerated]
	private string <NameServerAddress>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <FrontendAddress>k__BackingField; //Field offset: 0x18
	private string chatRegion; //Field offset: 0x20
	[CompilerGenerated]
	private ChatState <State>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ChatDisconnectCause <DisconnectedCause>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private string <AppVersion>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <AppId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private AuthenticationValues <AuthValues>k__BackingField; //Field offset: 0x40
	public int MessageLimit; //Field offset: 0x48
	public readonly Dictionary<String, ChatChannel> PublicChannels; //Field offset: 0x50
	public readonly Dictionary<String, ChatChannel> PrivateChannels; //Field offset: 0x58
	private readonly HashSet<String> PublicChannelsUnsubscribing; //Field offset: 0x60
	private readonly IChatClientListener listener; //Field offset: 0x68
	public ChatPeer chatPeer; //Field offset: 0x70
	private bool didAuthenticate; //Field offset: 0x78
	private int msDeltaForServiceCalls; //Field offset: 0x7C
	private int msTimestampOfLastServiceCall; //Field offset: 0x80
	[CompilerGenerated]
	private bool <UseBackgroundWorkerForSending>k__BackingField; //Field offset: 0x84

	public private string AppId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string AppVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public AuthenticationValues AuthValues
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool CanChat
	{
		 get { } //Length: 18
	}

	public string ChatRegion
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public DebugLevel DebugOut
	{
		 get { } //Length: 27
		 set { } //Length: 26
	}

	public private ChatDisconnectCause DisconnectedCause
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string FrontendAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private bool HasPeer
	{
		private get { } //Length: 9
	}

	public private string NameServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Dictionary<ConnectionProtocol, Type> SocketImplementationConfig
	{
		 get { } //Length: 27
	}

	public private ChatState State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ConnectionProtocol TransportProtocol
	{
		 get { } //Length: 30
		 set { } //Length: 328
	}

	public bool UseBackgroundWorkerForSending
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public private string UserId
	{
		 get { } //Length: 19
		private set { } //Length: 147
	}

	public ChatClient(IChatClientListener listener, ConnectionProtocol protocol = 0) { }

	public bool AddFriends(String[] friends) { }

	private bool AuthenticateOnFrontEnd() { }

	public bool CanChatInChannel(string channelName) { }

	public bool Connect(string appId, string appVersion, AuthenticationValues authValues) { }

	private void ConnectToFrontEnd() { }

	public void Disconnect() { }

	private override void ExitGames.Client.Photon.IPhotonPeerListener.DebugReturn(DebugLevel level, string message) { }

	private override void ExitGames.Client.Photon.IPhotonPeerListener.OnEvent(EventData eventData) { }

	private override void ExitGames.Client.Photon.IPhotonPeerListener.OnOperationResponse(OperationResponse operationResponse) { }

	private override void ExitGames.Client.Photon.IPhotonPeerListener.OnStatusChanged(StatusCode statusCode) { }

	[CompilerGenerated]
	public string get_AppId() { }

	[CompilerGenerated]
	public string get_AppVersion() { }

	[CompilerGenerated]
	public AuthenticationValues get_AuthValues() { }

	public bool get_CanChat() { }

	public string get_ChatRegion() { }

	public DebugLevel get_DebugOut() { }

	[CompilerGenerated]
	public ChatDisconnectCause get_DisconnectedCause() { }

	[CompilerGenerated]
	public string get_FrontendAddress() { }

	private bool get_HasPeer() { }

	[CompilerGenerated]
	public string get_NameServerAddress() { }

	public Dictionary<ConnectionProtocol, Type> get_SocketImplementationConfig() { }

	[CompilerGenerated]
	public ChatState get_State() { }

	public ConnectionProtocol get_TransportProtocol() { }

	[CompilerGenerated]
	public bool get_UseBackgroundWorkerForSending() { }

	public string get_UserId() { }

	public string GetPrivateChannelNameByUser(string userName) { }

	private void HandleAuthResponse(OperationResponse operationResponse) { }

	private void HandleChatMessagesEvent(EventData eventData) { }

	private void HandlePrivateMessageEvent(EventData eventData) { }

	private void HandleStatusUpdate(EventData eventData) { }

	private void HandleSubscribeEvent(EventData eventData) { }

	private void HandleUnsubscribeEvent(EventData eventData) { }

	private bool publishMessage(string channelName, object message, bool reliable, bool forwardAsWebhook = false) { }

	public bool PublishMessage(string channelName, object message, bool forwardAsWebhook = false) { }

	internal bool PublishMessageUnreliable(string channelName, object message, bool forwardAsWebhook = false) { }

	public bool RemoveFriends(String[] friends) { }

	[Obsolete("Better use UseBackgroundWorkerForSending and Service().")]
	public void SendAcksOnly() { }

	private bool SendChannelOperation(String[] channels, byte operation, int historyLength) { }

	private bool SendOutgoingInBackground() { }

	private bool sendPrivateMessage(string target, object message, bool encrypt, bool reliable, bool forwardAsWebhook = false) { }

	public bool SendPrivateMessage(string target, object message, bool forwardAsWebhook = false) { }

	public bool SendPrivateMessage(string target, object message, bool encrypt, bool forwardAsWebhook) { }

	internal bool SendPrivateMessageUnreliable(string target, object message, bool encrypt, bool forwardAsWebhook = false) { }

	public void Service() { }

	[CompilerGenerated]
	private void set_AppId(string value) { }

	[CompilerGenerated]
	private void set_AppVersion(string value) { }

	[CompilerGenerated]
	public void set_AuthValues(AuthenticationValues value) { }

	public void set_ChatRegion(string value) { }

	public void set_DebugOut(DebugLevel value) { }

	[CompilerGenerated]
	private void set_DisconnectedCause(ChatDisconnectCause value) { }

	[CompilerGenerated]
	private void set_FrontendAddress(string value) { }

	[CompilerGenerated]
	private void set_NameServerAddress(string value) { }

	[CompilerGenerated]
	private void set_State(ChatState value) { }

	public void set_TransportProtocol(ConnectionProtocol value) { }

	[CompilerGenerated]
	public void set_UseBackgroundWorkerForSending(bool value) { }

	private void set_UserId(string value) { }

	private bool SetOnlineStatus(int status, object message, bool skipMessage) { }

	public bool SetOnlineStatus(int status, object message) { }

	public bool SetOnlineStatus(int status) { }

	public void StopThread() { }

	public bool Subscribe(String[] channels, int messagesFromHistory) { }

	public bool Subscribe(String[] channels) { }

	public bool TryGetChannel(string channelName, bool isPrivate, out ChatChannel channel) { }

	public bool TryGetChannel(string channelName, out ChatChannel channel) { }

	public bool Unsubscribe(String[] channels) { }

}

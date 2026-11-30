namespace BestHTTP.SocketIO;

public sealed class Packet
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass59_0
	{
		public int number; //Field offset: 0x10
		public Packet <>4__this; //Field offset: 0x18
		public string switch; //Field offset: 0x20

		public <>c__DisplayClass59_0() { }

		internal void <ReplacePlaceholderWithNumber>b__0(string json, Dictionary<String, Object> obj) { }

	}

	private enum PayloadTypes : byte
	{
		Textual = 0,
		Binary = 1,
	}

	public const string Placeholder; //Field offset: 0x0
	[CompilerGenerated]
	private TransportEventTypes <TransportEvent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SocketIOEventTypes <SocketIOEvent>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <AttachmentCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Id>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private string <Namespace>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Payload>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <EventName>k__BackingField; //Field offset: 0x30
	private List<Byte[]> attachments; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsDecoded>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Object[] <DecodedArgs>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <OriginalPayload>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <OriginalEventName>k__BackingField; //Field offset: 0x58

	public private int AttachmentCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public List<Byte[]> Attachments
	{
		 get { } //Length: 5
		 set { } //Length: 106
	}

	public private Object[] DecodedArgs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string EventName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool HasAllAttachment
	{
		 get { } //Length: 71
	}

	public private int Id
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsDecoded
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string Namespace
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string OriginalEventName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string OriginalPayload
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private string Payload
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SocketIOEventTypes SocketIOEvent
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TransportEventTypes TransportEvent
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Packet() { }

	internal Packet(string from) { }

	public Packet(TransportEventTypes transportEvent, SocketIOEventTypes packetType, string nsp, string payload, int attachment = 0, int id = 0) { }

	[CompilerGenerated]
	private void <ReconstructAttachmentAsBase64>b__60_0(string json, Dictionary<String, Object> obj) { }

	[CompilerGenerated]
	private void <ReconstructAttachmentAsIndex>b__58_0(string json, Dictionary<String, Object> obj) { }

	internal void AddAttachmentFromServer(Byte[] data, bool copyFull) { }

	internal Packet Clone() { }

	public Object[] Decode(IJsonEncoder encoder) { }

	public string DecodeEventName() { }

	internal string Encode() { }

	internal Byte[] EncodeBinary() { }

	private Byte[] EncodeData(Byte[] data, PayloadTypes type, Byte[] afterHeaderData) { }

	[CompilerGenerated]
	public int get_AttachmentCount() { }

	public List<Byte[]> get_Attachments() { }

	[CompilerGenerated]
	public Object[] get_DecodedArgs() { }

	[CompilerGenerated]
	public string get_EventName() { }

	public bool get_HasAllAttachment() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public bool get_IsDecoded() { }

	[CompilerGenerated]
	public string get_Namespace() { }

	[CompilerGenerated]
	public string get_OriginalEventName() { }

	[CompilerGenerated]
	public string get_OriginalPayload() { }

	[CompilerGenerated]
	public string get_Payload() { }

	[CompilerGenerated]
	public SocketIOEventTypes get_SocketIOEvent() { }

	[CompilerGenerated]
	public TransportEventTypes get_TransportEvent() { }

	private void Parse(string from) { }

	private bool PlaceholderReplacer(Action<String, Dictionary`2<String, Object>> onFound, bool exitOnFound) { }

	public bool ReconstructAttachmentAsBase64() { }

	public bool ReconstructAttachmentAsIndex() { }

	public string RemoveEventName(bool removeArrayMarks) { }

	public bool ReplacePlaceholderWithNumber(int number, string switch) { }

	[CompilerGenerated]
	private void set_AttachmentCount(int value) { }

	public void set_Attachments(List<Byte[]> value) { }

	[CompilerGenerated]
	private void set_DecodedArgs(Object[] value) { }

	[CompilerGenerated]
	private void set_EventName(string value) { }

	[CompilerGenerated]
	private void set_Id(int value) { }

	[CompilerGenerated]
	private void set_IsDecoded(bool value) { }

	[CompilerGenerated]
	private void set_Namespace(string value) { }

	[CompilerGenerated]
	public void set_OriginalEventName(string value) { }

	[CompilerGenerated]
	public void set_OriginalPayload(string value) { }

	[CompilerGenerated]
	private void set_Payload(string value) { }

	[CompilerGenerated]
	private void set_SocketIOEvent(SocketIOEventTypes value) { }

	[CompilerGenerated]
	private void set_TransportEvent(TransportEventTypes value) { }

	private int ToInt(char ch) { }

	public virtual string ToString() { }

}

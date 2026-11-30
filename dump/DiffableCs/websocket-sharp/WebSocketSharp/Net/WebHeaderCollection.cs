namespace WebSocketSharp.Net;

[ComVisible(True)]
[DefaultMember("Item")]
public class WebHeaderCollection : NameValueCollection, ISerializable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5
	{
		public int cnt; //Field offset: 0x10
		public WebHeaderCollection <>4__this; //Field offset: 0x18
		public SerializationInfo serializationInfo; //Field offset: 0x20

		public <>c__DisplayClass5() { }

		public void <GetObjectData>b__4(int i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8
	{
		public StringBuilder buff; //Field offset: 0x10
		public WebHeaderCollection <>4__this; //Field offset: 0x18

		public <>c__DisplayClass8() { }

		public void <ToString>b__7(int i) { }

	}

	private static readonly Dictionary<String, HttpHeaderInfo> _headers; //Field offset: 0x0
	private bool _internallyUsed; //Field offset: 0x60
	private HttpHeaderType _state; //Field offset: 0x64

	public virtual String[] AllKeys
	{
		 get { } //Length: 9
	}

	public virtual int Count
	{
		 get { } //Length: 9
	}

	private static WebHeaderCollection() { }

	protected WebHeaderCollection(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public WebHeaderCollection() { }

	private void add(string name, string value, bool ignoreRestricted) { }

	public virtual void Add(string name, string value) { }

	private void addWithoutCheckingName(string name, string value) { }

	private void addWithoutCheckingNameAndRestricted(string name, string value) { }

	private static int checkColonSeparated(string header) { }

	private static HttpHeaderType checkHeaderType(string name) { }

	private static string checkName(string name) { }

	private void checkRestricted(string name) { }

	private void checkState(bool response) { }

	private static string checkValue(string value) { }

	private void doWithCheckingState(Action<String, String> action, string name, string value, bool response, bool setState) { }

	private void doWithCheckingState(Action<String, String> action, string name, string value, bool setState) { }

	private void doWithoutCheckingName(Action<String, String> action, string name, string value) { }

	public virtual string Get(string name) { }

	public virtual string Get(int index) { }

	public virtual String[] get_AllKeys() { }

	public virtual int get_Count() { }

	public virtual IEnumerator GetEnumerator() { }

	private static HttpHeaderInfo getHeaderInfo(string name) { }

	public virtual string GetKey(int index) { }

	public virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public virtual String[] GetValues(int index) { }

	public virtual String[] GetValues(string header) { }

	internal void InternalSet(string name, string value, bool response) { }

	internal void InternalSet(string header, bool response) { }

	internal static bool IsHeaderName(string name) { }

	internal static bool IsHeaderValue(string value) { }

	internal static bool IsMultiValue(string headerName, bool response) { }

	private static bool isRestricted(string name, bool response) { }

	public virtual void OnDeserialization(object sender) { }

	public virtual void Remove(string name) { }

	private void removeWithoutCheckingName(string name, string unuse) { }

	public virtual void Set(string name, string value) { }

	private void setWithoutCheckingName(string name, string value) { }

	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public virtual string ToString() { }

}

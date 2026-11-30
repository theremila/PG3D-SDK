namespace WebSocketSharp;

[Extension]
public static class Ext
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass20
	{
		public StringBuilder buff; //Field offset: 0x0
		public T[] array; //Field offset: 0x0
		public string separator; //Field offset: 0x0

		public <>c__DisplayClass20`1() { }

		public void <ToString>b__1f(int i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3
	{
		public int len; //Field offset: 0x10
		public Func<Int32, Boolean> contains; //Field offset: 0x18
		public String[] values; //Field offset: 0x20

		public <>c__DisplayClass3() { }

		public bool <ContainsTwice>b__2(int idx) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9
	{
		public Byte[] buff; //Field offset: 0x10
		public int offset; //Field offset: 0x18
		public int retry; //Field offset: 0x1C
		public AsyncCallback callback; //Field offset: 0x20
		public Stream stream; //Field offset: 0x28
		public int length; //Field offset: 0x30
		public Action<Byte[]> completed; //Field offset: 0x38
		public Action<Exception> error; //Field offset: 0x40

		public <>c__DisplayClass9() { }

		public void <ReadBytesAsync>b__8(IAsyncResult ar) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClassd
	{
		private sealed class <>c__DisplayClassf
		{
			public <>c__DisplayClassd CS$<>8__localse; //Field offset: 0x10
			public long len; //Field offset: 0x18

			public <>c__DisplayClassf() { }

			public void <ReadBytesAsync>b__c(IAsyncResult ar) { }

		}

		public MemoryStream dest; //Field offset: 0x10
		public Byte[] buff; //Field offset: 0x18
		public int retry; //Field offset: 0x20
		public Action<Int64> read; //Field offset: 0x28
		public Stream stream; //Field offset: 0x30
		public int bufferLength; //Field offset: 0x38
		public Action<Byte[]> completed; //Field offset: 0x40
		public Action<Exception> error; //Field offset: 0x48

		public <>c__DisplayClassd() { }

		public void <ReadBytesAsync>b__b(long len) { }

	}

	[CompilerGenerated]
	private sealed class <SplitHeaderValue>d__11 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private string <>2__current; //Field offset: 0x10
		private int <>1__state; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x1C
		public string value; //Field offset: 0x20
		public string <>3__value; //Field offset: 0x28
		public Char[] separators; //Field offset: 0x30
		public Char[] <>3__separators; //Field offset: 0x38
		public int <len>5__12; //Field offset: 0x40
		public string <seps>5__13; //Field offset: 0x48
		public StringBuilder <buff>5__14; //Field offset: 0x50
		public bool <escaped>5__15; //Field offset: 0x58
		public bool <quoted>5__16; //Field offset: 0x59
		public int <i>5__17; //Field offset: 0x5C
		public char <c>5__18; //Field offset: 0x60

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 7
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 7
		}

		[DebuggerHidden]
		public <SplitHeaderValue>d__11(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		private override void System.IDisposable.Dispose() { }

	}

	private static readonly Byte[] _last; //Field offset: 0x0
	private static readonly int _retry; //Field offset: 0x8
	[CompilerGenerated]
	private static Func<String, Boolean> CS$<>9__CachedAnonymousMethodDelegate1; //Field offset: 0x10

	private static Ext() { }

	[CompilerGenerated]
	private static bool <CheckIfValidProtocols>b__0(string protocol) { }

	[Extension]
	internal static Byte[] Append(ushort code, string reason) { }

	[Extension]
	internal static string CheckIfAvailable(WebSocketState state, bool connecting, bool open, bool closing, bool closed) { }

	[Extension]
	internal static string CheckIfValidProtocols(String[] protocols) { }

	[Extension]
	private static MemoryStream compress(Stream stream) { }

	[Extension]
	internal static Stream Compress(Stream stream, CompressionMethod method) { }

	[Extension]
	public static bool Contains(string value, Char[] chars) { }

	[Extension]
	internal static bool Contains(IEnumerable<T> source, Func<T, Boolean> condition) { }

	[Extension]
	public static bool Contains(NameValueCollection collection, string name, string value) { }

	[Extension]
	public static bool Contains(NameValueCollection collection, string name) { }

	[Extension]
	internal static bool ContainsTwice(String[] values) { }

	[Extension]
	internal static void CopyTo(Stream source, Stream destination, int bufferLength) { }

	[Extension]
	private static Byte[] decompress(Byte[] data) { }

	[Extension]
	private static MemoryStream decompress(Stream stream) { }

	[Extension]
	internal static Byte[] Decompress(Byte[] data, CompressionMethod method) { }

	[Extension]
	private static Byte[] decompressToArray(Stream stream) { }

	[Extension]
	internal static Byte[] DecompressToArray(Stream stream, CompressionMethod method) { }

	[Extension]
	public static void Emit(EventHandler<TEventArgs> eventHandler, object sender, TEventArgs e) { }

	[Extension]
	public static void Emit(EventHandler eventHandler, object sender, EventArgs e) { }

	[Extension]
	internal static bool EqualsWith(int value, char c, Action<Int32> action) { }

	[Extension]
	internal static string GetAbsolutePath(Uri uri) { }

	[Extension]
	public static CookieCollection GetCookies(NameValueCollection headers, bool response) { }

	[Extension]
	internal static string GetMessage(CloseStatusCode code) { }

	[Extension]
	internal static string GetValue(string nameAndValue, char separator, bool unquote) { }

	[Extension]
	internal static string GetValue(string nameAndValue, char separator) { }

	[Extension]
	internal static Byte[] InternalToByteArray(ulong value, ByteOrder order) { }

	[Extension]
	internal static Byte[] InternalToByteArray(ushort value, ByteOrder order) { }

	[Extension]
	internal static bool IsCompressionExtension(string value, CompressionMethod method) { }

	[Extension]
	internal static bool IsControl(byte opcode) { }

	[Extension]
	internal static bool IsData(byte opcode) { }

	[Extension]
	internal static bool IsData(Opcode opcode) { }

	[Extension]
	public static bool IsEnclosedIn(string value, char c) { }

	[Extension]
	public static bool IsHostOrder(ByteOrder order) { }

	[Extension]
	public static bool IsNullOrEmpty(string value) { }

	[Extension]
	public static bool IsPredefinedScheme(string value) { }

	[Extension]
	internal static bool IsReserved(ushort code) { }

	[Extension]
	internal static bool IsReserved(CloseStatusCode code) { }

	[Extension]
	internal static bool IsSupported(byte opcode) { }

	[Extension]
	internal static bool IsText(string value) { }

	[Extension]
	internal static bool IsToken(string value) { }

	[Extension]
	public static bool MaybeUri(string value) { }

	[Extension]
	internal static Byte[] ReadBytes(Stream stream, long length, int bufferLength) { }

	[Extension]
	internal static Byte[] ReadBytes(Stream stream, int length) { }

	[Extension]
	internal static void ReadBytesAsync(Stream stream, int length, Action<Byte[]> completed, Action<Exception> error) { }

	[Extension]
	internal static void ReadBytesAsync(Stream stream, long length, int bufferLength, Action<Byte[]> completed, Action<Exception> error) { }

	[Extension]
	internal static T[] Reverse(T[] array) { }

	[Extension]
	internal static IEnumerable<String> SplitHeaderValue(string value, Char[] separators) { }

	[Extension]
	public static T[] SubArray(T[] array, int startIndex, int length) { }

	[Extension]
	public static T[] SubArray(T[] array, long startIndex, long length) { }

	[Extension]
	public static void Times(int n, Action<Int32> action) { }

	[Extension]
	internal static Byte[] ToByteArray(Stream stream) { }

	[Extension]
	internal static string ToExtensionString(CompressionMethod method, String[] parameters) { }

	[Extension]
	public static Byte[] ToHostOrder(Byte[] source, ByteOrder sourceOrder) { }

	[Extension]
	public static string ToString(T[] array, string separator) { }

	[Extension]
	internal static ushort ToUInt16(Byte[] source, ByteOrder sourceOrder) { }

	[Extension]
	internal static ulong ToUInt64(Byte[] source, ByteOrder sourceOrder) { }

	[Extension]
	public static Uri ToUri(string uriString) { }

	[Extension]
	internal static bool TryCreateWebSocketUri(string uriString, out Uri result, out string message) { }

	[Extension]
	internal static string Unquote(string value) { }

	[Extension]
	public static string UrlDecode(string value) { }

	[Extension]
	internal static string UTF8Decode(Byte[] bytes) { }

	[Extension]
	internal static Byte[] UTF8Encode(string s) { }

	[Extension]
	internal static void WriteBytes(Stream stream, Byte[] bytes, int bufferLength) { }

}

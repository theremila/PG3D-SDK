namespace WebSocketSharp;

internal class WebSocketFrame : IEnumerable<Byte>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10
	{
		public long llen; //Field offset: 0x10
		public WebSocketFrame frame; //Field offset: 0x18
		public Action<WebSocketFrame> completed; //Field offset: 0x20

		public <>c__DisplayClass10() { }

		public void <readPayloadDataAsync>b__f(Byte[] bytes) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16
	{
		public Stream stream; //Field offset: 0x10
		public bool unmask; //Field offset: 0x18
		public Action<WebSocketFrame> completed; //Field offset: 0x20
		public Action<Exception> error; //Field offset: 0x28

		public <>c__DisplayClass16() { }

		public void <ReadFrameAsync>b__12(WebSocketFrame frame) { }

		public void <ReadFrameAsync>b__13(WebSocketFrame frame1) { }

		public void <ReadFrameAsync>b__14(WebSocketFrame frame2) { }

		public void <ReadFrameAsync>b__15(WebSocketFrame frame3) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2
	{
		private sealed class <>c__DisplayClass4
		{
			public <>c__DisplayClass2 CS$<>8__locals3; //Field offset: 0x10
			public long lineCnt; //Field offset: 0x18

			public <>c__DisplayClass4() { }

			public void <dump>b__1(string arg1, string arg2, string arg3, string arg4) { }

		}

		public string lineFmt; //Field offset: 0x10
		public StringBuilder output; //Field offset: 0x18

		public <>c__DisplayClass2() { }

		public Action<String, String, String, String> <dump>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7
	{
		public int len; //Field offset: 0x10
		public WebSocketFrame frame; //Field offset: 0x18
		public Action<WebSocketFrame> completed; //Field offset: 0x20

		public <>c__DisplayClass7() { }

		public void <readExtendedPayloadLengthAsync>b__6(Byte[] bytes) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClassa
	{
		public Action<WebSocketFrame> completed; //Field offset: 0x10

		public <>c__DisplayClassa() { }

		public void <readHeaderAsync>b__9(Byte[] bytes) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClassd
	{
		public int len; //Field offset: 0x10
		public WebSocketFrame frame; //Field offset: 0x18
		public Action<WebSocketFrame> completed; //Field offset: 0x20

		public <>c__DisplayClassd() { }

		public void <readMaskingKeyAsync>b__c(Byte[] bytes) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__18 : IEnumerator<Byte>, IEnumerator, IDisposable
	{
		private byte <>2__current; //Field offset: 0x10
		private int <>1__state; //Field offset: 0x14
		public WebSocketFrame <>4__this; //Field offset: 0x18
		public byte <b>5__19; //Field offset: 0x20
		public Byte[] <>7__wrap1b; //Field offset: 0x28
		public int <>7__wrap1c; //Field offset: 0x30

		private override byte System.Collections.Generic.IEnumerator<System.Byte>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 7
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 34
		}

		[DebuggerHidden]
		public <GetEnumerator>d__18(int <>1__state) { }

		private void <>m__Finally1a() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override byte System.Collections.Generic.IEnumerator<System.Byte>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		private override void System.IDisposable.Dispose() { }

	}

	internal static readonly Byte[] EmptyPingBytes; //Field offset: 0x0
	private Byte[] _extPayloadLength; //Field offset: 0x10
	private Fin _fin; //Field offset: 0x18
	private Mask _mask; //Field offset: 0x19
	private Byte[] _maskingKey; //Field offset: 0x20
	private Opcode _opcode; //Field offset: 0x28
	private PayloadData _payloadData; //Field offset: 0x30
	private byte _payloadLength; //Field offset: 0x38
	private Rsv _rsv1; //Field offset: 0x39
	private Rsv _rsv2; //Field offset: 0x3A
	private Rsv _rsv3; //Field offset: 0x3B

	internal int ExtendedPayloadLengthCount
	{
		internal get { } //Length: 23
	}

	internal ulong FullPayloadLength
	{
		internal get { } //Length: 366
	}

	public bool IsClose
	{
		 get { } //Length: 10
	}

	public bool IsCompressed
	{
		 get { } //Length: 10
	}

	public bool IsContinuation
	{
		 get { } //Length: 10
	}

	public bool IsData
	{
		 get { } //Length: 20
	}

	public bool IsFinal
	{
		 get { } //Length: 10
	}

	public bool IsFragment
	{
		 get { } //Length: 21
	}

	public bool IsMasked
	{
		 get { } //Length: 10
	}

	public bool IsPing
	{
		 get { } //Length: 10
	}

	public bool IsPong
	{
		 get { } //Length: 10
	}

	public bool IsText
	{
		 get { } //Length: 10
	}

	public ulong Length
	{
		 get { } //Length: 62
	}

	public Opcode Opcode
	{
		 get { } //Length: 7
	}

	public PayloadData PayloadData
	{
		 get { } //Length: 7
	}

	public Rsv Rsv2
	{
		 get { } //Length: 7
	}

	public Rsv Rsv3
	{
		 get { } //Length: 7
	}

	private static WebSocketFrame() { }

	private WebSocketFrame() { }

	internal WebSocketFrame(Opcode opcode, PayloadData payloadData, bool mask) { }

	internal WebSocketFrame(Fin fin, Opcode opcode, Byte[] data, bool compressed, bool mask) { }

	internal WebSocketFrame(Fin fin, Opcode opcode, PayloadData payloadData, bool compressed, bool mask) { }

	internal static WebSocketFrame CreateCloseFrame(PayloadData payloadData, bool mask) { }

	private static Byte[] createMaskingKey() { }

	internal static WebSocketFrame CreatePingFrame(bool mask) { }

	private static string dump(WebSocketFrame frame) { }

	internal int get_ExtendedPayloadLengthCount() { }

	internal ulong get_FullPayloadLength() { }

	public bool get_IsClose() { }

	public bool get_IsCompressed() { }

	public bool get_IsContinuation() { }

	public bool get_IsData() { }

	public bool get_IsFinal() { }

	public bool get_IsFragment() { }

	public bool get_IsMasked() { }

	public bool get_IsPing() { }

	public bool get_IsPong() { }

	public bool get_IsText() { }

	public ulong get_Length() { }

	public Opcode get_Opcode() { }

	public PayloadData get_PayloadData() { }

	public Rsv get_Rsv2() { }

	public Rsv get_Rsv3() { }

	public override IEnumerator<Byte> GetEnumerator() { }

	private static string print(WebSocketFrame frame) { }

	public string PrintToString(bool dumped) { }

	private static WebSocketFrame processHeader(Byte[] header) { }

	private static void readExtendedPayloadLengthAsync(Stream stream, WebSocketFrame frame, Action<WebSocketFrame> completed, Action<Exception> error) { }

	internal static void ReadFrameAsync(Stream stream, bool unmask, Action<WebSocketFrame> completed, Action<Exception> error) { }

	private static void readHeaderAsync(Stream stream, Action<WebSocketFrame> completed, Action<Exception> error) { }

	private static void readMaskingKeyAsync(Stream stream, WebSocketFrame frame, Action<WebSocketFrame> completed, Action<Exception> error) { }

	private static void readPayloadDataAsync(Stream stream, WebSocketFrame frame, Action<WebSocketFrame> completed, Action<Exception> error) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public Byte[] ToArray() { }

	public virtual string ToString() { }

	internal void Unmask() { }

}

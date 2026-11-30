namespace WebSocketSharp;

internal class PayloadData : IEnumerable<Byte>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__0 : IEnumerator<Byte>, IEnumerator, IDisposable
	{
		private byte <>2__current; //Field offset: 0x10
		private int <>1__state; //Field offset: 0x14
		public PayloadData <>4__this; //Field offset: 0x18
		public byte <b>5__1; //Field offset: 0x20
		public Byte[] <>7__wrap3; //Field offset: 0x28
		public int <>7__wrap4; //Field offset: 0x30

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
		public <GetEnumerator>d__0(int <>1__state) { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override byte System.Collections.Generic.IEnumerator<System.Byte>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		private override void System.IDisposable.Dispose() { }

	}

	public static readonly PayloadData Empty; //Field offset: 0x0
	public static readonly ulong MaxLength; //Field offset: 0x8
	private Byte[] _data; //Field offset: 0x10
	private long _extDataLength; //Field offset: 0x18
	private long _length; //Field offset: 0x20

	public Byte[] ApplicationData
	{
		 get { } //Length: 162
	}

	internal bool IncludesReservedCloseStatusCode
	{
		internal get { } //Length: 405
	}

	public ulong Length
	{
		 get { } //Length: 7
	}

	private static PayloadData() { }

	internal PayloadData() { }

	internal PayloadData(Byte[] data) { }

	internal PayloadData(Byte[] data, long length) { }

	public Byte[] get_ApplicationData() { }

	internal bool get_IncludesReservedCloseStatusCode() { }

	public ulong get_Length() { }

	public override IEnumerator<Byte> GetEnumerator() { }

	internal void Mask(Byte[] key) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public Byte[] ToArray() { }

	public virtual string ToString() { }

}

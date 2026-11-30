namespace Microsoft.Extensions.Logging;

[DefaultMember("Item")]
[IsReadOnly]
internal struct FormattedLogValues : IReadOnlyList<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<String, Object>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, LogValuesFormatter> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal LogValuesFormatter <.ctor>b__9_0(string f) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__14 : IEnumerator<KeyValuePair`2<String, Object>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<String, Object> <>2__current; //Field offset: 0x18
		public FormattedLogValues <>4__this; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x40

		private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public <GetEnumerator>d__14(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static int _count; //Field offset: 0x0
	private static ConcurrentDictionary<String, LogValuesFormatter> _formatters; //Field offset: 0x8
	private readonly LogValuesFormatter _formatter; //Field offset: 0x0
	private readonly Object[] _values; //Field offset: 0x8
	private readonly string _originalMessage; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 82
	}

	public override KeyValuePair<String, Object> Item
	{
		 get { } //Length: 699
	}

	private static FormattedLogValues() { }

	public FormattedLogValues(string format, Object[] values) { }

	public override int get_Count() { }

	public override KeyValuePair<String, Object> get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__14))]
	public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public virtual string ToString() { }

}

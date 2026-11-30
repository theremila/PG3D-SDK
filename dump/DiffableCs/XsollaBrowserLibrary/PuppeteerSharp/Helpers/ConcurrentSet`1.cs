namespace PuppeteerSharp.Helpers;

[DebuggerDisplay("Count = {Count}")]
internal sealed class ConcurrentSet : ICollection<T>, IEnumerable<T>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumeratorImpl>d__21 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public ConcurrentSet<T> <>4__this; //Field offset: 0x0
		private IEnumerator<KeyValuePair`2<T, Byte>> <>7__wrap1; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetEnumeratorImpl>d__21(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal struct KeyEnumerator
	{
		private readonly IEnumerator<KeyValuePair`2<T, Byte>> _kvpEnumerator; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 240
		}

		internal KeyEnumerator(IEnumerable<KeyValuePair`2<T, Byte>> data) { }

		public T get_Current() { }

		public bool MoveNext() { }

	}

	private readonly ConcurrentDictionary<T, Byte> _dictionary; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 42
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public ConcurrentSet`1() { }

	public bool Add(T value) { }

	public override void Clear() { }

	public override bool Contains(T value) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public KeyEnumerator<T> GetEnumerator() { }

	[IteratorStateMachine(typeof(<GetEnumeratorImpl>d__21))]
	private IEnumerator<T> GetEnumeratorImpl() { }

	public override bool Remove(T value) { }

	private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

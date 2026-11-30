namespace MoonSharp.Interpreter.DataStructs;

[DefaultMember("Item")]
internal class Slice : IEnumerable<T>, IEnumerable, IList<T>, ICollection<T>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__15 : IEnumerator<T>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public Slice<T> <>4__this; //Field offset: 0x0
		private int <i>5__1; //Field offset: 0x0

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
		public <GetEnumerator>d__15(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <System-Collections-IEnumerable-GetEnumerator>d__16 : IEnumerator<Object>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public Slice<T> <>4__this; //Field offset: 0x0
		private int <i>5__1; //Field offset: 0x0

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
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
		public <System-Collections-IEnumerable-GetEnumerator>d__16(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private IList<T> m_SourceList; //Field offset: 0x0
	private int m_From; //Field offset: 0x0
	private int m_Length; //Field offset: 0x0
	private bool m_Reversed; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 4
	}

	public int From
	{
		 get { } //Length: 4
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public override T Item
	{
		 get { } //Length: 116
		 set { } //Length: 236
	}

	public bool Reversed
	{
		 get { } //Length: 5
	}

	public Slice`1(IList<T> list, int from, int length, bool reversed) { }

	public override void Add(T item) { }

	private int CalcRealIndex(int index) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override int get_Count() { }

	public int get_From() { }

	public override bool get_IsReadOnly() { }

	public override T get_Item(int index) { }

	public bool get_Reversed() { }

	public override IEnumerator<T> GetEnumerator() { }

	public override int IndexOf(T item) { }

	public override void Insert(int index, T item) { }

	public override bool Remove(T item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, T value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

	public List<T> ToList() { }

}

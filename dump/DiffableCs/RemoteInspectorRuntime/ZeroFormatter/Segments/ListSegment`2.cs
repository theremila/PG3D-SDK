namespace ZeroFormatter.Segments;

[DefaultMember("Item")]
internal abstract class ListSegment : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__22 : IEnumerator<T>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public ListSegment<TTypeResolver, T> <>4__this; //Field offset: 0x0
		private int <i>5__1; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 41
		}

		[DebuggerHidden]
		public <GetEnumerator>d__22(int <>1__state) { }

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

	protected readonly ArraySegment<Byte> originalBytes; //Field offset: 0x0
	protected readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0
	protected DirtyTracker tracker; //Field offset: 0x0
	protected int length; //Field offset: 0x0
	protected T[] cache; //Field offset: 0x0
	protected Boolean[] isCached; //Field offset: 0x0
	protected bool isAllCached; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 4
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public abstract T Item
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal ListSegment`2(DirtyTracker tracker, int length) { }

	public ListSegment`2(DirtyTracker tracker, ArraySegment<Byte> originalBytes, int length) { }

	public override void Add(T item) { }

	protected void CacheAllWhenNotYet() { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	protected void CreateCacheWhenNotYet() { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public abstract T get_Item(int index) { }

	public override IEnumerator<T> GetEnumerator() { }

	protected abstract int GetOffset(int index) { }

	public override int IndexOf(T item) { }

	public override void Insert(int index, T item) { }

	public override bool Remove(T item) { }

	public override void RemoveAt(int index) { }

	public abstract void set_Item(int index, T value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

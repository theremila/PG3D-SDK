namespace ZeroFormatter.Segments;

[DefaultMember("Item")]
internal sealed class DictionarySegment : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IZeroFormatterSegment, ILazyDictionary<TKey, TValue>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__38 : IEnumerator<KeyValuePair`2<TKey, TValue>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private KeyValuePair<TKey, TValue> <>2__current; //Field offset: 0x0
		public DictionarySegment<TTypeResolver, TKey, TValue> <>4__this; //Field offset: 0x0
		private int <index>5__1; //Field offset: 0x0

		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 172
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 173
		}

		[DebuggerHidden]
		public <GetEnumerator>d__38(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private int count; //Field offset: 0x0
	private IList<Int32> buckets; //Field offset: 0x0
	private IList<DictionaryEntry`3<TTypeResolver, TKey, TValue>> entries; //Field offset: 0x0
	private int freeCount; //Field offset: 0x0
	private int freeList; //Field offset: 0x0
	private DirtyTracker tracker; //Field offset: 0x0
	private ArraySegment<Byte> originalBytes; //Field offset: 0x0
	private readonly IEqualityComparer<TKey> comparer; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 7
	}

	public override TValue Item
	{
		 get { } //Length: 531
		 set { } //Length: 408
	}

	public IEnumerable<TKey> Keys
	{
		 get { } //Length: 73
	}

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		private get { } //Length: 3
	}

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 73
	}

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 73
	}

	public IEnumerable<TValue> Values
	{
		 get { } //Length: 73
	}

	internal DictionarySegment`3(DirtyTracker tracker, int size) { }

	private DictionarySegment`3(DirtyTracker tracker, ArraySegment<Byte> originalBytes) { }

	public override void Add(TKey key, TValue value) { }

	public override bool CanDirectCopy() { }

	public override void Clear() { }

	public override bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	private void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	internal static DictionarySegment<TTypeResolver, TKey, TValue> Create(DirtyTracker tracker, Byte[] bytes, int offset, out int byteSize) { }

	private int FindEntry(TKey key) { }

	public override int get_Count() { }

	public override TValue get_Item(TKey key) { }

	public IEnumerable<TKey> get_Keys() { }

	public IEnumerable<TValue> get_Values() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	private void Insert(TKey key, TValue value, bool add) { }

	public override bool Remove(TKey key) { }

	private void Resize(int newSize) { }

	private void Resize() { }

	public override int Serialize(ref Byte[] bytes, int offset) { }

	public override void set_Item(TKey key, TValue value) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(TKey key, out TValue value) { }

}

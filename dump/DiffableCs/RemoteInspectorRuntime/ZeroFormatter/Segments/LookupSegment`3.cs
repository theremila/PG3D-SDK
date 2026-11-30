namespace ZeroFormatter.Segments;

[DefaultMember("Item")]
internal class LookupSegment : ILookup<TKey, TElement>, IEnumerable<IGrouping`2<TKey, TElement>>, IEnumerable, ILazyLookup<TKey, TElement>, IZeroFormatterSegment
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__14 : IEnumerator<IGrouping`2<TKey, TElement>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private IGrouping<TKey, TElement> <>2__current; //Field offset: 0x0
		public LookupSegment<TTypeResolver, TKey, TElement> <>4__this; //Field offset: 0x0
		private int <i>5__1; //Field offset: 0x0
		private IEnumerator<GroupingSegment`3<TTypeResolver, TKey, TElement>> <>7__wrap1; //Field offset: 0x0

		private override IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.Current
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
		public <GetEnumerator>d__14(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static TElement[] EmptyArray; //Field offset: 0x0
	private readonly IEqualityComparer<TKey> comparer; //Field offset: 0x0
	private int count; //Field offset: 0x0
	private IList<IList`1<GroupingSegment`3<TTypeResolver, TKey, TElement>>> groupings; //Field offset: 0x0
	internal DirtyTracker tracker; //Field offset: 0x0
	private ArraySegment<Byte> originalBytes; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 4
	}

	public override IEnumerable<TElement> Item
	{
		 get { } //Length: 365
	}

	private static LookupSegment`3() { }

	internal LookupSegment`3(ILookup<TKey, TElement> source) { }

	private LookupSegment`3() { }

	public override bool CanDirectCopy() { }

	public override bool Contains(TKey key) { }

	public static LookupSegment<TTypeResolver, TKey, TElement> Create(DirtyTracker tracker, Byte[] bytes, int offset, out int byteSize) { }

	public override int get_Count() { }

	public override IEnumerable<TElement> get_Item(TKey key) { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override IEnumerator<IGrouping`2<TKey, TElement>> GetEnumerator() { }

	private GroupingSegment<TTypeResolver, TKey, TElement> GetGrouping(TKey key, bool create) { }

	public override int Serialize(ref Byte[] bytes, int offset) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

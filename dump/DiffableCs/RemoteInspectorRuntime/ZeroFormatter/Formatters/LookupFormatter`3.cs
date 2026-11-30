namespace ZeroFormatter.Formatters;

internal class LookupFormatter : Formatter<TTypeResolver, ILookup`2<TKey, TElement>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TTypeResolver, TKey, TElement> <>9; //Field offset: 0x0
		public static Func<KeyTuple`2<TKey, TElement>, TKey> <>9__6_0; //Field offset: 0x0
		public static Func<KeyTuple`2<TKey, TElement>, TElement> <>9__6_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TKey <Deserialize>b__6_0(KeyTuple<TKey, TElement> x) { }

		internal TElement <Deserialize>b__6_1(KeyTuple<TKey, TElement> x) { }

	}

	private class DeserializeSequence : IEnumerable<KeyTuple`2<TKey, TElement>>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__7 : IEnumerator<KeyTuple`2<TKey, TElement>>, IDisposable, IEnumerator
		{
			private int <>1__state; //Field offset: 0x0
			private KeyTuple<TKey, TElement> <>2__current; //Field offset: 0x0
			public DeserializeSequence<TTypeResolver, TKey, TElement> <>4__this; //Field offset: 0x0
			private Byte[] <bytes>5__1; //Field offset: 0x0
			private TKey <key>5__2; //Field offset: 0x0
			private int <j>5__3; //Field offset: 0x0
			private int <valuesLength>5__4; //Field offset: 0x0
			private int <i>5__5; //Field offset: 0x0

			private override KeyTuple<TKey, TElement> System.Collections.Generic.IEnumerator<ZeroFormatter.KeyTuple<TKey,TElement>>.Current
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
			public <GetEnumerator>d__7(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override KeyTuple<TKey, TElement> System.Collections.Generic.IEnumerator<ZeroFormatter.KeyTuple<TKey,TElement>>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		public int offset; //Field offset: 0x0
		private readonly Byte[] refBytes; //Field offset: 0x0
		private readonly DirtyTracker tracker; //Field offset: 0x0
		private readonly int length; //Field offset: 0x0
		private readonly Formatter<TTypeResolver, TKey> keyFormatter; //Field offset: 0x0
		private readonly Formatter<TTypeResolver, TElement> valueFormatter; //Field offset: 0x0

		public DeserializeSequence(Byte[] bytes, int offset, DirtyTracker tracker, int length, Formatter<TTypeResolver, TKey> keyFormatter, Formatter<TTypeResolver, TElement> valueFormatter) { }

		public override IEnumerator<KeyTuple`2<TKey, TElement>> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private readonly Formatter<TTypeResolver, TKey> keyFormatter; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, TElement> valueFormatter; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, IEnumerable`1<TElement>> valuesFormatter; //Field offset: 0x0

	public LookupFormatter`3() { }

	public virtual ILookup<TKey, TElement> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, ILookup<TKey, TElement> value) { }

}

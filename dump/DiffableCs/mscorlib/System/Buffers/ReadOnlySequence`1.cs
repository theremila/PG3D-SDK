namespace System.Buffers;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(ReadOnlySequenceDebugView`1))]
[IsReadOnly]
public struct ReadOnlySequence
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static SpanAction<Char, ReadOnlySequence`1<Char>> <>9__33_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <ToString>b__33_0(Span<Char> span, ReadOnlySequence<Char> sequence) { }

	}

	private enum SequenceType : int
	{
		MultiSegment = 0,
		Array = 1,
		MemoryManager = 2,
		String = 3,
		Empty = 4,
	}

	public static readonly ReadOnlySequence<T> Empty; //Field offset: 0x0
	private readonly object _startObject; //Field offset: 0x0
	private readonly object _endObject; //Field offset: 0x0
	private readonly int _startInteger; //Field offset: 0x0
	private readonly int _endInteger; //Field offset: 0x0

	public ReadOnlyMemory<T> First
	{
		 get { } //Length: 162
	}

	public bool IsSingleSegment
	{
		 get { } //Length: 11
	}

	public long Length
	{
		 get { } //Length: 131
	}

	public SequencePosition Start
	{
		 get { } //Length: 42
	}

	private static ReadOnlySequence`1() { }

	private ReadOnlySequence`1(object startSegment, int startIndexAndFlags, object endSegment, int endIndexAndFlags) { }

	public ReadOnlySequence`1(T[] array) { }

	private void BoundsCheck(uint sliceStartIndex, object sliceStartObject, uint sliceEndIndex, object sliceEndObject) { }

	public ReadOnlyMemory<T> get_First() { }

	public bool get_IsSingleSegment() { }

	public long get_Length() { }

	public SequencePosition get_Start() { }

	private static SequencePosition GetEndPosition(ReadOnlySequenceSegment<T> startSegment, object startObject, int startIndex, object endObject, int endIndex, long length) { }

	private ReadOnlyMemory<T> GetFirstBuffer() { }

	private ReadOnlyMemory<T> GetFirstBufferSlow(object startObject, bool isMultiSegment) { }

	private static int GetIndex(in SequencePosition position) { }

	private static int GetIndex(int Integer) { }

	private long GetLength() { }

	private SequenceType<T> GetSequenceType() { }

	private static SequencePosition SeekMultiSegment(ReadOnlySequenceSegment<T> currentSegment, object endObject, int endIndex, long offset, ExceptionArgument argument) { }

	public ReadOnlySequence<T> Slice(SequencePosition start, SequencePosition end) { }

	public ReadOnlySequence<T> Slice(long start, long length) { }

	private ReadOnlySequence<T> SliceImpl(in SequencePosition start, in SequencePosition end) { }

	public virtual string ToString() { }

	public bool TryGet(ref SequencePosition position, out ReadOnlyMemory<T>& memory, bool advance = true) { }

	internal bool TryGetBuffer(in SequencePosition position, out ReadOnlyMemory<T>& memory, out SequencePosition next) { }

	internal bool TryGetString(out string text, out int start, out int length) { }

}

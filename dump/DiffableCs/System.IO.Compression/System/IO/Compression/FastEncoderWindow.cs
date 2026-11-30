namespace System.IO.Compression;

internal sealed class FastEncoderWindow
{
	private const int FastEncoderMatch3DistThreshold; //Field offset: 0x0
	private const int LazyMatchThreshold; //Field offset: 0x0
	private const int NiceLength; //Field offset: 0x0
	private const int FastEncoderHashShift; //Field offset: 0x0
	private const int FastEncoderHashtableSize; //Field offset: 0x0
	private const int FastEncoderHashMask; //Field offset: 0x0
	private const int FastEncoderWindowSize; //Field offset: 0x0
	private const int FastEncoderWindowMask; //Field offset: 0x0
	private const int GoodLength; //Field offset: 0x0
	internal const int MaxMatch; //Field offset: 0x0
	internal const int MinMatch; //Field offset: 0x0
	private const int SearchDepth; //Field offset: 0x0
	private Byte[] _window; //Field offset: 0x10
	private int _bufPos; //Field offset: 0x18
	private int _bufEnd; //Field offset: 0x1C
	private UInt16[] _prev; //Field offset: 0x20
	private UInt16[] _lookup; //Field offset: 0x28

	public int BytesAvailable
	{
		 get { } //Length: 7
	}

	public int FreeWindowSpace
	{
		 get { } //Length: 9
	}

	public DeflateInput UnprocessedInput
	{
		 get { } //Length: 122
	}

	public FastEncoderWindow() { }

	public void CopyBytes(Byte[] inputBuffer, int startIndex, int count) { }

	[Conditional("DEBUG")]
	private void DebugAssertRecalculatedHashesAreEqual(int position1, int position2, string message = "") { }

	[Conditional("DEBUG")]
	private void DebugAssertVerifyHashes() { }

	private int FindMatch(int search, out int matchPos, int searchDepth, int niceLength) { }

	public void FlushWindow() { }

	public int get_BytesAvailable() { }

	public int get_FreeWindowSpace() { }

	public DeflateInput get_UnprocessedInput() { }

	internal bool GetNextSymbolOrMatch(Match match) { }

	private uint HashValue(uint hash, byte b) { }

	private uint InsertString(ref uint hash) { }

	private void InsertStrings(ref uint hash, int matchLen) { }

	public void MoveWindows() { }

	private void ResetWindow() { }

}

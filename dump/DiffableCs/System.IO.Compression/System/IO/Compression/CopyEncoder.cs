namespace System.IO.Compression;

internal sealed class CopyEncoder
{
	private const int PaddingSize; //Field offset: 0x0
	private const int MaxUncompressedBlockSize; //Field offset: 0x0

	public CopyEncoder() { }

	public void GetBlock(DeflateInput input, OutputBuffer output, bool isFinal) { }

	private void WriteLenNLen(ushort len, OutputBuffer output) { }

}

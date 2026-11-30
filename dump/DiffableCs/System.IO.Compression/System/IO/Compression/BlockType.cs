namespace System.IO.Compression;

internal enum BlockType : int
{
	Uncompressed = 0,
	Static = 1,
	Dynamic = 2,
}

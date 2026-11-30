namespace BestHTTP.Decompression.Zlib;

public enum FlushType : int
{
	None = 0,
	Partial = 1,
	Sync = 2,
	Full = 3,
	Finish = 4,
}

namespace System.IO.Compression;

internal enum BrotliEncoderOperation : int
{
	Process = 0,
	Flush = 1,
	Finish = 2,
	EmitMetadata = 3,
}

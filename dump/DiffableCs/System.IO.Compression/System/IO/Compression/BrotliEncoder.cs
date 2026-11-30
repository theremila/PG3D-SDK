namespace System.IO.Compression;

public struct BrotliEncoder : IDisposable
{
	internal SafeBrotliEncoderHandle _state; //Field offset: 0x0
	private bool _disposed; //Field offset: 0x8

	public BrotliEncoder(int quality, int window) { }

	internal OperationStatus Compress(ReadOnlyMemory<Byte> source, Memory<Byte> destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock) { }

	public OperationStatus Compress(ReadOnlySpan<Byte> source, Span<Byte> destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock) { }

	internal OperationStatus Compress(ReadOnlySpan<Byte> source, Span<Byte> destination, out int bytesConsumed, out int bytesWritten, BrotliEncoderOperation operation) { }

	public override void Dispose() { }

	internal void EnsureInitialized() { }

	private void EnsureNotDisposed() { }

	internal OperationStatus Flush(Memory<Byte> destination, out int bytesWritten) { }

	public OperationStatus Flush(Span<Byte> destination, out int bytesWritten) { }

	public static int GetMaxCompressedLength(int length) { }

	internal void InitializeEncoder() { }

	internal void SetQuality(int quality) { }

	internal void SetWindow(int window) { }

	public static bool TryCompress(ReadOnlySpan<Byte> source, Span<Byte> destination, out int bytesWritten) { }

	public static bool TryCompress(ReadOnlySpan<Byte> source, Span<Byte> destination, out int bytesWritten, int quality, int window) { }

}

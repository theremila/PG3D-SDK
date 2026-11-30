//Type is in global namespace

internal static class Interop
{
	public static class Brotli
	{

		internal static SafeBrotliDecoderHandle BrotliDecoderCreateInstance(IntPtr allocFunc, IntPtr freeFunc, IntPtr opaque) { }

		internal static bool BrotliDecoderDecompress(IntPtr availableInput, Byte* inBytes, ref IntPtr availableOutput, Byte* outBytes) { }

		internal static int BrotliDecoderDecompressStream(SafeBrotliDecoderHandle state, ref IntPtr availableIn, Byte** nextIn, ref IntPtr availableOut, Byte** nextOut, out IntPtr totalOut) { }

		internal static void BrotliDecoderDestroyInstance(IntPtr state) { }

		internal static bool BrotliDecoderIsFinished(SafeBrotliDecoderHandle state) { }

		internal static bool BrotliEncoderCompress(int quality, int window, int v, IntPtr availableInput, Byte* inBytes, ref IntPtr availableOutput, Byte* outBytes) { }

		internal static bool BrotliEncoderCompressStream(SafeBrotliEncoderHandle state, BrotliEncoderOperation op, ref IntPtr availableIn, Byte** nextIn, ref IntPtr availableOut, Byte** nextOut, out IntPtr totalOut) { }

		internal static SafeBrotliEncoderHandle BrotliEncoderCreateInstance(IntPtr allocFunc, IntPtr freeFunc, IntPtr opaque) { }

		internal static void BrotliEncoderDestroyInstance(IntPtr state) { }

		internal static bool BrotliEncoderHasMoreOutput(SafeBrotliEncoderHandle state) { }

		internal static bool BrotliEncoderSetParameter(SafeBrotliEncoderHandle state, BrotliEncoderParameter parameter, uint value) { }

	}

	public static class Libraries
	{
		internal const string CompressionNative; //Field offset: 0x0

	}


}

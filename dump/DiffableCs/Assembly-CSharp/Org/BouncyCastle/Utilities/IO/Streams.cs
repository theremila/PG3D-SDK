namespace Org.BouncyCastle.Utilities.IO;

public sealed class Streams
{
	private const int BufferSize; //Field offset: 0x0

	private Streams() { }

	public static void Drain(Stream inStr) { }

	public static void PipeAll(Stream inStr, Stream outStr) { }

	public static long PipeAllLimited(Stream inStr, long limit, Stream outStr) { }

	public static Byte[] ReadAll(Stream inStr) { }

	public static Byte[] ReadAllLimited(Stream inStr, int limit) { }

	public static int ReadFully(Stream inStr, Byte[] buf) { }

	public static int ReadFully(Stream inStr, Byte[] buf, int off, int len) { }

}

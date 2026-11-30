namespace System.Buffers.Binary;

public static class BinaryPrimitives
{

	[CLSCompliant(False)]
	public static uint ReadUInt32LittleEndian(ReadOnlySpan<Byte> source) { }

	public static int ReverseEndianness(int value) { }

	public static long ReverseEndianness(long value) { }

	[CLSCompliant(False)]
	public static ushort ReverseEndianness(ushort value) { }

	[CLSCompliant(False)]
	public static uint ReverseEndianness(uint value) { }

	[CLSCompliant(False)]
	public static ulong ReverseEndianness(ulong value) { }

	[CLSCompliant(False)]
	public static bool TryWriteUInt32BigEndian(Span<Byte> destination, uint value) { }

	[CLSCompliant(False)]
	public static void WriteUInt32BigEndian(Span<Byte> destination, uint value) { }

}

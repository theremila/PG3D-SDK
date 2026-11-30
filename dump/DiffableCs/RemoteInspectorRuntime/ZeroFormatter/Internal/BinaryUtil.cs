namespace ZeroFormatter.Internal;

internal static class BinaryUtil
{
	public static class Duration
	{
		public const int NanosecondsPerSecond; //Field offset: 0x0
		public const int NanosecondsPerTick; //Field offset: 0x0
		public const long MaxSeconds; //Field offset: 0x0
		public const long MinSeconds; //Field offset: 0x0
		internal const int MaxNanoseconds; //Field offset: 0x0
		internal const int MinNanoseconds; //Field offset: 0x0

		internal static bool IsNormalized(long seconds, int nanoseconds) { }

	}

	public static class Timestamp
	{
		internal static readonly DateTime UnixEpoch; //Field offset: 0x0
		internal const long BclSecondsAtUnixEpoch; //Field offset: 0x0
		internal const long UnixSecondsAtBclMaxValue; //Field offset: 0x0
		internal const long UnixSecondsAtBclMinValue; //Field offset: 0x0
		internal const int MaxNanos; //Field offset: 0x0

		private static Timestamp() { }

		internal static bool IsNormalized(long seconds, int nanoseconds) { }

	}


	private static BinaryUtil() { }

	public static void EnsureCapacity(ref Byte[] bytes, int offset, int appendLength) { }

	public static void FastResize(ref Byte[] array, int newSize) { }

	public static bool ReadBoolean(ref Byte[] bytes, int offset) { }

	public static byte ReadByte(ref Byte[] bytes, int offset) { }

	public static Byte[] ReadBytes(ref Byte[] bytes, int offset, int count) { }

	public static char ReadChar(ref Byte[] bytes, int offset) { }

	public static DateTime ReadDateTime(ref Byte[] bytes, int offset) { }

	public static decimal ReadDecimal(ref Byte[] bytes, int offset) { }

	public static double ReadDouble(ref Byte[] bytes, int offset) { }

	public static Guid ReadGuid(ref Byte[] bytes, int offset) { }

	public static short ReadInt16(ref Byte[] bytes, int offset) { }

	public static int ReadInt32(ref Byte[] bytes, int offset) { }

	public static long ReadInt64(ref Byte[] bytes, int offset) { }

	public static sbyte ReadSByte(ref Byte[] bytes, int offset) { }

	public static float ReadSingle(ref Byte[] bytes, int offset) { }

	public static string ReadString(ref Byte[] bytes, int offset, int count) { }

	public static TimeSpan ReadTimeSpan(ref Byte[] bytes, int offset) { }

	public static ushort ReadUInt16(ref Byte[] bytes, int offset) { }

	public static uint ReadUInt32(ref Byte[] bytes, int offset) { }

	public static ulong ReadUInt64(ref Byte[] bytes, int offset) { }

	public static int WriteBoolean(ref Byte[] bytes, int offset, bool value) { }

	public static void WriteBooleanFalseUnsafe(ref Byte[] bytes, int offset) { }

	public static void WriteBooleanTrueUnsafe(ref Byte[] bytes, int offset) { }

	public static void WriteBooleanUnsafe(ref Byte[] bytes, int offset, bool value) { }

	public static int WriteByte(ref Byte[] bytes, int offset, byte value) { }

	public static int WriteBytes(ref Byte[] bytes, int offset, Byte[] value) { }

	public static int WriteChar(ref Byte[] bytes, int offset, char value) { }

	public static int WriteDateTime(ref Byte[] bytes, int offset, DateTime dateTime) { }

	public static int WriteDecimal(ref Byte[] bytes, int offset, decimal value) { }

	public static int WriteDouble(ref Byte[] bytes, int offset, double value) { }

	public static int WriteGuid(ref Byte[] bytes, int offset, Guid value) { }

	public static int WriteInt16(ref Byte[] bytes, int offset, short value) { }

	public static int WriteInt32(ref Byte[] bytes, int offset, int value) { }

	public static void WriteInt32Unsafe(ref Byte[] bytes, int offset, int value) { }

	public static int WriteInt64(ref Byte[] bytes, int offset, long value) { }

	public static int WriteSByte(ref Byte[] bytes, int offset, sbyte value) { }

	public static int WriteSingle(ref Byte[] bytes, int offset, float value) { }

	public static int WriteString(ref Byte[] bytes, int offset, string value) { }

	public static int WriteTimeSpan(ref Byte[] bytes, int offset, TimeSpan timeSpan) { }

	public static int WriteUInt16(ref Byte[] bytes, int offset, ushort value) { }

	public static int WriteUInt32(ref Byte[] bytes, int offset, uint value) { }

	public static int WriteUInt64(ref Byte[] bytes, int offset, ulong value) { }

}

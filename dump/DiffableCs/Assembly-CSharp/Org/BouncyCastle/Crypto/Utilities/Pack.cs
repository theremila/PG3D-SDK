namespace Org.BouncyCastle.Crypto.Utilities;

internal sealed class Pack
{

	private Pack() { }

	internal static ushort BE_To_UInt16(Byte[] bs) { }

	internal static ushort BE_To_UInt16(Byte[] bs, int off) { }

	internal static void BE_To_UInt32(Byte[] bs, int off, UInt32[] ns) { }

	internal static uint BE_To_UInt32(Byte[] bs, int off) { }

	internal static uint BE_To_UInt32(Byte[] bs) { }

	internal static void BE_To_UInt64(Byte[] bs, int off, UInt64[] ns) { }

	internal static ulong BE_To_UInt64(Byte[] bs) { }

	internal static ulong BE_To_UInt64(Byte[] bs, int off) { }

	internal static ushort LE_To_UInt16(Byte[] bs, int off) { }

	internal static ushort LE_To_UInt16(Byte[] bs) { }

	internal static UInt32[] LE_To_UInt32(Byte[] bs, int off, int count) { }

	internal static void LE_To_UInt32(Byte[] bs, int bOff, UInt32[] ns, int nOff, int count) { }

	internal static void LE_To_UInt32(Byte[] bs, int off, UInt32[] ns) { }

	internal static uint LE_To_UInt32(Byte[] bs, int off) { }

	internal static uint LE_To_UInt32(Byte[] bs) { }

	internal static ulong LE_To_UInt64(Byte[] bs) { }

	internal static ulong LE_To_UInt64(Byte[] bs, int off) { }

	internal static void UInt16_To_BE(ushort n, Byte[] bs, int off) { }

	internal static void UInt16_To_BE(ushort n, Byte[] bs) { }

	internal static void UInt16_To_LE(ushort n, Byte[] bs) { }

	internal static void UInt16_To_LE(ushort n, Byte[] bs, int off) { }

	internal static void UInt32_To_BE(uint n, Byte[] bs, int off) { }

	internal static void UInt32_To_BE(uint n, Byte[] bs) { }

	internal static Byte[] UInt32_To_BE(uint n) { }

	internal static void UInt32_To_BE(UInt32[] ns, Byte[] bs, int off) { }

	internal static Byte[] UInt32_To_BE(UInt32[] ns) { }

	internal static void UInt32_To_LE(uint n, Byte[] bs) { }

	internal static void UInt32_To_LE(uint n, Byte[] bs, int off) { }

	internal static void UInt32_To_LE(UInt32[] ns, Byte[] bs, int off) { }

	internal static Byte[] UInt32_To_LE(uint n) { }

	internal static Byte[] UInt32_To_LE(UInt32[] ns) { }

	internal static void UInt64_To_BE(UInt64[] ns, Byte[] bs, int off) { }

	internal static void UInt64_To_BE(ulong n, Byte[] bs) { }

	internal static Byte[] UInt64_To_BE(ulong n) { }

	internal static void UInt64_To_BE(ulong n, Byte[] bs, int off) { }

	internal static Byte[] UInt64_To_BE(UInt64[] ns) { }

	internal static Byte[] UInt64_To_LE(ulong n) { }

	internal static void UInt64_To_LE(ulong n, Byte[] bs) { }

	internal static void UInt64_To_LE(ulong n, Byte[] bs, int off) { }

}

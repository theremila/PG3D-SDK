namespace Org.BouncyCastle.Crypto.Modes.Gcm;

internal abstract class GcmUtilities
{
	private const uint E1; //Field offset: 0x0
	private const ulong E1L; //Field offset: 0x0
	private static readonly UInt32[] LOOKUP; //Field offset: 0x0

	private static GcmUtilities() { }

	protected GcmUtilities() { }

	internal static Byte[] AsBytes(UInt32[] x) { }

	internal static void AsBytes(UInt32[] x, Byte[] z) { }

	internal static Byte[] AsBytes(UInt64[] x) { }

	internal static void AsBytes(UInt64[] x, Byte[] z) { }

	internal static UInt32[] AsUints(Byte[] bs) { }

	internal static void AsUints(Byte[] bs, UInt32[] output) { }

	public static void AsUlongs(Byte[] x, UInt64[] z) { }

	internal static UInt64[] AsUlongs(Byte[] x) { }

	private static UInt32[] GenerateLookup() { }

	internal static void Multiply(Byte[] x, Byte[] y) { }

	internal static void Multiply(UInt32[] x, UInt32[] y) { }

	internal static void Multiply(UInt64[] x, UInt64[] y) { }

	internal static void MultiplyP(UInt32[] x) { }

	internal static void MultiplyP(UInt32[] x, UInt32[] z) { }

	internal static void MultiplyP8(UInt32[] x) { }

	internal static void MultiplyP8(UInt32[] x, UInt32[] y) { }

	internal static Byte[] OneAsBytes() { }

	internal static UInt32[] OneAsUints() { }

	internal static UInt64[] OneAsUlongs() { }

	internal static uint ShiftRight(UInt32[] x, UInt32[] z) { }

	internal static uint ShiftRight(UInt32[] x) { }

	internal static uint ShiftRightN(UInt32[] x, int n, UInt32[] z) { }

	internal static uint ShiftRightN(UInt32[] x, int n) { }

	internal static void Xor(Byte[] x, Byte[] y) { }

	internal static void Xor(Byte[] x, Byte[] y, int yOff, int yLen) { }

	internal static void Xor(Byte[] x, Byte[] y, Byte[] z) { }

	internal static void Xor(UInt32[] x, UInt32[] y) { }

	internal static void Xor(UInt32[] x, UInt32[] y, UInt32[] z) { }

	internal static void Xor(UInt64[] x, UInt64[] y) { }

	internal static void Xor(UInt64[] x, UInt64[] y, UInt64[] z) { }

}

namespace Org.BouncyCastle.Math.Raw;

internal abstract class Interleave
{
	private const ulong M32; //Field offset: 0x0
	private const ulong M64; //Field offset: 0x0

	protected Interleave() { }

	internal static uint Expand16to32(uint x) { }

	internal static ulong Expand32to64(uint x) { }

	internal static void Expand64To128(ulong x, UInt64[] z, int zOff) { }

	internal static uint Expand8to16(uint x) { }

	internal static ulong Unshuffle(ulong x) { }

}

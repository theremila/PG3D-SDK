namespace Org.BouncyCastle.Utilities.Zlib;

internal sealed class StaticTree
{
	private const int MAX_BITS; //Field offset: 0x0
	private const int BL_CODES; //Field offset: 0x0
	private const int D_CODES; //Field offset: 0x0
	private const int LITERALS; //Field offset: 0x0
	private const int LENGTH_CODES; //Field offset: 0x0
	private const int L_CODES; //Field offset: 0x0
	internal const int MAX_BL_BITS; //Field offset: 0x0
	internal static readonly Int16[] static_ltree; //Field offset: 0x0
	internal static readonly Int16[] static_dtree; //Field offset: 0x8
	internal static readonly StaticTree static_l_desc; //Field offset: 0x10
	internal static readonly StaticTree static_d_desc; //Field offset: 0x18
	internal static readonly StaticTree static_bl_desc; //Field offset: 0x20
	internal Int16[] static_tree; //Field offset: 0x10
	internal Int32[] extra_bits; //Field offset: 0x18
	internal int extra_base; //Field offset: 0x20
	internal int elems; //Field offset: 0x24
	internal int max_length; //Field offset: 0x28

	private static StaticTree() { }

	internal StaticTree(Int16[] static_tree, Int32[] extra_bits, int extra_base, int elems, int max_length) { }

}

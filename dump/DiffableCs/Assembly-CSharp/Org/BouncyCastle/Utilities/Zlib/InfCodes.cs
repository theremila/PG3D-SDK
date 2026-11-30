namespace Org.BouncyCastle.Utilities.Zlib;

internal sealed class InfCodes
{
	private static readonly Int32[] inflate_mask; //Field offset: 0x0
	private const int BADCODE; //Field offset: 0x0
	private const int END; //Field offset: 0x0
	private const int WASH; //Field offset: 0x0
	private const int COPY; //Field offset: 0x0
	private const int DISTEXT; //Field offset: 0x0
	private const int DIST; //Field offset: 0x0
	private const int LENEXT; //Field offset: 0x0
	private const int LEN; //Field offset: 0x0
	private const int START; //Field offset: 0x0
	private const int LIT; //Field offset: 0x0
	private const int Z_BUF_ERROR; //Field offset: 0x0
	private const int Z_MEM_ERROR; //Field offset: 0x0
	private const int Z_DATA_ERROR; //Field offset: 0x0
	private const int Z_STREAM_ERROR; //Field offset: 0x0
	private const int Z_ERRNO; //Field offset: 0x0
	private const int Z_VERSION_ERROR; //Field offset: 0x0
	private const int Z_NEED_DICT; //Field offset: 0x0
	private const int Z_STREAM_END; //Field offset: 0x0
	private const int Z_OK; //Field offset: 0x0
	private int mode; //Field offset: 0x10
	private int len; //Field offset: 0x14
	private Int32[] tree; //Field offset: 0x18
	private int tree_index; //Field offset: 0x20
	private int need; //Field offset: 0x24
	private int lit; //Field offset: 0x28
	private int get; //Field offset: 0x2C
	private int dist; //Field offset: 0x30
	private byte lbits; //Field offset: 0x34
	private byte dbits; //Field offset: 0x35
	private Int32[] ltree; //Field offset: 0x38
	private int ltree_index; //Field offset: 0x40
	private Int32[] dtree; //Field offset: 0x48
	private int dtree_index; //Field offset: 0x50

	private static InfCodes() { }

	internal InfCodes() { }

	internal void free(ZStream z) { }

	internal int inflate_fast(int bl, int bd, Int32[] tl, int tl_index, Int32[] td, int td_index, InfBlocks s, ZStream z) { }

	internal void init(int bl, int bd, Int32[] tl, int tl_index, Int32[] td, int td_index, ZStream z) { }

	internal int proc(InfBlocks s, ZStream z, int r) { }

}

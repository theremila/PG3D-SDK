namespace Org.BouncyCastle.Utilities.Zlib;

internal sealed class InfBlocks
{
	private const int MANY; //Field offset: 0x0
	private const int BAD; //Field offset: 0x0
	private const int DRY; //Field offset: 0x0
	private const int CODES; //Field offset: 0x0
	private const int DTREE; //Field offset: 0x0
	private const int BTREE; //Field offset: 0x0
	private const int TABLE; //Field offset: 0x0
	private const int STORED; //Field offset: 0x0
	private const int LENS; //Field offset: 0x0
	private const int TYPE; //Field offset: 0x0
	private const int Z_VERSION_ERROR; //Field offset: 0x0
	private const int DONE; //Field offset: 0x0
	private const int Z_MEM_ERROR; //Field offset: 0x0
	private const int Z_DATA_ERROR; //Field offset: 0x0
	private const int Z_STREAM_ERROR; //Field offset: 0x0
	private const int Z_ERRNO; //Field offset: 0x0
	private const int Z_NEED_DICT; //Field offset: 0x0
	private const int Z_STREAM_END; //Field offset: 0x0
	private const int Z_OK; //Field offset: 0x0
	private const int Z_BUF_ERROR; //Field offset: 0x0
	private static readonly Int32[] inflate_mask; //Field offset: 0x0
	private static readonly Int32[] border; //Field offset: 0x8
	internal int mode; //Field offset: 0x10
	internal int left; //Field offset: 0x14
	internal int table; //Field offset: 0x18
	internal int index; //Field offset: 0x1C
	internal Int32[] blens; //Field offset: 0x20
	internal Int32[] bb; //Field offset: 0x28
	internal Int32[] tb; //Field offset: 0x30
	internal InfCodes codes; //Field offset: 0x38
	private int last; //Field offset: 0x40
	internal int bitk; //Field offset: 0x44
	internal int bitb; //Field offset: 0x48
	internal Int32[] hufts; //Field offset: 0x50
	internal Byte[] window; //Field offset: 0x58
	internal int end; //Field offset: 0x60
	internal int read; //Field offset: 0x64
	internal int write; //Field offset: 0x68
	internal object checkfn; //Field offset: 0x70
	internal long check; //Field offset: 0x78
	internal InfTree inftree; //Field offset: 0x80

	private static InfBlocks() { }

	internal InfBlocks(ZStream z, object checkfn, int w) { }

	internal void free(ZStream z) { }

	internal int inflate_flush(ZStream z, int r) { }

	internal int proc(ZStream z, int r) { }

	internal void reset(ZStream z, Int64[] c) { }

	internal void set_dictionary(Byte[] d, int start, int n) { }

	internal int sync_point() { }

}

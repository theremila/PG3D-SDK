namespace Org.BouncyCastle.Utilities.Zlib;

public sealed class ZStream
{
	private const int MAX_WBITS; //Field offset: 0x0
	private const int Z_VERSION_ERROR; //Field offset: 0x0
	private const int Z_MEM_ERROR; //Field offset: 0x0
	private const int Z_DATA_ERROR; //Field offset: 0x0
	private const int Z_STREAM_ERROR; //Field offset: 0x0
	private const int Z_ERRNO; //Field offset: 0x0
	private const int Z_NEED_DICT; //Field offset: 0x0
	private const int Z_STREAM_END; //Field offset: 0x0
	private const int Z_BUF_ERROR; //Field offset: 0x0
	private const int MAX_MEM_LEVEL; //Field offset: 0x0
	private const int Z_FINISH; //Field offset: 0x0
	private const int Z_FULL_FLUSH; //Field offset: 0x0
	private const int Z_SYNC_FLUSH; //Field offset: 0x0
	private const int Z_PARTIAL_FLUSH; //Field offset: 0x0
	private const int Z_NO_FLUSH; //Field offset: 0x0
	private const int Z_OK; //Field offset: 0x0
	private const int DEF_WBITS; //Field offset: 0x0
	public Byte[] next_in; //Field offset: 0x10
	public int next_in_index; //Field offset: 0x18
	public int avail_in; //Field offset: 0x1C
	public long total_in; //Field offset: 0x20
	public Byte[] next_out; //Field offset: 0x28
	public int next_out_index; //Field offset: 0x30
	public int avail_out; //Field offset: 0x34
	public long total_out; //Field offset: 0x38
	public string msg; //Field offset: 0x40
	internal Deflate dstate; //Field offset: 0x48
	internal Inflate istate; //Field offset: 0x50
	internal int data_type; //Field offset: 0x58
	public long adler; //Field offset: 0x60
	internal Adler32 _adler; //Field offset: 0x68

	public ZStream() { }

	public int deflate(int flush) { }

	public int deflateEnd() { }

	public int deflateInit(int level, int bits, bool nowrap) { }

	public int deflateInit(int level, int bits) { }

	public int deflateInit(int level) { }

	public int deflateInit(int level, bool nowrap) { }

	public int deflateParams(int level, int strategy) { }

	public int deflateSetDictionary(Byte[] dictionary, int dictLength) { }

	internal void flush_pending() { }

	public void free() { }

	public int inflate(int f) { }

	public int inflateEnd() { }

	public int inflateInit(int w, bool nowrap) { }

	public int inflateInit(int w) { }

	public int inflateInit(bool nowrap) { }

	public int inflateInit() { }

	public int inflateSetDictionary(Byte[] dictionary, int dictLength) { }

	public int inflateSync() { }

	internal int read_buf(Byte[] buf, int start, int size) { }

}

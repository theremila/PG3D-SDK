namespace Org.BouncyCastle.Utilities.Zlib;

internal sealed class Inflate
{
	private const int MAX_WBITS; //Field offset: 0x0
	private const int BAD; //Field offset: 0x0
	private const int DONE; //Field offset: 0x0
	private const int CHECK1; //Field offset: 0x0
	private const int CHECK2; //Field offset: 0x0
	private const int CHECK3; //Field offset: 0x0
	private const int CHECK4; //Field offset: 0x0
	private const int BLOCKS; //Field offset: 0x0
	private const int DICT0; //Field offset: 0x0
	private const int DICT1; //Field offset: 0x0
	private const int DICT2; //Field offset: 0x0
	private const int DICT3; //Field offset: 0x0
	private const int FLAG; //Field offset: 0x0
	private const int METHOD; //Field offset: 0x0
	private const int Z_VERSION_ERROR; //Field offset: 0x0
	private const int DICT4; //Field offset: 0x0
	private const int Z_MEM_ERROR; //Field offset: 0x0
	private const int PRESET_DICT; //Field offset: 0x0
	internal const int Z_NO_FLUSH; //Field offset: 0x0
	internal const int Z_PARTIAL_FLUSH; //Field offset: 0x0
	private const int Z_BUF_ERROR; //Field offset: 0x0
	internal const int Z_FULL_FLUSH; //Field offset: 0x0
	internal const int Z_FINISH; //Field offset: 0x0
	private const int Z_DEFLATED; //Field offset: 0x0
	internal const int Z_SYNC_FLUSH; //Field offset: 0x0
	private const int Z_STREAM_END; //Field offset: 0x0
	private const int Z_NEED_DICT; //Field offset: 0x0
	private const int Z_ERRNO; //Field offset: 0x0
	private const int Z_STREAM_ERROR; //Field offset: 0x0
	private const int Z_DATA_ERROR; //Field offset: 0x0
	private const int Z_OK; //Field offset: 0x0
	private static readonly Byte[] mark; //Field offset: 0x0
	internal int mode; //Field offset: 0x10
	internal int method; //Field offset: 0x14
	internal Int64[] was; //Field offset: 0x18
	internal long need; //Field offset: 0x20
	internal int marker; //Field offset: 0x28
	internal int nowrap; //Field offset: 0x2C
	internal int wbits; //Field offset: 0x30
	internal InfBlocks blocks; //Field offset: 0x38

	private static Inflate() { }

	public Inflate() { }

	internal int inflate(ZStream z, int f) { }

	internal int inflateEnd(ZStream z) { }

	internal int inflateInit(ZStream z, int w) { }

	internal int inflateReset(ZStream z) { }

	internal int inflateSetDictionary(ZStream z, Byte[] dictionary, int dictLength) { }

	internal int inflateSync(ZStream z) { }

	internal int inflateSyncPoint(ZStream z) { }

}

namespace Org.BouncyCastle.Utilities.Zlib;

public sealed class Deflate
{
	public class Config
	{
		internal int good_length; //Field offset: 0x10
		internal int max_lazy; //Field offset: 0x14
		internal int nice_length; //Field offset: 0x18
		internal int max_chain; //Field offset: 0x1C
		internal int func; //Field offset: 0x20

		internal Config(int good_length, int max_lazy, int nice_length, int max_chain, int func) { }

	}

	private const int MAX_MEM_LEVEL; //Field offset: 0x0
	private const int Z_VERSION_ERROR; //Field offset: 0x0
	private const int INIT_STATE; //Field offset: 0x0
	private const int BUSY_STATE; //Field offset: 0x0
	private const int FINISH_STATE; //Field offset: 0x0
	private const int Z_DEFLATED; //Field offset: 0x0
	private const int STORED_BLOCK; //Field offset: 0x0
	private const int STATIC_TREES; //Field offset: 0x0
	private const int DYN_TREES; //Field offset: 0x0
	private const int Z_BINARY; //Field offset: 0x0
	private const int Z_ASCII; //Field offset: 0x0
	private const int Z_UNKNOWN; //Field offset: 0x0
	private const int Z_BUF_ERROR; //Field offset: 0x0
	private const int Buf_size; //Field offset: 0x0
	private const int REPZ_3_10; //Field offset: 0x0
	private const int REPZ_11_138; //Field offset: 0x0
	private const int MIN_MATCH; //Field offset: 0x0
	private const int MAX_MATCH; //Field offset: 0x0
	private const int MIN_LOOKAHEAD; //Field offset: 0x0
	private const int MAX_BITS; //Field offset: 0x0
	private const int D_CODES; //Field offset: 0x0
	private const int BL_CODES; //Field offset: 0x0
	private const int LENGTH_CODES; //Field offset: 0x0
	private const int LITERALS; //Field offset: 0x0
	private const int L_CODES; //Field offset: 0x0
	private const int REP_3_6; //Field offset: 0x0
	private const int Z_MEM_ERROR; //Field offset: 0x0
	private const int Z_DATA_ERROR; //Field offset: 0x0
	private const int Z_STREAM_ERROR; //Field offset: 0x0
	private const int Z_DEFAULT_COMPRESSION; //Field offset: 0x0
	private const int MAX_WBITS; //Field offset: 0x0
	private const int DEF_MEM_LEVEL; //Field offset: 0x0
	private const int STORED; //Field offset: 0x0
	private const int FAST; //Field offset: 0x0
	private const int SLOW; //Field offset: 0x0
	private static readonly Config[] config_table; //Field offset: 0x0
	private const int NeedMore; //Field offset: 0x0
	private const int BlockDone; //Field offset: 0x0
	private const int FinishStarted; //Field offset: 0x0
	private const int FinishDone; //Field offset: 0x0
	private const int HEAP_SIZE; //Field offset: 0x0
	private const int PRESET_DICT; //Field offset: 0x0
	private const int Z_HUFFMAN_ONLY; //Field offset: 0x0
	private const int Z_DEFAULT_STRATEGY; //Field offset: 0x0
	private const int Z_NO_FLUSH; //Field offset: 0x0
	private const int Z_PARTIAL_FLUSH; //Field offset: 0x0
	private const int Z_SYNC_FLUSH; //Field offset: 0x0
	private const int Z_FULL_FLUSH; //Field offset: 0x0
	private const int Z_FINISH; //Field offset: 0x0
	private const int Z_OK; //Field offset: 0x0
	private const int Z_STREAM_END; //Field offset: 0x0
	private const int Z_NEED_DICT; //Field offset: 0x0
	private const int Z_ERRNO; //Field offset: 0x0
	private const int Z_FILTERED; //Field offset: 0x0
	private const int END_BLOCK; //Field offset: 0x0
	private static readonly String[] z_errmsg; //Field offset: 0x8
	internal ZStream strm; //Field offset: 0x10
	internal int status; //Field offset: 0x18
	internal Byte[] pending_buf; //Field offset: 0x20
	internal int pending_buf_size; //Field offset: 0x28
	internal int pending_out; //Field offset: 0x2C
	internal int pending; //Field offset: 0x30
	internal int noheader; //Field offset: 0x34
	internal byte data_type; //Field offset: 0x38
	internal byte method; //Field offset: 0x39
	internal int last_flush; //Field offset: 0x3C
	internal int w_size; //Field offset: 0x40
	internal int w_bits; //Field offset: 0x44
	internal int w_mask; //Field offset: 0x48
	internal Byte[] window; //Field offset: 0x50
	internal int window_size; //Field offset: 0x58
	internal Int16[] prev; //Field offset: 0x60
	internal Int16[] head; //Field offset: 0x68
	internal int ins_h; //Field offset: 0x70
	internal int hash_size; //Field offset: 0x74
	internal int hash_bits; //Field offset: 0x78
	internal int hash_mask; //Field offset: 0x7C
	internal int hash_shift; //Field offset: 0x80
	internal int block_start; //Field offset: 0x84
	internal int match_length; //Field offset: 0x88
	internal int prev_match; //Field offset: 0x8C
	internal int match_available; //Field offset: 0x90
	internal int strstart; //Field offset: 0x94
	internal int match_start; //Field offset: 0x98
	internal int lookahead; //Field offset: 0x9C
	internal int prev_length; //Field offset: 0xA0
	internal int max_chain_length; //Field offset: 0xA4
	internal int max_lazy_match; //Field offset: 0xA8
	internal int level; //Field offset: 0xAC
	internal int strategy; //Field offset: 0xB0
	internal int good_match; //Field offset: 0xB4
	internal int nice_match; //Field offset: 0xB8
	internal Int16[] dyn_ltree; //Field offset: 0xC0
	internal Int16[] dyn_dtree; //Field offset: 0xC8
	internal Int16[] bl_tree; //Field offset: 0xD0
	internal ZTree l_desc; //Field offset: 0xD8
	internal ZTree d_desc; //Field offset: 0xE0
	internal ZTree bl_desc; //Field offset: 0xE8
	internal Int16[] bl_count; //Field offset: 0xF0
	internal Int32[] heap; //Field offset: 0xF8
	internal int heap_len; //Field offset: 0x100
	internal int heap_max; //Field offset: 0x104
	internal Byte[] depth; //Field offset: 0x108
	internal int l_buf; //Field offset: 0x110
	internal int lit_bufsize; //Field offset: 0x114
	internal int last_lit; //Field offset: 0x118
	internal int d_buf; //Field offset: 0x11C
	internal int opt_len; //Field offset: 0x120
	internal int static_len; //Field offset: 0x124
	internal int matches; //Field offset: 0x128
	internal int last_eob_len; //Field offset: 0x12C
	internal uint bi_buf; //Field offset: 0x130
	internal int bi_valid; //Field offset: 0x134

	internal void _tr_align() { }

	internal void _tr_flush_block(int buf, int stored_len, bool eof) { }

	internal void _tr_stored_block(int buf, int stored_len, bool eof) { }

	internal bool _tr_tally(int dist, int lc) { }

	private static Deflate() { }

	internal Deflate() { }

	internal void bi_flush() { }

	internal void bi_windup() { }

	internal int build_bl_tree() { }

	internal void compress_block(Int16[] ltree, Int16[] dtree) { }

	internal void copy_block(int buf, int len, bool header) { }

	internal int deflate(ZStream strm, int flush) { }

	internal int deflate_fast(int flush) { }

	internal int deflate_slow(int flush) { }

	internal int deflate_stored(int flush) { }

	internal int deflateEnd() { }

	internal int deflateInit(ZStream strm, int level) { }

	internal int deflateInit(ZStream strm, int level, int bits) { }

	internal int deflateInit2(ZStream strm, int level, int method, int windowBits, int memLevel, int strategy) { }

	internal int deflateParams(ZStream strm, int _level, int _strategy) { }

	internal int deflateReset(ZStream strm) { }

	internal int deflateSetDictionary(ZStream strm, Byte[] dictionary, int dictLength) { }

	internal void fill_window() { }

	internal void flush_block_only(bool eof) { }

	internal void init_block() { }

	internal void lm_init() { }

	internal int longest_match(int cur_match) { }

	internal void pqdownheap(Int16[] tree, int k) { }

	internal void put_byte(byte c) { }

	internal void put_byte(Byte[] p, int start, int len) { }

	internal void put_short(int w) { }

	internal void putShortMSB(int b) { }

	internal void scan_tree(Int16[] tree, int max_code) { }

	internal void send_all_trees(int lcodes, int dcodes, int blcodes) { }

	internal void send_bits(int val, int length) { }

	internal void send_code(int c, Int16[] tree) { }

	internal void send_tree(Int16[] tree, int max_code) { }

	internal void set_data_type() { }

	internal static bool smaller(Int16[] tree, int n, int m, Byte[] depth) { }

	internal void tr_init() { }

}

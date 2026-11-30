namespace Org.BouncyCastle.Crypto.Modes;

public class OcbBlockCipher : IAeadBlockCipher
{
	private const int BLOCK_SIZE; //Field offset: 0x0
	private readonly IBlockCipher hashCipher; //Field offset: 0x10
	private readonly IBlockCipher mainCipher; //Field offset: 0x18
	private bool forEncryption; //Field offset: 0x20
	private int macSize; //Field offset: 0x24
	private Byte[] initialAssociatedText; //Field offset: 0x28
	private IList L; //Field offset: 0x30
	private Byte[] L_Asterisk; //Field offset: 0x38
	private Byte[] L_Dollar; //Field offset: 0x40
	private Byte[] KtopInput; //Field offset: 0x48
	private Byte[] Stretch; //Field offset: 0x50
	private Byte[] OffsetMAIN_0; //Field offset: 0x58
	private Byte[] hashBlock; //Field offset: 0x60
	private Byte[] mainBlock; //Field offset: 0x68
	private int hashBlockPos; //Field offset: 0x70
	private int mainBlockPos; //Field offset: 0x74
	private long hashBlockCount; //Field offset: 0x78
	private long mainBlockCount; //Field offset: 0x80
	private Byte[] OffsetHASH; //Field offset: 0x88
	private Byte[] Sum; //Field offset: 0x90
	private Byte[] OffsetMAIN; //Field offset: 0x98
	private Byte[] Checksum; //Field offset: 0xA0
	private Byte[] macBlock; //Field offset: 0xA8

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	public OcbBlockCipher(IBlockCipher hashCipher, IBlockCipher mainCipher) { }

	protected override void Clear(Byte[] bs) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetBlockSize() { }

	protected override Byte[] GetLSub(int n) { }

	public override Byte[] GetMac() { }

	public override int GetOutputSize(int len) { }

	public override IBlockCipher GetUnderlyingCipher() { }

	public override int GetUpdateOutputSize(int len) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	protected static Byte[] OCB_double(Byte[] block) { }

	protected static void OCB_extend(Byte[] block, int pos) { }

	protected static int OCB_ntz(long x) { }

	public override void ProcessAadByte(byte input) { }

	public override void ProcessAadBytes(Byte[] input, int off, int len) { }

	public override int ProcessByte(byte input, Byte[] output, int outOff) { }

	public override int ProcessBytes(Byte[] input, int inOff, int len, Byte[] output, int outOff) { }

	protected override void ProcessHashBlock() { }

	protected override void ProcessMainBlock(Byte[] output, int outOff) { }

	protected override int ProcessNonce(Byte[] N) { }

	protected override void Reset(bool clearMac) { }

	public override void Reset() { }

	protected static int ShiftLeft(Byte[] block, Byte[] output) { }

	protected override void UpdateHASH(Byte[] LSub) { }

	protected static void Xor(Byte[] block, Byte[] val) { }

}

namespace Org.BouncyCastle.Crypto.Modes;

public class GcmBlockCipher : IAeadBlockCipher
{
	private const int BlockSize; //Field offset: 0x0
	private readonly IBlockCipher cipher; //Field offset: 0x10
	private readonly IGcmMultiplier multiplier; //Field offset: 0x18
	private IGcmExponentiator exp; //Field offset: 0x20
	private bool forEncryption; //Field offset: 0x28
	private int macSize; //Field offset: 0x2C
	private Byte[] nonce; //Field offset: 0x30
	private Byte[] initialAssociatedText; //Field offset: 0x38
	private Byte[] H; //Field offset: 0x40
	private Byte[] J0; //Field offset: 0x48
	private Byte[] bufBlock; //Field offset: 0x50
	private Byte[] macBlock; //Field offset: 0x58
	private Byte[] S; //Field offset: 0x60
	private Byte[] S_at; //Field offset: 0x68
	private Byte[] S_atPre; //Field offset: 0x70
	private Byte[] counter; //Field offset: 0x78
	private uint blocksRemaining; //Field offset: 0x80
	private int bufOff; //Field offset: 0x84
	private ulong totalLength; //Field offset: 0x88
	private Byte[] atBlock; //Field offset: 0x90
	private int atBlockPos; //Field offset: 0x98
	private ulong atLength; //Field offset: 0xA0
	private ulong atLengthPre; //Field offset: 0xA8

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	public GcmBlockCipher(IBlockCipher c) { }

	public GcmBlockCipher(IBlockCipher c, IGcmMultiplier m) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	private void gCTRBlock(Byte[] block, Byte[] output, int outOff) { }

	private void gCTRPartial(Byte[] buf, int off, int len, Byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetBlockSize() { }

	public override Byte[] GetMac() { }

	private Byte[] GetNextCounterBlock() { }

	public override int GetOutputSize(int len) { }

	public override IBlockCipher GetUnderlyingCipher() { }

	public override int GetUpdateOutputSize(int len) { }

	private void gHASH(Byte[] Y, Byte[] b, int len) { }

	private void gHASHBlock(Byte[] Y, Byte[] b) { }

	private void gHASHPartial(Byte[] Y, Byte[] b, int off, int len) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	private void InitCipher() { }

	private void OutputBlock(Byte[] output, int offset) { }

	public override void ProcessAadByte(byte input) { }

	public override void ProcessAadBytes(Byte[] inBytes, int inOff, int len) { }

	public override int ProcessByte(byte input, Byte[] output, int outOff) { }

	public override int ProcessBytes(Byte[] input, int inOff, int len, Byte[] output, int outOff) { }

	public override void Reset() { }

	private void Reset(bool clearMac) { }

}

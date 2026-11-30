namespace Org.BouncyCastle.Crypto.Modes;

public class EaxBlockCipher : IAeadBlockCipher
{
	private enum Tag : byte
	{
		N = 0,
		H = 1,
		C = 2,
	}

	private SicBlockCipher cipher; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18
	private int blockSize; //Field offset: 0x1C
	private IMac mac; //Field offset: 0x20
	private Byte[] nonceMac; //Field offset: 0x28
	private Byte[] associatedTextMac; //Field offset: 0x30
	private Byte[] macBlock; //Field offset: 0x38
	private int macSize; //Field offset: 0x40
	private Byte[] bufBlock; //Field offset: 0x48
	private int bufOff; //Field offset: 0x50
	private bool cipherInitialized; //Field offset: 0x54
	private Byte[] initialAssociatedText; //Field offset: 0x58

	public override string AlgorithmName
	{
		 get { } //Length: 127
	}

	public EaxBlockCipher(IBlockCipher cipher) { }

	private void CalculateMac() { }

	public override int DoFinal(Byte[] outBytes, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetBlockSize() { }

	public override Byte[] GetMac() { }

	public override int GetOutputSize(int len) { }

	public override IBlockCipher GetUnderlyingCipher() { }

	public override int GetUpdateOutputSize(int len) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	private void InitCipher() { }

	private int Process(byte b, Byte[] outBytes, int outOff) { }

	public override void ProcessAadByte(byte input) { }

	public override void ProcessAadBytes(Byte[] inBytes, int inOff, int len) { }

	public override int ProcessByte(byte input, Byte[] outBytes, int outOff) { }

	public override int ProcessBytes(Byte[] inBytes, int inOff, int len, Byte[] outBytes, int outOff) { }

	private void Reset(bool clearMac) { }

	public override void Reset() { }

	private bool VerifyMac(Byte[] mac, int off) { }

}

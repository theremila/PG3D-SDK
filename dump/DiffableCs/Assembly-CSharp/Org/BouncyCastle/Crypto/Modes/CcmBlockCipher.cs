namespace Org.BouncyCastle.Crypto.Modes;

public class CcmBlockCipher : IAeadBlockCipher
{
	private static readonly int BlockSize; //Field offset: 0x0
	private readonly IBlockCipher cipher; //Field offset: 0x10
	private readonly Byte[] macBlock; //Field offset: 0x18
	private bool forEncryption; //Field offset: 0x20
	private Byte[] nonce; //Field offset: 0x28
	private Byte[] initialAssociatedText; //Field offset: 0x30
	private int macSize; //Field offset: 0x38
	private ICipherParameters keyParam; //Field offset: 0x40
	private readonly MemoryStream associatedText; //Field offset: 0x48
	private readonly MemoryStream data; //Field offset: 0x50

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	private static CcmBlockCipher() { }

	public CcmBlockCipher(IBlockCipher cipher) { }

	private int CalculateMac(Byte[] data, int dataOff, int dataLen, Byte[] macBlock) { }

	public override int DoFinal(Byte[] outBytes, int outOff) { }

	public override string get_AlgorithmName() { }

	private int GetAssociatedTextLength() { }

	public override int GetBlockSize() { }

	public override Byte[] GetMac() { }

	public override int GetOutputSize(int len) { }

	public override IBlockCipher GetUnderlyingCipher() { }

	public override int GetUpdateOutputSize(int len) { }

	private bool HasAssociatedText() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override void ProcessAadByte(byte input) { }

	public override void ProcessAadBytes(Byte[] inBytes, int inOff, int len) { }

	public override int ProcessByte(byte input, Byte[] outBytes, int outOff) { }

	public override int ProcessBytes(Byte[] inBytes, int inOff, int inLen, Byte[] outBytes, int outOff) { }

	public override Byte[] ProcessPacket(Byte[] input, int inOff, int inLen) { }

	public override int ProcessPacket(Byte[] input, int inOff, int inLen, Byte[] output, int outOff) { }

	public override void Reset() { }

}

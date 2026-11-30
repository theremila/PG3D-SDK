namespace Org.BouncyCastle.Crypto.Encodings;

public class ISO9796d1Encoding : IAsymmetricBlockCipher
{
	private static readonly BigInteger Sixteen; //Field offset: 0x0
	private static readonly BigInteger Six; //Field offset: 0x8
	private static readonly Byte[] shadows; //Field offset: 0x10
	private static readonly Byte[] inverse; //Field offset: 0x18
	private readonly IAsymmetricBlockCipher engine; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18
	private int bitSize; //Field offset: 0x1C
	private int padBits; //Field offset: 0x20
	private BigInteger modulus; //Field offset: 0x28

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	private static ISO9796d1Encoding() { }

	public ISO9796d1Encoding(IAsymmetricBlockCipher cipher) { }

	private Byte[] DecodeBlock(Byte[] input, int inOff, int inLen) { }

	private Byte[] EncodeBlock(Byte[] input, int inOff, int inLen) { }

	public override string get_AlgorithmName() { }

	public override int GetInputBlockSize() { }

	public override int GetOutputBlockSize() { }

	public int GetPadBits() { }

	public IAsymmetricBlockCipher GetUnderlyingCipher() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override Byte[] ProcessBlock(Byte[] input, int inOff, int length) { }

	public void SetPadBits(int padBits) { }

}

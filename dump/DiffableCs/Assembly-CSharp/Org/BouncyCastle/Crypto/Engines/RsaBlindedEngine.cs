namespace Org.BouncyCastle.Crypto.Engines;

public class RsaBlindedEngine : IAsymmetricBlockCipher
{
	private readonly RsaCoreEngine core; //Field offset: 0x10
	private RsaKeyParameters key; //Field offset: 0x18
	private SecureRandom random; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public RsaBlindedEngine() { }

	public override string get_AlgorithmName() { }

	public override int GetInputBlockSize() { }

	public override int GetOutputBlockSize() { }

	public override void Init(bool forEncryption, ICipherParameters param) { }

	public override Byte[] ProcessBlock(Byte[] inBuf, int inOff, int inLen) { }

}

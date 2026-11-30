namespace Org.BouncyCastle.Crypto.Encodings;

public class OaepEncoding : IAsymmetricBlockCipher
{
	private Byte[] defHash; //Field offset: 0x10
	private IDigest hash; //Field offset: 0x18
	private IDigest mgf1Hash; //Field offset: 0x20
	private IAsymmetricBlockCipher engine; //Field offset: 0x28
	private SecureRandom random; //Field offset: 0x30
	private bool forEncryption; //Field offset: 0x38

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	public OaepEncoding(IAsymmetricBlockCipher cipher) { }

	public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash) { }

	public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash, Byte[] encodingParams) { }

	public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash, IDigest mgf1Hash, Byte[] encodingParams) { }

	private Byte[] DecodeBlock(Byte[] inBytes, int inOff, int inLen) { }

	private Byte[] EncodeBlock(Byte[] inBytes, int inOff, int inLen) { }

	public override string get_AlgorithmName() { }

	public override int GetInputBlockSize() { }

	public override int GetOutputBlockSize() { }

	public IAsymmetricBlockCipher GetUnderlyingCipher() { }

	public override void Init(bool forEncryption, ICipherParameters param) { }

	private void ItoOSP(int i, Byte[] sp) { }

	private Byte[] maskGeneratorFunction1(Byte[] Z, int zOff, int zLen, int length) { }

	public override Byte[] ProcessBlock(Byte[] inBytes, int inOff, int inLen) { }

}

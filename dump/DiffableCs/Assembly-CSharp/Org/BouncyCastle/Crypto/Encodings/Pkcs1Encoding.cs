namespace Org.BouncyCastle.Crypto.Encodings;

public class Pkcs1Encoding : IAsymmetricBlockCipher
{
	public const string StrictLengthEnabledProperty; //Field offset: 0x0
	private const int HeaderLength; //Field offset: 0x0
	private static readonly Boolean[] strictLengthEnabled; //Field offset: 0x0
	private SecureRandom random; //Field offset: 0x10
	private IAsymmetricBlockCipher engine; //Field offset: 0x18
	private bool forEncryption; //Field offset: 0x20
	private bool forPrivateKey; //Field offset: 0x21
	private bool useStrictLength; //Field offset: 0x22
	private int pLen; //Field offset: 0x24
	private Byte[] fallback; //Field offset: 0x28

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	public static bool StrictLengthEnabled
	{
		 get { } //Length: 107
		 set { } //Length: 109
	}

	private static Pkcs1Encoding() { }

	public Pkcs1Encoding(IAsymmetricBlockCipher cipher) { }

	public Pkcs1Encoding(IAsymmetricBlockCipher cipher, int pLen) { }

	public Pkcs1Encoding(IAsymmetricBlockCipher cipher, Byte[] fallback) { }

	private static int CheckPkcs1Encoding(Byte[] encoded, int pLen) { }

	private Byte[] DecodeBlock(Byte[] input, int inOff, int inLen) { }

	private Byte[] DecodeBlockOrRandom(Byte[] input, int inOff, int inLen) { }

	private Byte[] EncodeBlock(Byte[] input, int inOff, int inLen) { }

	public override string get_AlgorithmName() { }

	public static bool get_StrictLengthEnabled() { }

	public override int GetInputBlockSize() { }

	public override int GetOutputBlockSize() { }

	public IAsymmetricBlockCipher GetUnderlyingCipher() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override Byte[] ProcessBlock(Byte[] input, int inOff, int length) { }

	public static void set_StrictLengthEnabled(bool value) { }

}
